using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>
/// ACTE : une seule table pour tous les types d'actes. ClassMere dont la fille
/// ACTE_PERSONNE porte les personnes concernées (cf. docs/projet.md §3).
/// Toutes les règles métier (création, modification, visa et effets) vivent ici.
/// </summary>
public sealed class Acte : ClassMere, IRequestModelCreator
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
        set => _montant = value;
    }
    public DateTime? dateexpiration { get; set; }
    public string idacteprecedent { get; set; }
    public string idactecible { get; set; }
    public string designation { get; set; }

    /// <summary>Parents saisis depuis la fiche d'acte de naissance (non persistés sur ACTE).</summary>
    public string idpere { get; set; }
    public string idmere { get; set; }

    /// <summary>Empêche la relance automatique des documents requis lors d'une création interne.</summary>
    private bool _creerActesNecessaires = true;

    /// <summary>Avertissement non persisté produit au visa (ex. naissance sans logement).</summary>
    public string Avertissement { get; set; }

    /// <summary>
    /// Marqueur non persisté posé par la mise à jour : même si la liste des
    /// personnes est vide, elle remplace celle enregistrée (et doit être refusée).
    /// </summary>
    public bool RemplacerPersonnes { get; set; }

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

    public static Acte CreerCertificationOuLegalisation(DbConnection connection, string user, string idType,
        string idCible, string designation)
    {
        TypeActe type = RequireType(connection, idType);
        if (type.ciblepossible != 1)
            throw new InvalidOperationException("Ce type d'acte ne permet pas de viser une cible.");
        if (string.IsNullOrWhiteSpace(idCible) && string.IsNullOrWhiteSpace(designation))
            throw new InvalidOperationException("Une cible ou une désignation est obligatoire.");

        Acte cible = string.IsNullOrWhiteSpace(idCible) ? null : RequireCibleValidee(connection, idCible);
        Acte nouvelActe = new()
        {
            idtypeacte = type.id,
            idcommune = cible?.idcommune,
            iddemandeur = cible?.iddemandeur,
            dateacte = DateTime.Today,
            dateevenement = cible?.dateevenement ?? cible?.dateacte,
            montant = type.prix,
            idactecible = cible?.id,
            designation = designation?.Trim()
        };
        if (cible != null)
            nouvelActe.setFille(PersonneIds(connection, cible.id)
                .Select(idPersonne => new ActePersonne { idpersonne = idPersonne }).ToArray());
        nouvelActe.createObject(user, connection);
        return nouvelActe;
    }

    /// <summary>
    /// Crée l'acte de naissance d'une personne qui vient d'être enregistrée,
    /// dans la transaction courante. Le logement et la commune sont déduits
    /// par les règles métier de l'acte (parents puis résidence du nouveau-né).
    /// </summary>
    public static Acte CreerActeNaissance(DbConnection connection, string user, Personne personne)
    {
        if (personne == null || string.IsNullOrWhiteSpace(personne.id))
            throw new InvalidOperationException("La personne dont l'acte de naissance doit être créé est introuvable.");
        Personne bebe = Personne.Get(connection, personne.id) ?? personne;
        TypeActe type = TypeActe.GetOperation(connection, ConstanteCommune.TypeNaissance)
            ?? throw new InvalidOperationException("Aucun type d'acte de naissance n'est configuré.");
        string demandeur = !string.IsNullOrWhiteSpace(bebe.idpere)
            ? bebe.idpere
            : !string.IsNullOrWhiteSpace(bebe.idmere) ? bebe.idmere : bebe.id;
        Acte acte = new()
        {
            idtypeacte = type.id,
            iddemandeur = demandeur,
            dateacte = DateTime.Today,
            dateevenement = bebe.datenaissance,
            montant = type.prix
        };
        Dictionary<string, string> request = new(StringComparer.OrdinalIgnoreCase)
        {
            ["idtypeacte"] = type.id
        };
        acte.CreateFromRequest(user, connection, request, new ClassMAPTable[]
        {
            new ActePersonne { idpersonne = bebe.id }
        });
        return acte;
    }

    public ClassMAPTable CreateFromRequest(string user, DbConnection connection,
        IReadOnlyDictionary<string, string> request, ClassMAPTable[] children)
    {
        children ??= Array.Empty<ClassMAPTable>();
        if (request.TryGetValue("idtypeacte", out string typeSelectionne)
            && !string.IsNullOrWhiteSpace(typeSelectionne))
            idtypeacte = typeSelectionne.Trim();
        TypeActe typeActe = RequireType(connection, idtypeacte);
        bool cibleConfiguree = TypeActeChamp.PourType(connection, typeActe.id).Any(champ =>
            string.Equals(champ.nomchamp, "idactecible", StringComparison.OrdinalIgnoreCase));
        if (typeActe.ciblepossible == 1 && cibleConfiguree && !string.IsNullOrWhiteSpace(idactecible))
            return CreerCertificationOuLegalisation(connection, user, idtypeacte, idactecible, designation);

        setFille(children.Cast<ClassFille>().ToArray());
        Acte acteCree = (Acte)createObject(user, connection);
        if (ConstanteCommune.ParseOperation(typeActe.operation) == OperationActe.MARIAGE)
            CreerDemenagementConjointExterieur(connection, user, request, acteCree, FilleIds());
        return acteCree;
    }

    private static void CreerDemenagementConjointExterieur(DbConnection connection, string user,
        IReadOnlyDictionary<string, string> request, Acte acteMariage, List<string> idsConjoints)
    {
        if (idsConjoints.Count != 2)
            throw new InvalidOperationException("Un acte de mariage concerne exactement deux époux.");

        bool premierDansCommune = ResideDansCommune(connection, idsConjoints[0], acteMariage.idcommune);
        bool secondDansCommune = ResideDansCommune(connection, idsConjoints[1], acteMariage.idcommune);
        if (premierDansCommune && secondDansCommune) return;
        if (!premierDansCommune && !secondDansCommune)
            throw new InvalidOperationException("Au moins un des époux doit résider dans la commune du mariage.");

        string idLogement = request != null && request.TryGetValue("logementdestinationmariage", out string destination)
            ? destination?.Trim()
            : null;
        if (string.IsNullOrWhiteSpace(idLogement))
            throw new InvalidOperationException("Choisissez le logement de destination du conjoint qui rejoint la commune.");

        int logementDansCommune = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM logement l JOIN fokontany f ON f.id = l.idfokontany " +
            "WHERE l.id = ? AND f.idcommune = ?", idLogement, acteMariage.idcommune) ?? 0);
        if (logementDansCommune == 0)
            throw new InvalidOperationException("Le logement de destination doit appartenir à la commune choisie pour le mariage.");

        string idConjointExterieur = premierDansCommune ? idsConjoints[1] : idsConjoints[0];
        TypeActe typeDemenagement = TypeActe.GetOperation(connection, ConstanteCommune.TypeDemenagement)
            ?? throw new InvalidOperationException("Aucun type d'acte de déménagement n'est configuré.");
        Acte acteDemenagement = new()
        {
            idtypeacte = typeDemenagement.id,
            idcommune = acteMariage.idcommune,
            iddemandeur = acteMariage.iddemandeur,
            dateacte = acteMariage.dateacte,
            dateevenement = acteMariage.dateevenement ?? acteMariage.dateacte,
            idlogement = idLogement,
            montant = typeDemenagement.prix
        };
        acteDemenagement.setFille(new ClassFille[]
        {
            new ActePersonne { idpersonne = idConjointExterieur }
        });
        acteDemenagement.createObject(user, connection);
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
        etat = ApjCore.Constante.ConstanteEtat.getEtatCreer();
        iduser = u;
        if (getFille() != null)
        {
            foreach (ActePersonne lien in getFille().Cast<ActePersonne>())
            {
                lien.etat = etat;
                lien.iduser = u;
            }
        }

        ClassMAPTable result = base.createObject(u, c);
        if (_creerActesNecessaires)
        {
            List<string> ids = FilleIds();
            CreerActesNecessaires(c, this, ids, u, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }
        return result;
    }

    public override void controler(DbConnection connection)
    {
        List<string> ids = NormalizePersonnes(connection, FilleIds());
        TypeActe type = RequireType(connection, idtypeacte);
        idtypeacte = type.id;
        OperationActe operation = ConstanteCommune.ParseOperation(type.operation);
        List<TypeActeChamp> champs = TypeActeChamp.PourType(connection, type.id);
        // Le montant est figé au tarif courant à la création uniquement.
        montant = type.prix;
        Prepare(connection, type, operation, ids, champs);
        bool cibleUtilisee = type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(idactecible);
        CheckStructure(type, operation, ids, cibleUtilisee && operation is OperationActe.CERTIFICATION or OperationActe.LEGALISATION);
        CheckConditionalFields(connection, this, type);
        List<Personne> personnes = PersonnesParIds(connection, ids);
        CheckPreconditions(connection, this, type, operation, personnes, false);

        setFille(ids.Select(idPersonne => (ClassFille)new ActePersonne
        {
            idpersonne = idPersonne,
            etat = etat,
            iduser = iduser
        }).ToArray());
    }

    public override void controlerUpdate(DbConnection connection)
    {
        Acte stored = GetBrut(connection, id) ?? throw new InvalidOperationException("Acte introuvable.");
        if (stored.etat != ApjCore.Constante.ConstanteEtat.getEtatCreer())
            throw new InvalidOperationException("Un acte visé est définitif : il ne peut plus être modifié.");

        List<string> ids = RemplacerPersonnes
            ? NormalizePersonnes(connection, FilleIds())
            : NormalizePersonnes(connection, PersonneIds(connection, id));
        TypeActe type = RequireType(connection, idtypeacte);
        idtypeacte = type.id;
        OperationActe operation = ConstanteCommune.ParseOperation(type.operation);
        List<TypeActeChamp> champs = TypeActeChamp.PourType(connection, type.id);
        Prepare(connection, type, operation, ids, champs);
        bool cibleUtilisee = type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(idactecible);
        CheckStructure(type, operation, ids, cibleUtilisee && operation is OperationActe.CERTIFICATION or OperationActe.LEGALISATION);
        CheckConditionalFields(connection, this, type);
        List<Personne> personnes = PersonnesParIds(connection, ids);
        CheckPreconditions(connection, this, type, operation, personnes, false);

        if (RemplacerPersonnes)
        {
            setFille(ids.Select(idPersonne => (ClassFille)new ActePersonne
            {
                idpersonne = idPersonne,
                etat = etat,
                iduser = iduser
            }).ToArray());
        }
    }

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);

        etat = ApjCore.Constante.ConstanteEtat.getEtatCreer();
        iduser = u;
        setMode("modif");
        int resultat = updateToTableWithHisto(u, c);
        if (RemplacerPersonnes)
        {
            foreach (ActePersonne ancienne in Data.Db.Query<ActePersonne>(c,
                "SELECT id, idacte, idpersonne, etat, iduser FROM acte_personne WHERE idacte = ?", id))
            {
                ancienne.deleteToTableWithHisto(u, c);
            }
            ClassFille[] filles = getFille() ?? Array.Empty<ClassFille>();
            foreach (ActePersonne lien in filles.Cast<ActePersonne>())
            {
                new ActePersonne
                {
                    idacte = id,
                    idpersonne = lien.idpersonne,
                    etat = ApjCore.Constante.ConstanteEtat.getEtatCreer(),
                    iduser = u
                }.createObject(u, c);
            }
        }
        return resultat;
    }

    public override void controlerDelete(DbConnection c)
    {
        Acte stored = GetBrut(c, id) ?? throw new InvalidOperationException("Acte introuvable.");
        if (stored.etat >= ApjCore.Constante.ConstanteEtat.getEtatValider())
            throw new InvalidOperationException("Un acte visé est définitif : il ne peut pas être supprimé.");
        if (Convert.ToInt32(Data.Db.Scalar(c,
            "SELECT COUNT(*) FROM acte WHERE idactecible = ? OR idacteprecedent = ?", id, id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : cet acte est utilisé comme cible ou acte précédent.");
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
        if (acte.etat == ApjCore.Constante.ConstanteEtat.getEtatValider())
            throw new InvalidOperationException("Cet acte est déjà visé.");
        if (acte.etat != ApjCore.Constante.ConstanteEtat.getEtatCreer())
            throw new InvalidOperationException("Seul un acte à l'état créé peut être visé.");

        // (2) revérifier toutes les préconditions
        TypeActe type = RequireType(connection, acte.idtypeacte);
        OperationActe operation = ConstanteCommune.ParseOperation(type.operation);
        List<string> ids = PersonneIds(connection, acte.id);
        List<Personne> personnes = PersonnesBrutes(connection, acte.id);
        bool cibleUtilisee = type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(acte.idactecible);
        CheckStructure(type, operation, ids, cibleUtilisee && operation is OperationActe.CERTIFICATION or OperationActe.LEGALISATION);
        CheckConditionalFields(connection, acte, type);
        CheckPreconditions(connection, acte, type, operation, personnes, true);

        // (3) appliquer les effets du type
        AppliquerEffets(connection, acte, type, personnes, user);
        this.Avertissement = acte.Avertissement;

        // (4) état validé dans la même transaction
        acte.setMode("modif");
        acte.setEtat(ApjCore.Constante.ConstanteEtat.getEtatValider());
        acte.iduser = user;
        acte.updateToTableWithHisto(user, connection);
        return acte;
    }

    private static void AppliquerEffets(DbConnection connection, Acte acte, TypeActe type, List<Personne> personnes,
        string user)
    {
        DateTime dateEffet = acte.DateEvenementEffective;
        switch (ConstanteCommune.ParseOperation(type.operation))
        {
            case OperationActe.NAISSANCE:
            {
                Personne bebe = personnes[0];
                string idLogement = acte.idlogement;
                // Le logement de l'acte prime ; sinon on se réfère d'abord au père,
                // puis à la mère (cf. demande métier naissance).
                if (string.IsNullOrWhiteSpace(idLogement) && !string.IsNullOrWhiteSpace(bebe.idpere))
                {
                    ResidenceActuelle pere = ResidenceActuelle(connection, bebe.idpere);
                    idLogement = pere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement) && !string.IsNullOrWhiteSpace(bebe.idmere))
                {
                    ResidenceActuelle mere = ResidenceActuelle(connection, bebe.idmere);
                    idLogement = mere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement))
                {
                    ResidenceActuelle bebeResidence = ResidenceActuelle(connection, bebe.id);
                    idLogement = bebeResidence?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement))
                {
                    acte.Avertissement = "Aucun logement n'a été trouvé pour la résidence du nouveau-né : "
                        + "aucune résidence n'a été créée.";
                    break;
                }
                Residence.EnregistrerNaissance(connection, bebe.id, idLogement,
                    bebe.datenaissance ?? dateEffet, acte.id, user);
                break;
            }
            case OperationActe.DECES:
            {
                Personne defunt = personnes[0];
                defunt.datedeces = dateEffet;
                defunt.AutoriserDateDeces();
                defunt.updateObject(user, connection);
                Mariage ouvert = MariageOuvert(connection, defunt.id);
                if (ouvert != null)
                {
                    ouvert.idactefin = acte.id;
                    ouvert.updateObject(user, connection);
                }
                break;
            }
            case OperationActe.MARIAGE:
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
            case OperationActe.DIVORCE:
            {
                Mariage mariage = MariageEntre(connection, personnes[0].id, personnes[1].id)
                    ?? throw new InvalidOperationException("Aucun mariage ouvert entre ces deux personnes.");
                mariage.idactefin = acte.id;
                mariage.updateObject(user, connection);
                break;
            }
            case OperationActe.DEMENAGEMENT:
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

    private static void CheckPreconditions(DbConnection connection, Acte acte, TypeActe type, OperationActe operation,
        List<Personne> personnes, bool visa)
    {
        DateTime dateEffet = acte.DateEvenementEffective;
        // Une certification ou une légalisation ne produit aucun effet métier :
        // elle peut porter sur un acte dont les personnes sont depuis décédées.
        bool sansEffet = operation is OperationActe.CERTIFICATION or OperationActe.LEGALISATION;

        foreach (Personne personne in personnes)
        {
            if (personne.datedeces.HasValue
                && !sansEffet
                && operation is not (OperationActe.DECES or OperationActe.DIVORCE))
            {
                throw new InvalidOperationException($"La personne {Nom(personne)} est décédée : aucun nouvel acte ne peut la concerner.");
            }
        }

        switch (operation)
        {
            case OperationActe.NAISSANCE:
            {
                Personne bebe = personnes[0];
                if (ExisteActeOperationEtat(connection, bebe.id, operation,
                    ApjCore.Constante.ConstanteEtat.getEtatValider(), acte.id))
                    throw new InvalidOperationException("Un acte de naissance visé existe déjà pour cette personne.");
                ControlerParents(connection, bebe, acte, dateEffet);
                break;
            }
            case OperationActe.DECES:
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
            case OperationActe.MARIAGE:
            {
                Personne un = personnes[0];
                Personne deux = personnes[1];
                if (un.id == deux.id)
                    throw new InvalidOperationException("Les deux époux doivent être deux personnes distinctes.");
                if (un.datedeces.HasValue || deux.datedeces.HasValue)
                    throw new InvalidOperationException("Les deux époux doivent être vivants.");
                int ageMariage = Math.Max(ConstanteCommune.AgeMinimumMariage, type.ageminimum ?? 0);
                if (Age(un, dateEffet) < ageMariage || Age(deux, dateEffet) < ageMariage)
                    throw new InvalidOperationException($"L'âge minimum du mariage est de {ageMariage} ans.");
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
            case OperationActe.DIVORCE:
            {
                if (personnes[0].id == personnes[1].id)
                    throw new InvalidOperationException("Les deux époux doivent être deux personnes distinctes.");
                if (MariageEntre(connection, personnes[0].id, personnes[1].id) == null)
                    throw new InvalidOperationException("Aucun mariage ouvert n'existe entre ces deux personnes : le divorce est impossible.");
                break;
            }
            case OperationActe.DEMENAGEMENT:
                ControlerDemenagement(connection, acte, personnes, dateEffet);
                break;
            case OperationActe.RESIDENCE:
            {
                Personne titulaire = personnes[0];
                if (titulaire.datedeces.HasValue)
                    throw new InvalidOperationException("Le titulaire est décédé : aucun certificat de résidence possible.");
                if (ResidenceActuelle(connection, titulaire.id) == null)
                    throw new InvalidOperationException("Le titulaire n'a aucune résidence actuelle.");
                break;
            }
            case OperationActe.CERTIFICATION:
            case OperationActe.LEGALISATION:
            {
                if (type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(acte.idactecible))
                    RequireCibleValidee(connection, acte.idactecible);
                break;
            }
            case OperationActe.CIN:
            {
                Personne titulaire = personnes[0];
                if (titulaire.datedeces.HasValue)
                    throw new InvalidOperationException("Le titulaire est décédé : aucune CIN possible.");
                int ageCin = Math.Max(ConstanteCommune.AgeMinimumCin, type.ageminimum ?? 0);
                if (Age(titulaire, acte.dateacte ?? DateTime.Today) < ageCin)
                    throw new InvalidOperationException($"L'âge minimum pour une CIN est de {ageCin} ans.");
                if (ExisteActeOperationEtat(connection, titulaire.id, operation,
                    ApjCore.Constante.ConstanteEtat.getEtatCreer(), acte.id))
                    throw new InvalidOperationException("Une autre demande de CIN est déjà à l'état créé pour cette personne.");
                string dernierCin = DernierActeOperationVise(connection, titulaire.id, operation, acte.id);
                if (dernierCin != null && string.IsNullOrWhiteSpace(acte.idacteprecedent))
                    acte.idacteprecedent = dernierCin;
                break;
            }
            case OperationActe.AUTRE:
                break;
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
            if (pere.id == bebe.id)
                throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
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
            if (mere.id == bebe.id)
                throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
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

    private void Prepare(DbConnection connection, TypeActe type, OperationActe operation, List<string> ids,
        IReadOnlyCollection<TypeActeChamp> champs)
    {
        if (string.IsNullOrWhiteSpace(idlogement)) idlogement = null;
        if (string.IsNullOrWhiteSpace(idacteprecedent)) idacteprecedent = null;
        if (string.IsNullOrWhiteSpace(idactecible)) idactecible = null;
        if (string.IsNullOrWhiteSpace(designation)) designation = null;

        HashSet<string> configures = new(
            champs.Select(champ => champ.nomchamp), StringComparer.OrdinalIgnoreCase);

        if (!configures.Contains("idlogement")) idlogement = null;
        if (!configures.Contains("idacteprecedent"))
        {
            idacteprecedent = null;
            dateexpiration = null;
        }
        if (!configures.Contains("idactecible")) idactecible = null;
        if (!configures.Contains("designation")) designation = null;
        if (!configures.Contains("dateevenement")) dateevenement = null;

        if (operation == OperationActe.NAISSANCE && ids.Count == 1)
            AppliquerParentsNaissance(connection, ids[0]);

        if (operation == OperationActe.NAISSANCE && configures.Contains("idlogement")
            && string.IsNullOrWhiteSpace(idlogement) && ids.Count == 1)
        {
            Personne bebe = Personne.Get(connection, ids[0]);
            if (bebe != null)
            {
                string pereLogement = string.IsNullOrWhiteSpace(bebe.idpere)
                    ? null : ResidenceActuelle(connection, bebe.idpere)?.idlogement;
                string mereLogement = string.IsNullOrWhiteSpace(bebe.idmere)
                    ? null : ResidenceActuelle(connection, bebe.idmere)?.idlogement;
                string bebeLogement = ResidenceActuelle(connection, bebe.id)?.idlogement;
                idlogement = !string.IsNullOrWhiteSpace(pereLogement)
                    ? pereLogement
                    : !string.IsNullOrWhiteSpace(mereLogement) ? mereLogement : bebeLogement;
            }
        }

        if (type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(idactecible))
        {
            Acte cible = RequireCibleValidee(connection, idactecible);
            idcommune = cible.idcommune;
            iddemandeur = cible.iddemandeur;
            dateevenement = cible.dateevenement ?? cible.dateacte;
        }
        else
        {
            idactecible = null;
            if (type.ciblepossible != 1) designation = null;
        }

        dateacte ??= DateTime.Today;
        // La commune de délivrance peut être choisie. À défaut, elle se déduit
        // des personnes concernées, du demandeur ou du logement de destination.
        bool communeDeCible = type.ciblepossible == 1 && !string.IsNullOrWhiteSpace(idactecible);
        if (operation == OperationActe.MARIAGE && string.IsNullOrWhiteSpace(idcommune))
            throw new InvalidOperationException("Choisissez la commune où le mariage sera célébré.");
        if (!communeDeCible && string.IsNullOrWhiteSpace(idcommune))
        {
            idcommune = CommuneDeReference(connection, ids)
                ?? CommuneDePersonne(connection, iddemandeur, true)
                ?? CommuneDuLogement(connection, idlogement);
        }
        if (string.IsNullOrWhiteSpace(idcommune)
            || Convert.ToInt32(Data.Db.Scalar(connection,
                "SELECT COUNT(*) FROM commune WHERE id = ?", idcommune) ?? 0) == 0)
            throw new InvalidOperationException("La commune de délivrance est obligatoire et doit exister.");
        if (string.IsNullOrWhiteSpace(iddemandeur))
            throw new InvalidOperationException("Le demandeur est obligatoire.");
        if (Personne.Get(connection, iddemandeur) == null)
            throw new InvalidOperationException("Le demandeur doit être une personne enregistrée.");

        if (dateevenement.HasValue && dateevenement > dateacte)
            throw new InvalidOperationException("La date de l'événement ne peut pas être postérieure à la date de l'acte.");

        if ((configures.Contains("idacteprecedent") || operation == OperationActe.CIN) && ids.Count > 0)
        {
            dateexpiration = null;
            if (type.dureevaliditemois.HasValue && type.dureevaliditemois.Value > 0)
                dateexpiration = dateacte.Value.AddMonths(type.dureevaliditemois.Value);
            if (string.IsNullOrWhiteSpace(idacteprecedent))
                idacteprecedent = DernierActeOperationVise(connection, ids[0], operation, id);
            if (!string.IsNullOrWhiteSpace(idacteprecedent)
                && Convert.ToInt32(Data.Db.Scalar(connection,
                    "SELECT COUNT(*) FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
                    "JOIN type_acte t ON t.id = a.idtypeacte " +
                    "WHERE a.id = ? AND t.operation = ? AND a.etat = ? AND ap.idpersonne = ?",
                    idacteprecedent, ConstanteCommune.Operation(operation),
                    ApjCore.Constante.ConstanteEtat.getEtatValider(), ids[0]) ?? 0) == 0)
                throw new InvalidOperationException("L'acte précédent doit être un acte visé de la personne concernée pour cette opération.");
        }
    }

    private static void CheckStructure(TypeActe type, OperationActe operation, List<string> ids,
        bool ignorerMaximum = false)
    {
        if (ids.Count == 0)
            throw new InvalidOperationException("Au moins une personne concernée est obligatoire.");

        // Règles métier d'opération : les bornes du type ne peuvent pas les
        // contredire (mariage/divorce = 2 époux, actes individuels = 1).
        if (operation is OperationActe.MARIAGE or OperationActe.DIVORCE)
        {
            if (ids.Count != 2)
                throw new InvalidOperationException(operation == OperationActe.MARIAGE
                    ? "Un acte de mariage concerne exactement deux époux."
                    : "Un acte de divorce concerne exactement deux époux.");
            return;
        }
        if (operation is OperationActe.NAISSANCE or OperationActe.DECES
            or OperationActe.RESIDENCE or OperationActe.CIN)
        {
            if (ids.Count != 1)
                throw new InvalidOperationException("Ce type d'acte concerne exactement une personne.");
            return;
        }

        // Pour une certification/légalisation, les personnes sont reprises de la
        // cible : PERSONNESMAX ne doit donc pas s'appliquer à ce groupe hérité (§5.8).
        if (ids.Count < type.personnesmin
            || (!ignorerMaximum && type.personnesmax.HasValue && ids.Count > type.personnesmax.Value))
        {
            string maximum = ignorerMaximum
                ? "un nombre illimité"
                : type.personnesmax?.ToString() ?? "un nombre illimité";
            throw new InvalidOperationException($"Ce type d'acte concerne entre {type.personnesmin} et "
                + maximum + " personne(s).");
        }
    }

    private static void CheckConditionalFields(DbConnection connection, Acte acte, TypeActe type)
    {
        if (acte.montant < 0)
            throw new InvalidOperationException("Le montant ne peut pas être négatif.");

        foreach (TypeActeChamp champ in TypeActeChamp.PourType(connection, type.id))
        {
            if (champ.obligatoire != 1) continue;
            if (!EstChampRenseigne(acte, champ.nomchamp))
                throw new InvalidOperationException(TypeActeChamp.Libelle(champ.nomchamp)
                    + " est obligatoire pour ce type d'acte.");
        }

        if (type.ciblepossible == 1 && string.IsNullOrWhiteSpace(acte.idactecible)
            && string.IsNullOrWhiteSpace(acte.designation))
            throw new InvalidOperationException("Une cible ou une désignation est obligatoire.");
    }

    private static bool EstChampRenseigne(Acte acte, string nomChamp)
    {
        return (nomChamp ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "dateevenement" => acte.dateevenement.HasValue,
            "idlogement" => !string.IsNullOrWhiteSpace(acte.idlogement),
            "idacteprecedent" => !string.IsNullOrWhiteSpace(acte.idacteprecedent),
            "idactecible" => !string.IsNullOrWhiteSpace(acte.idactecible),
            "designation" => !string.IsNullOrWhiteSpace(acte.designation),
            _ => true
        };
    }

    private static Acte RequireCibleValidee(DbConnection connection, string idCible)
    {
        Acte cible = GetBrut(connection, idCible)
            ?? throw new InvalidOperationException("L'acte cible est introuvable.");
        if (cible.etat != ApjCore.Constante.ConstanteEtat.getEtatValider())
            throw new InvalidOperationException("L'acte cible doit être visé.");
        OperationActe operationCible = ConstanteCommune.ParseOperation(RequireType(connection, cible.idtypeacte).operation);
        if (operationCible is OperationActe.CERTIFICATION or OperationActe.LEGALISATION)
            throw new InvalidOperationException("Une certification ou légalisation ne peut pas être une cible.");
        return cible;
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
                idtypeacte = necessaire.idtyperequis,
                idcommune = acte.idcommune,
                iddemandeur = acte.iddemandeur,
                dateacte = acte.dateacte,
                dateevenement = acte.dateevenement,
                idlogement = acte.idlogement,
                montant = typeRequis.prix,
                designation = acte.designation,
                etat = ApjCore.Constante.ConstanteEtat.getEtatCreer(),
                iduser = user,
                Avertissement = null
            };
            enfant.setFille(ids.Select(idPersonne => (ClassFille)new ActePersonne
            {
                idpersonne = idPersonne,
                etat = ApjCore.Constante.ConstanteEtat.getEtatCreer(),
                iduser = user
            }).ToArray());
            enfant._creerActesNecessaires = false;
            // Passage par le chemin métier normal (contrôler() + insertion mère/filles).
            enfant.createObject(user, connection);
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

    public static string DernierActeTypeVise(DbConnection connection, string idPersonne, string idType, string exclude = null)
    {
        string exclusion = string.IsNullOrWhiteSpace(exclude) ? string.Empty : " AND a.id <> ?";
        List<object> parameters = new()
        {
            idPersonne,
            idType,
            ApjCore.Constante.ConstanteEtat.getEtatValider()
        };
        if (!string.IsNullOrWhiteSpace(exclude)) parameters.Add(exclude);
        return Data.Db.Scalar<string>(connection,
            "SELECT id FROM (SELECT a.id FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "WHERE ap.idpersonne = ? AND a.idtypeacte = ? AND a.etat = ?" + exclusion + " " +
            "ORDER BY a.dateacte DESC, a.id DESC) WHERE ROWNUM = 1",
            parameters.ToArray());
    }

    public static string DernierActeOperationVisePublic(DbConnection connection, string idPersonne,
        OperationActe operation, string exclude = null)
    {
        return DernierActeOperationVise(connection, idPersonne, operation, exclude);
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
        return TypeActe.Get(connection, id)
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

    /// <summary>Commune de la résidence actuelle (ou dernière connue) : logement -> fokontany -> commune.</summary>
    private static string CommuneDePersonne(DbConnection connection, string idPersonne, bool historique = false)
    {
        if (string.IsNullOrWhiteSpace(idPersonne)) return null;
        string commune = Data.Db.Scalar<string>(connection,
            "SELECT f.idcommune FROM residence_actuelle r JOIN logement l ON l.id = r.idlogement " +
            "JOIN fokontany f ON f.id = l.idfokontany WHERE r.idpersonne = ?", idPersonne);
        if (!string.IsNullOrWhiteSpace(commune) || !historique) return commune;
        return Data.Db.Scalar<string>(connection,
            "SELECT idcommune FROM (SELECT f.idcommune FROM residence r JOIN logement l ON l.id = r.idlogement " +
            "JOIN fokontany f ON f.id = l.idfokontany WHERE r.idpersonne = ? " +
            "ORDER BY r.datedebut DESC, r.id DESC) WHERE ROWNUM = 1", idPersonne);
    }

    private static string CommuneDuLogement(DbConnection connection, string idLogement)
    {
        if (string.IsNullOrWhiteSpace(idLogement)) return null;
        return Data.Db.Scalar<string>(connection,
            "SELECT f.idcommune FROM logement l JOIN fokontany f ON f.id = l.idfokontany WHERE l.id = ?",
            idLogement);
    }

    private static string CommuneDeReference(DbConnection connection, List<string> ids)
    {
        if (ids == null) return null;
        foreach (string idPersonne in ids)
        {
            string commune = CommuneDePersonne(connection, idPersonne, true);
            if (!string.IsNullOrWhiteSpace(commune)) return commune;
        }
        // Nouveau-né : la résidence du père puis de la mère fait foi.
        foreach (string idPersonne in ids)
        {
            Personne personne = Personne.Get(connection, idPersonne);
            if (personne == null) continue;
            foreach (string parent in new[] { personne.idpere, personne.idmere })
            {
                string commune = CommuneDePersonne(connection, parent, true);
                if (!string.IsNullOrWhiteSpace(commune)) return commune;
            }
        }
        return null;
    }

    private static bool ExisteActeOperationEtat(DbConnection connection, string idPersonne,
        OperationActe operation, int etat, string exclude)
    {
        string exclusion = string.IsNullOrWhiteSpace(exclude) ? string.Empty : " AND a.id <> ?";
        List<object> parameters = new()
        {
            idPersonne,
            ConstanteCommune.Operation(operation),
            etat
        };
        if (!string.IsNullOrWhiteSpace(exclude)) parameters.Add(exclude);
        return Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "JOIN type_acte t ON t.id = a.idtypeacte " +
            "WHERE ap.idpersonne = ? AND t.operation = ? AND a.etat = ?" + exclusion,
            parameters.ToArray()) ?? 0) > 0;
    }

    private static string DernierActeOperationVise(DbConnection connection, string idPersonne,
        OperationActe operation, string exclude = null)
    {
        string exclusion = string.IsNullOrWhiteSpace(exclude) ? string.Empty : " AND a.id <> ?";
        List<object> parameters = new()
        {
            idPersonne,
            ConstanteCommune.Operation(operation),
            ApjCore.Constante.ConstanteEtat.getEtatValider()
        };
        if (!string.IsNullOrWhiteSpace(exclude)) parameters.Add(exclude);
        return Data.Db.Scalar<string>(connection,
            "SELECT id FROM (SELECT a.id FROM acte a JOIN acte_personne ap ON ap.idacte = a.id " +
            "JOIN type_acte t ON t.id = a.idtypeacte " +
            "WHERE ap.idpersonne = ? AND t.operation = ? AND a.etat = ?" + exclusion + " " +
            "ORDER BY a.dateacte DESC, a.id DESC) WHERE ROWNUM = 1",
            parameters.ToArray());
    }

    private static List<Personne> PersonnesParIds(DbConnection connection, List<string> ids)
    {
        List<Personne> personnes = new();
        foreach (string idPersonne in ids)
        {
            Personne personne = Personne.Get(connection, idPersonne)
                ?? throw new InvalidOperationException("Personne concernée introuvable : " + idPersonne);
            personnes.Add(personne);
        }
        return personnes;
    }

    private void AppliquerParentsNaissance(DbConnection connection, string idBebe)
    {
        string pere = string.IsNullOrWhiteSpace(idpere) ? null : idpere.Trim();
        string mere = string.IsNullOrWhiteSpace(idmere) ? null : idmere.Trim();
        if (pere == null && mere == null) return;
        Personne bebe = Personne.Get(connection, idBebe);
        if (bebe == null) return;
        if (pere != null) bebe.idpere = pere;
        if (mere != null) bebe.idmere = mere;
        if (bebe.idpere == bebe.id) throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
        if (bebe.idmere == bebe.id) throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
        if (!string.IsNullOrWhiteSpace(bebe.idpere) && bebe.idpere == bebe.idmere)
            throw new InvalidOperationException("Le père et la mère doivent être deux personnes distinctes.");
        Personne.Update(connection, bebe, iduser ?? "0");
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
        "dateexpiration, idacteprecedent, idactecible, designation FROM acte";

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
    public string getIdactecible() => idactecible;
    public void setIdactecible(string value) => idactecible = value;
    public string getDesignation() => designation;
    public void setDesignation(string value) => designation = value;
}
