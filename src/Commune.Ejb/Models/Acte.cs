using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>
/// ACTE : une seule table pour les neuf types d'actes. ClassMere dont la fille
/// ACTE_PERSONNE porte les personnes concernées (cf. docs/projet.md §3).
/// Toutes les règles métier (création, modification, visa et effets) vivent ici.
/// </summary>
public sealed class Acte : ClassMere
{
    private decimal _montant;

    public string id { get; set; }
    public string idtypeacte { get; set; }
    public string idcommune { get; set; }
    public string iddemandeur { get; set; }
    public DateTime? dateacte { get; set; }
    public DateTime? dateevenement { get; set; }
    public string idlogement { get; set; }
    public decimal montant
    {
        get => _montant;
        set
        {
            _montant = value;
        }
    }
    public DateTime? dateexpiration { get; set; }
    public string idacteprecedent { get; set; }
    public string designation { get; set; }
    public int? originalpresente { get; set; }
    public int? copiepresentee { get; set; }
    public int? signatairepresent { get; set; }

    public Acte()
    {
        setNomTable("acte");
        setLiaisonFille("idacte");
        setNomClasseFille(typeof(ActePersonne).FullName);
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override string getNomTableFille() => "acte_personne";

    protected override Type getTypeFille() => typeof(ActePersonne);

    public override void construirePK(DbConnection connection)
    {
        preparePk("ACT", "getseq_acte");
        id = makePK(connection);
    }

    public static bool TypeSaisieConnu(string type)
    {
        return type is ConstanteCommune.TypeNaissance or ConstanteCommune.TypeDeces
            or ConstanteCommune.TypeMariage or ConstanteCommune.TypeDivorce
            or ConstanteCommune.TypeDemenagement or ConstanteCommune.TypeResidence
            or ConstanteCommune.TypeCertification or ConstanteCommune.TypeLegalisation
            or ConstanteCommune.TypeCin;
    }

    public static int NombreLignesSaisie(string type)
    {
        return type switch
        {
            ConstanteCommune.TypeMariage or ConstanteCommune.TypeDivorce => 2,
            ConstanteCommune.TypeDemenagement => 10,
            _ when TypeSaisieConnu(type) => 1,
            _ => throw new InvalidOperationException("Type d'acte inconnu.")
        };
    }

    public static bool ChampSaisieVisible(string type, string champ)
    {
        return type switch
        {
            ConstanteCommune.TypeNaissance => champ == "idlogement",
            ConstanteCommune.TypeDeces or ConstanteCommune.TypeMariage or ConstanteCommune.TypeDivorce => champ == "dateevenement",
            ConstanteCommune.TypeDemenagement => champ is "idlogement" or "dateevenement",
            ConstanteCommune.TypeCertification => champ is "designation" or "originalpresente" or "copiepresentee",
            ConstanteCommune.TypeLegalisation => champ is "designation" or "signatairepresent",
            ConstanteCommune.TypeCin => champ == "idacteprecedent",
            _ => false
        };
    }

    public static Acte CreerMariageExterieur(
        DbConnection connection,
        string user,
        Acte mariage,
        string idEpouxResident,
        string nom,
        string prenom,
        string idSexe,
        string dateNaissance,
        string lieuNaissance,
        string idLogementDestination)
    {
        if (mariage == null || mariage.idtypeacte != ConstanteCommune.TypeMariage)
            throw new InvalidOperationException("L'acte principal doit être un mariage.");
        if (string.IsNullOrWhiteSpace(idEpouxResident))
            throw new InvalidOperationException("L'époux résident doit être sélectionné.");
        if (string.IsNullOrWhiteSpace(idLogementDestination))
            throw new InvalidOperationException("Le logement de destination est obligatoire.");
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(idSexe)
            || !DateTime.TryParseExact(dateNaissance, new[] { "yyyy-MM-dd", "dd/MM/yyyy" },
                System.Globalization.CultureInfo.GetCultureInfo("fr-FR"),
                System.Globalization.DateTimeStyles.None, out DateTime naissance))
            throw new InvalidOperationException("Nom, sexe et date de naissance sont obligatoires pour l'époux extérieur.");

        Personne epoux = new()
        {
            nom = nom.Trim(),
            prenom = prenom?.Trim(),
            idsexe = idSexe.Trim(),
            datenaissance = naissance,
            lieunaissance = lieuNaissance?.Trim()
        };
        epoux.createObject(user, connection);
        mariage.setFille(new[]
        {
            new ActePersonne { idpersonne = idEpouxResident },
            new ActePersonne { idpersonne = epoux.id }
        });
        mariage.createObject(user, connection);

        TypeActe typeDemenagement = TypeActe.Get(connection, ConstanteCommune.TypeDemenagement)
            ?? throw new InvalidOperationException("Le type DEMENAGEMENT est absent.");
        Acte demenagement = new()
        {
            idtypeacte = ConstanteCommune.TypeDemenagement,
            idcommune = mariage.idcommune,
            iddemandeur = mariage.iddemandeur,
            dateacte = mariage.dateacte,
            dateevenement = mariage.dateevenement,
            idlogement = idLogementDestination,
            montant = typeDemenagement.prix
        };
        demenagement.setFille(new[] { new ActePersonne { idpersonne = epoux.id } });
        demenagement.createObject(user, connection);
        return mariage;
    }

    /// <summary>Un acte visé est définitif : l'annulation du visa est interdite (§4).</summary>
    public override void annulerVisa(string u, DbConnection c)
    {
        throw new InvalidOperationException("Un acte visé est définitif : son visa ne peut pas être annulé.");
    }

    // ------------------------------------------------------------------
    // Création / modification / suppression
    // ------------------------------------------------------------------

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        List<string> ids = NormalizePersonnes(c, FilleIds());
        TypeActe type = RequireType(c, idtypeacte);
        Prepare(c, type, ids, creation: true);
        CheckStructure(type, ids);
        CheckConditionalFields(this, type);

        etat = ConstanteCommune.EtatCree;
        iduser = u;
        if (getFille() != null)
        {
            foreach (ActePersonne lien in getFille().Cast<ActePersonne>())
            {
                lien.etat = ConstanteCommune.EtatCree;
                lien.iduser = u;
            }
        }

        ClassMAPTable result = base.createObject(u, c);
        CreerActesNecessaires(c, this, ids, u, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        return result;
    }

    public override int updateObject(string u, DbConnection c)
    {
        Acte stored = GetBrut(c, id) ?? throw new InvalidOperationException("Acte introuvable.");
        if (stored.etat != ConstanteCommune.EtatCree)
            throw new InvalidOperationException("Un acte visé est définitif : il ne peut plus être modifié.");

        List<ActePersonne> nouvellesPersonnes = getFille()?.Cast<ActePersonne>().ToList();
        List<string> ids = nouvellesPersonnes == null
            ? PersonneIds(c, id)
            : NormalizePersonnes(c, nouvellesPersonnes.Select(lien => lien.idpersonne));
        TypeActe type = RequireType(c, idtypeacte);
        Prepare(c, type, ids, creation: false);
        CheckStructure(type, ids);
        CheckConditionalFields(this, type);

        etat = ConstanteCommune.EtatCree;
        iduser = u;
        setMode("modif");
        int resultat = updateToTableWithHisto(u, c);
        if (nouvellesPersonnes != null)
        {
            foreach (ActePersonne ancienne in Data.Db.Query<ActePersonne>(c,
                "SELECT id, idacte, idpersonne, etat, iduser FROM acte_personne WHERE idacte = ?", id))
            {
                ancienne.deleteToTableWithHisto(u, c);
            }
            foreach (string idPersonne in ids)
            {
                new ActePersonne
                {
                    idacte = id,
                    idpersonne = idPersonne,
                    etat = ConstanteCommune.EtatCree,
                    iduser = u
                }.createObject(u, c);
            }
        }
        return resultat;
    }

    public override void controlerDelete(DbConnection c)
    {
        Acte stored = GetBrut(c, id) ?? throw new InvalidOperationException("Acte introuvable.");
        if (stored.etat >= ConstanteCommune.EtatVise)
            throw new InvalidOperationException("Un acte visé est définitif : il ne peut pas être supprimé.");
        Data.Db.Execute(c, "DELETE FROM acte_personne WHERE idacte = ?", id);
    }

    // ------------------------------------------------------------------
    // Visa transactionnel
    // ------------------------------------------------------------------

    public override ClassMAPTable validerObject(string user, DbConnection connection)
    {
        // (1) relire et verrouiller l'acte
        Acte acte = Data.Db.QueryFirst<Acte>(connection,
            SqlSelectActe + " WHERE id = ? FOR UPDATE", id)
            ?? throw new InvalidOperationException("Acte introuvable.");
        if (acte.etat == ConstanteCommune.EtatVise)
            throw new InvalidOperationException("Cet acte est déjà visé.");
        if (acte.etat != ConstanteCommune.EtatCree)
            throw new InvalidOperationException("Seul un acte à l'état créé peut être visé.");

        // (2) revérifier toutes les préconditions
        TypeActe type = RequireType(connection, acte.idtypeacte);
        List<string> ids = PersonneIds(connection, acte.id);
        List<Personne> personnes = PersonnesBrutes(connection, acte.id);
        CheckStructure(type, ids);
        CheckConditionalFields(acte, type);
        CheckVisa(connection, acte, type, personnes);

        // (3) appliquer les effets du type
        AppliquerEffets(connection, acte, type, personnes, user);

        // (4) état validé dans la même transaction
        acte.setMode("modif");
        acte.setEtat(ConstanteCommune.EtatVise);
        acte.iduser = user;
        acte.updateToTableWithHisto(user, connection);
        return acte;
    }

    private static void AppliquerEffets(DbConnection connection, Acte acte, TypeActe type, List<Personne> personnes,
        string user)
    {
        DateTime dateEffet = acte.DateEvenementEffective;
        switch (acte.idtypeacte)
        {
            case ConstanteCommune.TypeNaissance:
            {
                Personne bebe = personnes[0];
                string idLogement = acte.idlogement;
                if (string.IsNullOrWhiteSpace(idLogement) && !string.IsNullOrWhiteSpace(bebe.idmere))
                {
                    ResidenceActuelle mere = ResidenceActuelle(connection, bebe.idmere);
                    idLogement = mere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement) && !string.IsNullOrWhiteSpace(bebe.idpere))
                {
                    ResidenceActuelle pere = ResidenceActuelle(connection, bebe.idpere);
                    idLogement = pere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement))
                    break;
                InsertResidence(connection, bebe.id, idLogement, bebe.datenaissance ?? dateEffet, acte.id, user);
                break;
            }
            case ConstanteCommune.TypeDeces:
            {
                Personne defunt = personnes[0];
                defunt.datedeces = dateEffet;
                defunt.updateObject(user, connection);
                Mariage ouvert = MariageOuvert(connection, defunt.id);
                if (ouvert != null)
                {
                    ouvert.idactefin = acte.id;
                    ouvert.updateObject(user, connection);
                }
                break;
            }
            case ConstanteCommune.TypeMariage:
            {
                Personne un = personnes[0];
                Personne deux = personnes[1];
                Mariage mariage = new()
                {
                    id = NextId(connection, "MAR", "getseq_mariage"),
                    idconjoint1 = un.id,
                    idconjoint2 = deux.id,
                    datedebut = dateEffet,
                    idactedebut = acte.id,
                    idactefin = null
                };
                mariage.createObject(user, connection);
                break;
            }
            case ConstanteCommune.TypeDivorce:
            {
                Mariage mariage = MariageEntre(connection, personnes[0].id, personnes[1].id)
                    ?? throw new InvalidOperationException("Aucun mariage ouvert entre ces deux personnes.");
                mariage.idactefin = acte.id;
                mariage.updateObject(user, connection);
                break;
            }
            case ConstanteCommune.TypeDemenagement:
            {
                foreach (Personne personne in personnes)
                    InsertResidence(connection, personne.id, acte.idlogement, dateEffet, acte.id, user);
                break;
            }
        }
    }

    // ------------------------------------------------------------------
    // Contrôles
    // ------------------------------------------------------------------

    private static void CheckVisa(DbConnection connection, Acte acte, TypeActe type, List<Personne> personnes)
    {
        DateTime dateEffet = acte.DateEvenementEffective;

        foreach (Personne personne in personnes)
        {
            if (personne.datedeces.HasValue
                && acte.idtypeacte != ConstanteCommune.TypeDeces
                && acte.idtypeacte != ConstanteCommune.TypeDivorce)
            {
                throw new InvalidOperationException($"La personne {Nom(personne)} est décédée : aucun nouvel acte ne peut la concerner.");
            }
        }

        switch (acte.idtypeacte)
        {
            case ConstanteCommune.TypeNaissance:
            {
                Personne bebe = personnes[0];
                if (ExisteActeEtat(connection, bebe.id, ConstanteCommune.TypeNaissance, ConstanteCommune.EtatVise, acte.id))
                    throw new InvalidOperationException("Un acte de naissance visé existe déjà pour cette personne.");
                ControlerParents(connection, bebe, acte, dateEffet);
                break;
            }
            case ConstanteCommune.TypeDeces:
            {
                Personne defunt = personnes[0];
                if (defunt.datedeces.HasValue)
                    throw new InvalidOperationException("La personne est déjà décédée.");
                if (!acte.dateevenement.HasValue)
                    throw new InvalidOperationException("La date de l'événement est obligatoire pour un décès.");
                if (defunt.datenaissance.HasValue && acte.dateevenement.Value < defunt.datenaissance.Value)
                    throw new InvalidOperationException("La date du décès ne peut pas précéder la naissance.");
                break;
            }
            case ConstanteCommune.TypeMariage:
            {
                Personne un = personnes[0];
                Personne deux = personnes[1];
                if (un.id == deux.id)
                    throw new InvalidOperationException("Les deux époux doivent être deux personnes distinctes.");
                if (un.datedeces.HasValue || deux.datedeces.HasValue)
                    throw new InvalidOperationException("Les deux époux doivent être vivants.");
                if (Age(un, dateEffet) < ConstanteCommune.AgeMinimumMariage || Age(deux, dateEffet) < ConstanteCommune.AgeMinimumMariage)
                    throw new InvalidOperationException($"L'âge minimum du mariage est de {ConstanteCommune.AgeMinimumMariage} ans.");
                if (MariageOuvert(connection, un.id) != null || MariageOuvert(connection, deux.id) != null)
                    throw new InvalidOperationException("L'un des époux a déjà un mariage ouvert.");
                if (EstParentEnfant(un, deux))
                    throw new InvalidOperationException("Un parent et son enfant ne peuvent pas se marier.");
                if (!ResideDansCommune(connection, un.id, acte.idcommune)
                    && !ResideDansCommune(connection, deux.id, acte.idcommune))
                {
                    throw new InvalidOperationException("Au moins un des époux doit résider dans la commune de l'acte.");
                }
                break;
            }
            case ConstanteCommune.TypeDivorce:
            {
                if (MariageEntre(connection, personnes[0].id, personnes[1].id) == null)
                    throw new InvalidOperationException("Aucun mariage ouvert n'existe entre ces deux personnes.");
                break;
            }
            case ConstanteCommune.TypeDemenagement:
                ControlerDemenagement(connection, acte, personnes, dateEffet);
                break;
            case ConstanteCommune.TypeResidence:
            {
                Personne titulaire = personnes[0];
                if (titulaire.datedeces.HasValue)
                    throw new InvalidOperationException("Le titulaire est décédé : aucun certificat de résidence possible.");
                if (ResidenceActuelle(connection, titulaire.id) == null)
                    throw new InvalidOperationException("Le titulaire n'a aucune résidence actuelle.");
                break;
            }
            case ConstanteCommune.TypeLegalisation:
            {
                if (personnes[0].datedeces.HasValue)
                    throw new InvalidOperationException("Le signataire doit être vivant.");
                break;
            }
            case ConstanteCommune.TypeCin:
            {
                Personne titulaire = personnes[0];
                if (titulaire.datedeces.HasValue)
                    throw new InvalidOperationException("Le titulaire est décédé : aucune CIN possible.");
                if (Age(titulaire, acte.dateacte ?? DateTime.Today) < ConstanteCommune.AgeMinimumCin)
                    throw new InvalidOperationException($"L'âge minimum pour une CIN est de {ConstanteCommune.AgeMinimumCin} ans.");
                if (ExisteActeEtat(connection, titulaire.id, ConstanteCommune.TypeCin, ConstanteCommune.EtatCree, acte.id))
                    throw new InvalidOperationException("Une autre demande de CIN est déjà à l'état créé pour cette personne.");
                string dernierCin = DernierCinVise(connection, titulaire.id, acte.id);
                if (dernierCin != null && string.IsNullOrWhiteSpace(acte.idacteprecedent))
                    acte.idacteprecedent = dernierCin;
                break;
            }
        }
    }

    private static void ControlerParents(DbConnection connection, Personne bebe, Acte acte, DateTime dateEffet)
    {
        if (!string.IsNullOrWhiteSpace(bebe.idpere) && bebe.idpere == bebe.idmere)
            throw new InvalidOperationException("Le père et la mère doivent être deux personnes distinctes.");
        if (!bebe.datenaissance.HasValue)
            throw new InvalidOperationException("La date de naissance du nouveau-né est obligatoire.");
        if (dateEffet < bebe.datenaissance)
            throw new InvalidOperationException("La date de l'acte ne peut pas précéder la naissance.");

        if (!string.IsNullOrWhiteSpace(bebe.idpere))
        {
            Personne pere = Personne.Get(connection, bebe.idpere);
            if (pere == null)
                throw new InvalidOperationException("Le père indiqué est introuvable.");
            if (!pere.datenaissance.HasValue)
                throw new InvalidOperationException("La date de naissance du père est obligatoire.");
            if (pere.datenaissance.Value >= bebe.datenaissance.Value)
                throw new InvalidOperationException("Le père doit être né avant l'enfant.");
        }

        if (!string.IsNullOrWhiteSpace(bebe.idmere))
        {
            Personne mere = Personne.Get(connection, bebe.idmere);
            if (mere == null)
                throw new InvalidOperationException("La mère indiquée est introuvable.");
            if (!mere.datenaissance.HasValue)
                throw new InvalidOperationException("La date de naissance de la mère est obligatoire.");
            if (mere.datenaissance.Value >= bebe.datenaissance.Value)
                throw new InvalidOperationException("La mère doit être née avant l'enfant.");
            if (mere.datedeces.HasValue && mere.datedeces.Value < bebe.datenaissance.Value)
                throw new InvalidOperationException("La mère ne peut pas être décédée avant la naissance de l'enfant.");
        }
    }

    private static void ControlerDemenagement(DbConnection connection, Acte acte, List<Personne> personnes,
        DateTime dateEffet)
    {
        if (string.IsNullOrWhiteSpace(acte.idlogement))
            throw new InvalidOperationException("Le logement de destination est obligatoire.");
        int logementCount = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM logement WHERE id = ?", acte.idlogement) ?? 0);
        if (logementCount == 0)
            throw new InvalidOperationException("Le logement de destination n'existe pas.");

        foreach (Personne personne in personnes)
        {
            if (personne.datedeces.HasValue)
                throw new InvalidOperationException($"La personne {Nom(personne)} est décédée.");
            ResidenceActuelle actuelle = ResidenceActuelle(connection, personne.id);
            if (actuelle != null && actuelle.idlogement == acte.idlogement)
                throw new InvalidOperationException($"La personne {Nom(personne)} habite déjà ce logement.");
            DateTime? derniere = Data.Db.Scalar<DateTime?>(connection,
                "SELECT MAX(datedebut) FROM residence WHERE idpersonne = ?", personne.id);
            if (derniere.HasValue && dateEffet <= derniere.Value)
                throw new InvalidOperationException($"La date du déménagement doit être strictement postérieure à la dernière résidence de {Nom(personne)}.");
        }

        if (personnes.Count > 1 && !GroupeRelie(connection, personnes.Select(p => p.id).ToList()))
            throw new InvalidOperationException("Les personnes déplacées doivent être reliées par un mariage ouvert ou un lien de filiation.");
    }

    private static bool GroupeRelie(DbConnection connection, List<string> ids)
    {
        HashSet<string> selected = new(ids, StringComparer.OrdinalIgnoreCase);
        Dictionary<string, HashSet<string>> edges = ids.ToDictionary(
            id => id,
            _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            StringComparer.OrdinalIgnoreCase);

        List<Mariage> mariages = Data.Db.Query<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage WHERE idactefin IS NULL");
        foreach (Mariage mariage in mariages)
        {
            if (selected.Contains(mariage.idconjoint1) && selected.Contains(mariage.idconjoint2))
            {
                edges[mariage.idconjoint1].Add(mariage.idconjoint2);
                edges[mariage.idconjoint2].Add(mariage.idconjoint1);
            }
        }

        List<Personne> personnes = Data.Db.Query<Personne>(connection,
            "SELECT id, idpere, idmere FROM personne WHERE id IN (" + string.Join(",", ids.Select(_ => "?")) + ")",
            ids.Cast<object>().ToArray());
        foreach (Personne personne in personnes)
        {
            foreach (string parent in new[] { personne.idpere, personne.idmere })
            {
                if (!string.IsNullOrWhiteSpace(parent) && selected.Contains(parent))
                {
                    edges[personne.id].Add(parent);
                    edges[parent].Add(personne.id);
                }
            }
        }

        HashSet<string> vus = new(StringComparer.OrdinalIgnoreCase);
        Stack<string> pile = new();
        pile.Push(ids[0]);
        while (pile.Count > 0)
        {
            string courant = pile.Pop();
            if (!vus.Add(courant)) continue;
            foreach (string voisin in edges[courant]) pile.Push(voisin);
        }
        return vus.Count == ids.Count;
    }

    private void Prepare(DbConnection connection, TypeActe type, List<string> ids, bool creation)
    {
        if (string.IsNullOrWhiteSpace(idcommune))
            throw new InvalidOperationException("La commune qui délivre l'acte est obligatoire.");
        if (string.IsNullOrWhiteSpace(iddemandeur))
            throw new InvalidOperationException("Le demandeur est obligatoire.");
        if (Personne.Get(connection, iddemandeur) == null)
            throw new InvalidOperationException("Le demandeur doit être une personne enregistrée.");

        dateacte ??= DateTime.Today;
        if (!dateevenement.HasValue && type.id == ConstanteCommune.TypeDeces)
            throw new InvalidOperationException("La date de l'événement est obligatoire pour un décès.");
        if (dateevenement.HasValue && dateevenement > dateacte)
            throw new InvalidOperationException("La date de l'événement ne peut pas être postérieure à la date de l'acte.");
        if (idlogement == string.Empty) idlogement = null;
        if (idacteprecedent == string.Empty) idacteprecedent = null;

        if (creation)
            montant = type.prix;

        if (string.Equals(type.id, ConstanteCommune.TypeCin, StringComparison.OrdinalIgnoreCase) && ids.Count > 0)
        {
            if (type.dureevalabilitemo.HasValue && type.dureevalabilitemo.Value > 0)
                dateexpiration = dateacte.Value.AddMonths(type.dureevalabilitemo.Value);
            if (string.IsNullOrWhiteSpace(idacteprecedent))
                idacteprecedent = DernierCinVise(connection, ids[0], id);
            if (!string.IsNullOrWhiteSpace(idacteprecedent)
                && Convert.ToInt32(Data.Db.Scalar(connection,
                    "SELECT COUNT(*) FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
                    "WHERE a.id = ? AND a.idtypeacte = ? AND a.etat = ? AND ap.idpersonne = ?",
                    idacteprecedent, ConstanteCommune.TypeCin, ConstanteCommune.EtatVise, ids[0]) ?? 0) == 0)
                throw new InvalidOperationException("L'acte précédent doit être une CIN visée de la personne concernée.");
        }
    }

    private static void CheckStructure(TypeActe type, List<string> ids)
    {
        if (ids.Count == 0)
            throw new InvalidOperationException("Au moins une personne concernée est obligatoire.");

        switch (type.id)
        {
            case ConstanteCommune.TypeNaissance:
            case ConstanteCommune.TypeDeces:
            case ConstanteCommune.TypeResidence:
            case ConstanteCommune.TypeCertification:
            case ConstanteCommune.TypeLegalisation:
            case ConstanteCommune.TypeCin:
                if (ids.Count != 1)
                    throw new InvalidOperationException("Ce type d'acte concerne exactement une personne.");
                break;
            case ConstanteCommune.TypeMariage:
            case ConstanteCommune.TypeDivorce:
                if (ids.Count != 2)
                    throw new InvalidOperationException("Ce type d'acte concerne exactement deux personnes.");
                break;
            case ConstanteCommune.TypeDemenagement:
                break;
        }
    }

    private static void CheckConditionalFields(Acte acte, TypeActe type)
    {
        if (type.id == ConstanteCommune.TypeDemenagement && string.IsNullOrWhiteSpace(acte.idlogement))
            throw new InvalidOperationException("Le logement de destination est obligatoire pour un déménagement.");
        if ((type.id == ConstanteCommune.TypeCertification || type.id == ConstanteCommune.TypeLegalisation)
            && string.IsNullOrWhiteSpace(acte.designation))
            throw new InvalidOperationException("La désignation du document est obligatoire.");
        if (type.id == ConstanteCommune.TypeCertification
            && (acte.originalpresente != 1 || acte.copiepresentee != 1))
            throw new InvalidOperationException("Pour une certification, l'original et la copie doivent être présentés (valeurs à 1).");
        if (type.id == ConstanteCommune.TypeLegalisation && acte.signatairepresent != 1)
            throw new InvalidOperationException("Pour une légalisation, le signataire doit être présent (valeur à 1).");
    }

    private void CreerActesNecessaires(DbConnection connection, Acte acte, List<string> ids, string user,
        HashSet<string> visited)
    {
        if (!visited.Add(acte.idtypeacte)) return;
        List<TypeActeNecessaire> necessaires = Data.Db.Query<TypeActeNecessaire>(connection,
            "SELECT id, idtypemere, idtyperequis FROM type_acte_necessaire WHERE idtypemere = ?", acte.idtypeacte);
        foreach (TypeActeNecessaire necessaire in necessaires)
        {
            if (visited.Contains(necessaire.idtyperequis)) continue;
            TypeActe typeRequis = RequireType(connection, necessaire.idtyperequis);
            Acte enfant = new()
            {
                id = NextId(connection, "ACT", "getseq_acte"),
                idtypeacte = necessaire.idtyperequis,
                idcommune = acte.idcommune,
                iddemandeur = acte.iddemandeur,
                dateacte = acte.dateacte,
                dateevenement = acte.dateevenement,
                idlogement = acte.idlogement,
                montant = typeRequis.prix,
                designation = acte.designation,
                etat = ConstanteCommune.EtatCree,
                iduser = user
            };
            enfant.insertToTableWithHisto(user, connection);
            foreach (string idPersonne in ids)
            {
                ActePersonne lien = new()
                {
                    id = NextId(connection, "APE", "getseq_acte_personne"),
                    idacte = enfant.id,
                    idpersonne = idPersonne,
                    etat = ConstanteCommune.EtatCree,
                    iduser = user
                };
                lien.createObject(user, connection);
            }
            CreerActesNecessaires(connection, enfant, ids, user, visited);
        }
    }

    // ------------------------------------------------------------------
    // Lectures et helpers
    // ------------------------------------------------------------------

    public static List<ActeLib> Liste(DbConnection connection, string recherche = null, string idType = null,
        int? etat = null, string idCommune = null, DateTime? du = null, DateTime? au = null)
    {
        string sql = "SELECT * FROM acte_lib WHERE 1=1";
        List<object> parameters = new();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            sql += " AND (UPPER(demandeurlib) LIKE UPPER(?) OR UPPER(id) LIKE UPPER(?) OR UPPER(designation) LIKE UPPER(?))";
            string motif = "%" + recherche.Trim() + "%";
            parameters.Add(motif);
            parameters.Add(motif);
            parameters.Add(motif);
        }
        if (!string.IsNullOrWhiteSpace(idType))
        {
            sql += " AND idtypeacte = ?";
            parameters.Add(idType);
        }
        if (etat.HasValue)
        {
            sql += " AND etat = ?";
            parameters.Add(etat.Value);
        }
        if (!string.IsNullOrWhiteSpace(idCommune))
        {
            sql += " AND idcommune = ?";
            parameters.Add(idCommune);
        }
        if (du.HasValue)
        {
            sql += " AND dateacte >= ?";
            parameters.Add(du.Value.Date);
        }
        if (au.HasValue)
        {
            sql += " AND dateacte < ?";
            parameters.Add(au.Value.Date.AddDays(1));
        }
        return Data.Db.Query<ActeLib>(connection, sql + " ORDER BY dateacte DESC, id DESC", parameters.ToArray());
    }

    public static ActeLib GetLib(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<ActeLib>(connection, "SELECT * FROM acte_lib WHERE id = ?", id);
    }

    public static Acte GetBrut(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Acte>(connection, SqlSelectActe + " WHERE id = ?", id);
    }

    public static List<string> PersonneIds(DbConnection connection, string idActe)
    {
        return Data.Db.Query<ActePersonne>(connection,
            "SELECT id, idacte, idpersonne, etat, iduser FROM acte_personne WHERE idacte = ? ORDER BY idpersonne", idActe)
            .Select(row => row.idpersonne).ToList();
    }

    public static List<Personne> PersonnesBrutes(DbConnection connection, string idActe)
    {
        return Data.Db.Query<Personne>(connection,
            "SELECT p.id, p.nom, p.prenom, p.idsexe, p.datenaissance, p.lieunaissance, p.idpere, p.idmere, p.datedeces " +
            "FROM personne p JOIN acte_personne ap ON ap.idpersonne = p.id " +
            "WHERE ap.idacte = ? ORDER BY p.nom, p.prenom", idActe);
    }

    public static List<PersonneLib> Personnes(DbConnection connection, string idActe)
    {
        return Data.Db.Query<PersonneLib>(connection,
            "SELECT p.* FROM personne_lib p JOIN acte_personne ap ON ap.idpersonne = p.id " +
            "WHERE ap.idacte = ? ORDER BY p.nom, p.prenom", idActe);
    }

    public static string DernierCinVise(DbConnection connection, string idPersonne)
    {
        return Data.Db.Scalar<string>(connection,
            "SELECT id FROM (SELECT a.id FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "WHERE ap.idpersonne = ? AND a.idtypeacte = ? AND a.etat = ? " +
            "ORDER BY a.dateacte DESC, a.id DESC) WHERE ROWNUM = 1",
            idPersonne, ConstanteCommune.TypeCin, ConstanteCommune.EtatVise);
    }

    public static ResidenceActuelle ResidenceActuelle(DbConnection connection, string idPersonne)
    {
        return Data.Db.QueryFirst<ResidenceActuelle>(connection,
            "SELECT id, idpersonne, idlogement, datedebut, idactedebut FROM residence_actuelle WHERE idpersonne = ?", idPersonne);
    }

    private List<string> FilleIds()
    {
        ClassFille[] filles = getFille();
        if (filles == null) return new List<string>();
        return filles.Cast<ActePersonne>().Select(f => f.idpersonne).ToList();
    }

    private List<string> NormalizePersonnes(DbConnection connection, IEnumerable<string> ids)
    {
        List<string> result = (ids ?? Array.Empty<string>())
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        foreach (string id in result)
        {
            if (Personne.Get(connection, id) == null)
                throw new InvalidOperationException("Personne concernée introuvable : " + id);
        }
        return result;
    }

    private static TypeActe RequireType(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection,
                   "SELECT id, nom, prix, dureevalabilitemo FROM type_acte WHERE id = ?", id)
               ?? throw new InvalidOperationException("Type d'acte inconnu.");
    }

    private static Mariage MariageOuvert(DbConnection connection, string idPersonne)
    {
        return Data.Db.QueryFirst<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage " +
            "WHERE idactefin IS NULL AND (idconjoint1 = ? OR idconjoint2 = ?)", idPersonne, idPersonne);
    }

    private static Mariage MariageEntre(DbConnection connection, string id1, string id2)
    {
        return Data.Db.QueryFirst<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage " +
            "WHERE idactefin IS NULL AND ((idconjoint1 = ? AND idconjoint2 = ?) OR (idconjoint1 = ? AND idconjoint2 = ?))",
            id1, id2, id2, id1);
    }

    private static bool EstParentEnfant(Personne un, Personne deux)
    {
        return un.id == deux.idpere || un.id == deux.idmere || deux.id == un.idpere || deux.id == un.idmere;
    }

    private static bool ResideDansCommune(DbConnection connection, string idPersonne, string idCommune)
    {
        return Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM residence_actuelle r JOIN logement l ON l.id = r.idlogement " +
            "JOIN fokontany f ON f.id = l.idfokontany WHERE r.idpersonne = ? AND f.idcommune = ?",
            idPersonne, idCommune) ?? 0) > 0;
    }

    private static bool ExisteActeEtat(DbConnection connection, string idPersonne, string idType, int etat, string exclude)
    {
        return Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "WHERE ap.idpersonne = ? AND a.idtypeacte = ? AND a.etat = ? AND a.id <> ?",
            idPersonne, idType, etat, exclude) ?? 0) > 0;
    }

    private static string DernierCinVise(DbConnection connection, string idPersonne, string exclude)
    {
        return Data.Db.Scalar<string>(connection,
            "SELECT id FROM (SELECT a.id FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "WHERE ap.idpersonne = ? AND a.idtypeacte = ? AND a.etat = ? AND a.id <> ? " +
            "ORDER BY a.dateacte DESC, a.id DESC) WHERE ROWNUM = 1",
            idPersonne, ConstanteCommune.TypeCin, ConstanteCommune.EtatVise, exclude);
    }

    private static void InsertResidence(DbConnection connection, string idPersonne, string idLogement, DateTime date,
        string idActe, string user)
    {
        if (string.IsNullOrWhiteSpace(idLogement)) return;
        if (Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM residence WHERE idpersonne = ? AND datedebut = ?", idPersonne, date) ?? 0) > 0)
        {
            return;
        }

        Residence residence = new()
        {
            idpersonne = idPersonne,
            idlogement = idLogement,
            datedebut = date,
            idactedebut = idActe
        };
        residence.createObject(user, connection);
    }

    public static string NextId(DbConnection connection, string prefix, string sequence)
    {
        object value = Data.Db.Scalar(connection, "SELECT " + sequence + " FROM dual");
        return prefix + Convert.ToInt32(value).ToString("D6");
    }

    private static int Age(Personne personne, DateTime date)
    {
        if (!personne.datenaissance.HasValue) return 0;
        int age = date.Year - personne.datenaissance.Value.Year;
        if (date < personne.datenaissance.Value.AddYears(age)) age--;
        return age;
    }

    private static string Nom(Personne personne) => (personne.nom + " " + personne.prenom).Trim();

    private const string SqlSelectActe =
        "SELECT id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, " +
        "dateexpiration, idacteprecedent, designation, originalpresente, copiepresentee, signatairepresent FROM acte";

    /// <summary>Date du fait : DATE_EVENEMENT, à défaut DATE_ACTE (§3).</summary>
    public DateTime DateEvenementEffective => dateevenement ?? dateacte ?? DateTime.Today;

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdtypeacte() => idtypeacte;
    public void setIdtypeacte(string value) => idtypeacte = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getIddemandeur() => iddemandeur;
    public void setIddemandeur(string value) => iddemandeur = value;
    public DateTime? getDateacte() => dateacte;
    public void setDateacte(DateTime? value) => dateacte = value;
    public DateTime? getDateevenement() => dateevenement;
    public void setDateevenement(DateTime? value) => dateevenement = value;
    public string getIdlogement() => idlogement;
    public void setIdlogement(string value) => idlogement = value;
    public decimal getMontant() => montant;
    public void setMontant(decimal value) => montant = value;
    public DateTime? getDateexpiration() => dateexpiration;
    public void setDateexpiration(DateTime? value) => dateexpiration = value;
    public string getIdacteprecedent() => idacteprecedent;
    public void setIdacteprecedent(string value) => idacteprecedent = value;
    public string getDesignation() => designation;
    public void setDesignation(string value) => designation = value;
    public int? getOriginalpresente() => originalpresente;
    public void setOriginalpresente(int? value) => originalpresente = value;
    public int? getCopiepresentee() => copiepresentee;
    public void setCopiepresentee(int? value) => copiepresentee = value;
    public int? getSignatairepresent() => signatairepresent;
    public void setSignatairepresent(int? value) => signatairepresent = value;
}
