using System.Data.Common;
using ApjCore.Utilitaire;

namespace commune.Services;

/// <summary>
/// Cycle de vie des actes : création (aucun effet), modification/suppression
/// à l'état créé, et visa transactionnel avec effets (docs/projet.md §4, §5).
/// </summary>
public sealed class ActeService
{
    private readonly ReferenceService references = new();

    // ------------------------------------------------------------------
    // Lectures
    // ------------------------------------------------------------------

    public List<ActeLib> Liste(DbConnection connection, string recherche, string idType, string etat, string idCommune,
        DateTime? du, DateTime? au)
    {
        string sql = "SELECT * FROM acte_lib WHERE 1=1";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            sql += " AND (UPPER(demandeurlib) LIKE UPPER(?) OR UPPER(id) LIKE UPPER(?) OR UPPER(designation) LIKE UPPER(?))";
            string motif = "%" + recherche.Trim() + "%";
            args.Add(motif);
            args.Add(motif);
            args.Add(motif);
        }
        if (!string.IsNullOrWhiteSpace(idType))
        {
            sql += " AND idtypeacte = ?";
            args.Add(idType);
        }
        if (!string.IsNullOrWhiteSpace(etat))
        {
            sql += " AND etat = ?";
            args.Add(Convert.ToInt32(etat));
        }
        if (!string.IsNullOrWhiteSpace(idCommune))
        {
            sql += " AND idcommune = ?";
            args.Add(idCommune);
        }
        if (du.HasValue)
        {
            sql += " AND dateacte >= ?";
            args.Add(du.Value.Date);
        }
        if (au.HasValue)
        {
            sql += " AND dateacte < ?";
            args.Add(au.Value.Date.AddDays(1));
        }
        sql += " ORDER BY dateacte DESC, id DESC";
        return Data.Db.Query<ActeLib>(connection, sql, args.ToArray());
    }

    public ActeLib Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<ActeLib>(connection, "SELECT * FROM acte_lib WHERE id = ?", id);
    }

    public Acte GetBrut(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Acte>(connection, SqlSelectActe + " WHERE id = ?", id);
    }

    public List<PersonneLib> Personnes(DbConnection connection, string idActe)
    {
        return Data.Db.Query<PersonneLib>(connection,
            "SELECT p.* FROM personne_lib p JOIN acte_personne ap ON ap.idpersonne = p.id " +
            "WHERE ap.idacte = ? ORDER BY p.nom, p.prenom", idActe);
    }

    public List<Personne> PersonnesBrutes(DbConnection connection, string idActe)
    {
        return Data.Db.Query<Personne>(connection,
            "SELECT p.id, p.nom, p.prenom, p.idsexe, p.datenaissance, p.lieunaissance, p.idpere, p.idmere, p.datedeces " +
            "FROM personne p JOIN acte_personne ap ON ap.idpersonne = p.id WHERE ap.idacte = ? ORDER BY p.nom, p.prenom", idActe);
    }

    public List<string> PersonneIds(DbConnection connection, string idActe)
    {
        return Data.Db.Query<IdRow>(connection, "SELECT idpersonne AS id FROM acte_personne WHERE idacte = ?", idActe)
            .Select(r => r.id).ToList();
    }

    public ResidenceView ResidenceActuelle(DbConnection connection, string idPersonne)
    {
        return Data.Db.QueryFirst<ResidenceView>(connection,
            "SELECT r.*, l.nom AS logementlib, l.idfokontany, f.nom AS fokontanylib, f.idcommune, c.nom AS communelib, " +
            "l.longitude, l.latitude FROM residence_actuelle r JOIN logement l ON l.id = r.idlogement " +
            "JOIN fokontany f ON f.id = l.idfokontany JOIN commune c ON c.id = f.idcommune " +
            "WHERE r.idpersonne = ?", idPersonne);
    }

    // ------------------------------------------------------------------
    // Création / modification / suppression
    // ------------------------------------------------------------------

    public Acte Create(Acte acte, IEnumerable<string> personneIds, string user, string idLogementEffectif = null)
    {
        using DbConnection connection = Data.Db.Open(out UtilDB database, true);
        try
        {
            Acte created = Create(connection, acte, personneIds, user, idLogementEffectif);
            database.valider();
            return created;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public Acte Create(DbConnection connection, Acte acte, IEnumerable<string> personneIds, string user,
        string idLogementEffectif = null)
    {
        List<string> ids = NormalizePersonnes(connection, personneIds);
        TypeActe type = RequireType(connection, acte.idtypeacte);
        Prepare(connection, acte, type, ids, user, true);
        CheckStructure(acte, type, ids, true);
        if (!string.IsNullOrWhiteSpace(idLogementEffectif))
            acte.idlogement = idLogementEffectif;

        acte.id = NextId(connection, "ACT", "getseq_acte");
        acte.etat = ConstanteCommune.EtatCree;
        acte.iduser = user;
        acte.createObject(user, connection);

        foreach (string idPersonne in ids)
        {
            ActePersonne lien = new()
            {
                id = NextId(connection, "APE", "getseq_acte_personne"),
                idacte = acte.id,
                idpersonne = idPersonne,
                etat = ConstanteCommune.EtatCree,
                iduser = user
            };
            lien.createObject(user, connection);
        }

        CreerActesNecessaires(connection, acte, ids, user, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        return acte;
    }

    public void Update(Acte acte, IEnumerable<string> personneIds, string user)
    {
        using DbConnection connection = Data.Db.Open(out UtilDB database, true);
        try
        {
            Update(connection, acte, personneIds, user);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void Update(DbConnection connection, Acte acte, IEnumerable<string> personneIds, string user)
    {
        Acte stored = GetBrut(connection, acte.id) ?? throw new InvalidOperationException("Acte introuvable.");
        if (stored.etat != ConstanteCommune.EtatCree)
            throw new InvalidOperationException("Un acte visé est définitif : il ne peut plus être modifié.");

        List<string> ids = NormalizePersonnes(connection, personneIds);
        TypeActe type = RequireType(connection, acte.idtypeacte);
        Prepare(connection, acte, type, ids, user, false);
        CheckStructure(acte, type, ids, true);
        acte.etat = ConstanteCommune.EtatCree;
        acte.iduser = stored.iduser;

        acte.setMode("modif");
        acte.updateToTableWithHisto(user, connection);

        foreach (ActePersonne lien in LoadLiens(connection, acte.id))
            lien.deleteToTableWithHisto(user, connection);
        foreach (string idPersonne in ids)
        {
            ActePersonne lien = new()
            {
                id = NextId(connection, "APE", "getseq_acte_personne"),
                idacte = acte.id,
                idpersonne = idPersonne,
                etat = ConstanteCommune.EtatCree,
                iduser = user
            };
            lien.createObject(user, connection);
        }
    }

    public void Delete(string id, string user)
    {
        using DbConnection connection = Data.Db.Open(out UtilDB database, true);
        try
        {
            Acte stored = GetBrut(connection, id) ?? throw new InvalidOperationException("Acte introuvable.");
            if (stored.etat != ConstanteCommune.EtatCree)
                throw new InvalidOperationException("Un acte visé est définitif : il ne peut pas être supprimé.");
            foreach (ActePersonne lien in LoadLiens(connection, id))
                lien.deleteToTableWithHisto(user, connection);
            stored.deleteToTableWithHisto(user, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    // ------------------------------------------------------------------
    // Visa transactionnel
    // ------------------------------------------------------------------

    public List<string> Viser(string id, string user)
    {
        using DbConnection connection = Data.Db.Open(out UtilDB database, true);
        try
        {
            List<string> avertissements = Viser(connection, id, user);
            database.valider();
            return avertissements;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public List<string> Viser(DbConnection connection, string id, string user)
    {
        // (1) relire et verrouiller l'acte
        Acte acte = Data.Db.QueryFirst<Acte>(connection, SqlSelectActe + " WHERE id = ? FOR UPDATE", id)
            ?? throw new InvalidOperationException("Acte introuvable.");
        if (acte.etat == ConstanteCommune.EtatVise)
            throw new InvalidOperationException("Cet acte est déjà visé.");
        if (acte.etat != ConstanteCommune.EtatCree)
            throw new InvalidOperationException("Seul un acte à l'état créé peut être visé.");

        // (2) revérifier toutes les préconditions
        TypeActe type = RequireType(connection, acte.idtypeacte);
        List<string> ids = PersonneIds(connection, id);
        List<Personne> personnes = PersonnesBrutes(connection, id);
        CheckStructure(acte, type, ids, false);
        List<string> avertissements = CheckVisa(connection, acte, type, personnes, ids);

        // (3) appliquer les effets du type
        AppliquerEffets(connection, acte, type, personnes, user, avertissements);

        // (4) état validé dans la même transaction
        acte.setMode("modif");
        acte.setEtat(ConstanteCommune.EtatVise);
        acte.iduser = user;
        acte.updateToTableWithHisto(user, connection);
        return avertissements;
    }

    private void AppliquerEffets(DbConnection connection, Acte acte, TypeActe type, List<Personne> personnes,
        string user, List<string> avertissements)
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
                    ResidenceView mere = ResidenceActuelle(connection, bebe.idmere);
                    idLogement = mere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement) && !string.IsNullOrWhiteSpace(bebe.idpere))
                {
                    ResidenceView pere = ResidenceActuelle(connection, bebe.idpere);
                    idLogement = pere?.idlogement;
                }
                if (string.IsNullOrWhiteSpace(idLogement))
                {
                    avertissements.Add("Aucun logement trouvé (ni sur l'acte, ni chez la mère, ni chez le père) : aucune résidence n'a été ouverte.");
                    break;
                }
                DateTime dateResidence = bebe.datenaissance ?? dateEffet;
                InsertResidence(connection, bebe.id, idLogement, dateResidence, acte.id, user);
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
                {
                    InsertResidence(connection, personne.id, acte.idlogement, dateEffet, acte.id, user);
                }
                break;
            }
            default:
                // RESIDENCE, CERTIFICATION, LEGALISATION, CIN : aucun effet sur les données.
                break;
        }
    }

    // ------------------------------------------------------------------
    // Contrôles
    // ------------------------------------------------------------------

    private List<string> CheckVisa(DbConnection connection, Acte acte, TypeActe type, List<Personne> personnes,
        List<string> ids)
    {
        List<string> avertissements = new();
        DateTime dateEffet = acte.DateEvenementEffective;

        // Règle transversale : une personne décédée ne peut être concernée que
        // par un acte de décès ou un divorce déjà en cours.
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
                if (ExisteActeVise(connection, bebe.id, ConstanteCommune.TypeNaissance, acte.id))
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
                if (acte.dateevenement.Value < defunt.datenaissance.Value)
                    throw new InvalidOperationException("La date du décès ne peut pas précéder la naissance.");
                break;
            }
            case ConstanteCommune.TypeMariage:
            {
                Personne un = personnes[0];
                Personne deux = personnes[1];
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
            {
                ControlerDemenagement(connection, acte, personnes, dateEffet);
                break;
            }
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
        return avertissements;
    }

    private void ControlerParents(DbConnection connection, Personne bebe, Acte acte, DateTime dateEffet)
    {
        if (!string.IsNullOrWhiteSpace(bebe.idpere) && bebe.idpere == bebe.idmere)
            throw new InvalidOperationException("Le père et la mère doivent être deux personnes distinctes.");
        if (!bebe.datenaissance.HasValue)
            throw new InvalidOperationException("La date de naissance du nouveau-né est obligatoire.");
        if (dateEffet < bebe.datenaissance)
            throw new InvalidOperationException("La date de l'acte ne peut pas précéder la naissance.");

        if (!string.IsNullOrWhiteSpace(bebe.idpere))
        {
            Personne pere = references.Personne(connection, bebe.idpere);
            if (pere == null)
                throw new InvalidOperationException("Le père indiqué est introuvable.");
            if (!pere.datenaissance.HasValue)
                throw new InvalidOperationException("La date de naissance du père est obligatoire.");
            if (pere.datenaissance.Value >= bebe.datenaissance.Value)
                throw new InvalidOperationException("Le père doit être né avant l'enfant.");
        }

        if (!string.IsNullOrWhiteSpace(bebe.idmere))
        {
            Personne mere = references.Personne(connection, bebe.idmere);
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
        object logementCount = Data.Db.Scalar(connection, "SELECT COUNT(*) FROM logement WHERE id = ?", acte.idlogement);
        if (logementCount == null || Convert.ToInt32(logementCount) == 0)
            throw new InvalidOperationException("Le logement de destination n'existe pas.");
        ActeService service = new();
        foreach (Personne personne in personnes)
        {
            if (personne.datedeces.HasValue)
                throw new InvalidOperationException($"La personne {service.Nom(personne)} est décédée.");
            ResidenceView actuelle = service.ResidenceActuelle(connection, personne.id);
            if (actuelle != null && actuelle.idlogement == acte.idlogement)
                throw new InvalidOperationException($"La personne {service.Nom(personne)} habite déjà ce logement.");
            DateTime? derniere = Data.Db.Scalar<DateTime?>(connection,
                "SELECT MAX(datedebut) FROM residence WHERE idpersonne = ?", personne.id);
            if (derniere.HasValue && dateEffet <= derniere.Value)
                throw new InvalidOperationException($"La date du déménagement doit être strictement postérieure à la dernière résidence de {service.Nom(personne)}.");
        }
        if (personnes.Count > 1 && !GroupeRelie(connection, personnes.Select(p => p.id).ToList()))
            throw new InvalidOperationException("Les personnes déplacées doivent être reliées par un mariage ouvert ou un lien de filiation.");
    }

    private static bool GroupeRelie(DbConnection connection, List<string> ids)
    {
        HashSet<string> selected = new(ids, StringComparer.OrdinalIgnoreCase);
        Dictionary<string, HashSet<string>> edges = ids.ToDictionary(id => id, _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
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
            "SELECT id, idpere, idmere FROM personne WHERE id IN (" + string.Join(",", ids.Select(_ => "?")) + ")", ids.Cast<object>().ToArray());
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

    private void Prepare(DbConnection connection, Acte acte, TypeActe type, List<string> ids, string user, bool creation)
    {
        if (string.IsNullOrWhiteSpace(acte.idcommune))
            throw new InvalidOperationException("La commune qui délivre l'acte est obligatoire.");
        if (string.IsNullOrWhiteSpace(acte.iddemandeur))
            throw new InvalidOperationException("Le demandeur est obligatoire.");
        if (references.Personne(connection, acte.iddemandeur) == null)
            throw new InvalidOperationException("Le demandeur doit être une personne enregistrée.");
        acte.dateacte ??= DateTime.Today;
        if (!acte.dateevenement.HasValue && type.id == ConstanteCommune.TypeDeces)
            throw new InvalidOperationException("La date de l'événement est obligatoire pour un décès.");
        if (acte.dateevenement.HasValue && acte.dateevenement > acte.dateacte)
            throw new InvalidOperationException("La date de l'événement ne peut pas être postérieure à la date de l'acte.");
        if (acte.idlogement == string.Empty) acte.idlogement = null;
        if (acte.idacteprecedent == string.Empty) acte.idacteprecedent = null;
        acte.montant = acte.montant < 0 ? type.prix : acte.montant;
        if (string.Equals(type.id, ConstanteCommune.TypeCin, StringComparison.OrdinalIgnoreCase) && ids.Count > 0)
        {
            if (type.dureevalabilitemo.HasValue && type.dureevalabilitemo.Value > 0)
                acte.dateexpiration = acte.dateacte.Value.AddMonths(type.dureevalabilitemo.Value);
            if (string.IsNullOrWhiteSpace(acte.idacteprecedent))
                acte.idacteprecedent = DernierCinVise(connection, ids[0], acte.id);
        }
    }

    private void CheckStructure(Acte acte, TypeActe type, List<string> ids, bool creation)
    {
        if (ids.Count == 0)
            throw new InvalidOperationException("Au moins une personne concernée est obligatoire.");
        switch (acte.idtypeacte)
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

        if (string.Equals(type.id, ConstanteCommune.TypeDemenagement, StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(acte.idlogement))
            throw new InvalidOperationException("Le logement de destination est obligatoire pour un déménagement.");
        if ((string.Equals(type.id, ConstanteCommune.TypeCertification, StringComparison.OrdinalIgnoreCase)
             || string.Equals(type.id, ConstanteCommune.TypeLegalisation, StringComparison.OrdinalIgnoreCase))
            && string.IsNullOrWhiteSpace(acte.designation))
            throw new InvalidOperationException("La désignation du document est obligatoire.");
        if (string.Equals(type.id, ConstanteCommune.TypeCertification, StringComparison.OrdinalIgnoreCase)
            && (acte.originalpresente != 1 || acte.copiepresentee != 1))
            throw new InvalidOperationException("Pour une certification, l'original et la copie doivent être présentés (valeurs à 1).");
        if (string.Equals(type.id, ConstanteCommune.TypeLegalisation, StringComparison.OrdinalIgnoreCase)
            && acte.signatairepresent != 1)
            throw new InvalidOperationException("Pour une légalisation, le signataire doit être présent (valeur à 1).");
    }

    private void CreerActesNecessaires(DbConnection connection, Acte acte, List<string> ids, string user, HashSet<string> visited)
    {
        if (!visited.Add(acte.idtypeacte)) return;
        List<TypeActeNecessaire> necessaires = Data.Db.Query<TypeActeNecessaire>(connection,
            "SELECT id, idtypemere, idtyperequis FROM type_acte_necessaire WHERE idtypemere = ?", acte.idtypeacte);
        foreach (TypeActeNecessaire necessaire in necessaires)
        {
            if (visited.Contains(necessaire.idtyperequis)) continue;
            TypeActe typeRequis = references.TypeActe(connection, necessaire.idtyperequis);
            if (typeRequis == null) continue;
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
                etat = ConstanteCommune.EtatCree,
                iduser = user
            };
            enfant.id = NextId(connection, "ACT", "getseq_acte");
            enfant.createObject(user, connection);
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
    // Helpers
    // ------------------------------------------------------------------

    private TypeActe RequireType(DbConnection connection, string id)
    {
        return references.TypeActe(connection, id) ?? throw new InvalidOperationException("Type d'acte inconnu.");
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
            if (references.Personne(connection, id) == null)
                throw new InvalidOperationException("Personne concernée introuvable : " + id);
        }
        return result;
    }

    private static List<ActePersonne> LoadLiens(DbConnection connection, string idActe)
    {
        return Data.Db.Query<ActePersonne>(connection,
            "SELECT id, idacte, idpersonne, etat, iduser FROM acte_personne WHERE idacte = ?", idActe);
    }

    private Mariage MariageOuvert(DbConnection connection, string idPersonne)
    {
        return Data.Db.QueryFirst<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage " +
            "WHERE idactefin IS NULL AND (idconjoint1 = ? OR idconjoint2 = ?)", idPersonne, idPersonne);
    }

    private Mariage MariageEntre(DbConnection connection, string id1, string id2)
    {
        return Data.Db.QueryFirst<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage " +
            "WHERE idactefin IS NULL AND ((idconjoint1 = ? AND idconjoint2 = ?) OR (idconjoint1 = ? AND idconjoint2 = ?))",
            id1, id2, id2, id1);
    }

    private bool EstParentEnfant(Personne un, Personne deux)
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

    private static bool ExisteActeVise(DbConnection connection, string idPersonne, string idType, string exclude)
    {
        return ExisteActeEtat(connection, idPersonne, idType, ConstanteCommune.EtatVise, exclude);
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
            return; // la résidence de ce jour existe déjà
        }
        Residence residence = new()
        {
            id = NextId(connection, "RES", "getseq_residence"),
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

    private string Nom(Personne personne) => (personne.nom + " " + personne.prenom).Trim();

    private const string SqlSelectActe =
        "SELECT id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, " +
        "dateexpiration, idacteprecedent, designation, originalpresente, copiepresentee, signatairepresent FROM acte";

    private sealed class IdRow
    {
        public string id { get; set; }
    }
}
