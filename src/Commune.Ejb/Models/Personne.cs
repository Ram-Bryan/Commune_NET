using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Personne : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public string prenom { get; set; }
    public string idsexe { get; set; }
    public DateTime? datenaissance { get; set; }
    public string lieunaissance { get; set; }
    public string idpere { get; set; }
    public string idmere { get; set; }
    public DateTime? datedeces { get; set; }

    public Personne() { setNomTable("personne"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("PER", "getseq_personne");
        id = makePK(connection);
    }

    public override string[] getMotCles() => new[] { "nom", "prenom" };
    public override string[] getValMotCles() => new[] { "nom", "prenom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getPrenom() => prenom;
    public void setPrenom(string value) => prenom = value;
    public string getIdsexe() => idsexe;
    public void setIdsexe(string value) => idsexe = value;
    public DateTime? getDatenaissance() => datenaissance;
    public void setDatenaissance(DateTime? value) => datenaissance = value;
    public string getLieunaissance() => lieunaissance;
    public void setLieunaissance(string value) => lieunaissance = value;
    public string getIdpere() => idpere;
    public void setIdpere(string value) => idpere = value;
    public string getIdmere() => idmere;
    public void setIdmere(string value) => idmere = value;
    public DateTime? getDatedeces() => datedeces;
    public void setDatedeces(DateTime? value) => datedeces = value;

    public bool EstVivant => !datedeces.HasValue;

    public int AgeAu(DateTime date)
    {
        if (!datenaissance.HasValue) return 0;
        int age = date.Year - datenaissance.Value.Year;
        if (date < datenaissance.Value.AddYears(age)) age--;
        return age;
    }

    private bool dateDecesAutorisee;

    /// <summary>
    /// Autorise l'écriture de DATE_DECES pour l'effet d'un acte de décès.
    /// Les mises à jour manuelles restent, elles, interdites (§5.1).
    /// </summary>
    public void AutoriserDateDeces() { dateDecesAutorisee = true; }

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        // DATE_DECES n'est jamais saisie à la main : seul le visa d'un acte de décès la pose.
        datedeces = null;
        return base.createObject(u, c);
    }

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);
        setMode("modif");
        return updateToTableWithHisto(u, c);
    }

    public override void controler(DbConnection connection)
    {
        Validate(this);
        ControlerParents(connection);
    }

    public override void controlerUpdate(DbConnection connection)
    {
        Personne existing = Get(connection, id) ?? throw new InvalidOperationException("Personne introuvable.");
        if (!dateDecesAutorisee) datedeces = existing.datedeces;
        Validate(this);
        ControlerParents(connection);
    }

    public override void controlerDelete(DbConnection connection)
    {
        if (Count(connection, "SELECT COUNT(*) FROM ACTE WHERE iddemandeur = ?", id) > 0)
            throw new InvalidOperationException("Suppression impossible : cette personne est demandeur d'un acte.");
        if (Count(connection, "SELECT COUNT(*) FROM ACTE_PERSONNE WHERE idpersonne = ?", id) > 0)
            throw new InvalidOperationException("Suppression impossible : cette personne est concernée par un acte.");
        if (Count(connection, "SELECT COUNT(*) FROM RESIDENCE WHERE idpersonne = ?", id) > 0)
            throw new InvalidOperationException("Suppression impossible : cette personne a un historique de résidence.");
        if (Count(connection, "SELECT COUNT(*) FROM MARIAGE WHERE idconjoint1 = ? OR idconjoint2 = ?", id, id) > 0)
            throw new InvalidOperationException("Suppression impossible : cette personne est engagée dans un mariage.");
        if (Count(connection, "SELECT COUNT(*) FROM PERSONNE WHERE idpere = ? OR idmere = ?", id, id) > 0)
            throw new InvalidOperationException("Suppression impossible : cette personne est parent d'une autre personne.");
    }

    public static List<PersonneLib> Liste(DbConnection connection, string recherche = null, string idCommune = null,
        string idFokontany = null, string statut = null)
    {
        string sql = "SELECT * FROM personne_lib WHERE 1=1";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            sql += " AND UPPER(nom || ' ' || prenom) LIKE UPPER(?)";
            args.Add("%" + recherche.Trim() + "%");
        }
        if (!string.IsNullOrWhiteSpace(idCommune))
        {
            sql += " AND idcommune = ?";
            args.Add(idCommune);
        }
        if (!string.IsNullOrWhiteSpace(idFokontany))
        {
            sql += " AND idfokontany = ?";
            args.Add(idFokontany);
        }
        if (statut == "vivant") sql += " AND datedeces IS NULL";
        else if (statut == "decede") sql += " AND datedeces IS NOT NULL";
        return Data.Db.Query<PersonneLib>(connection, sql + " ORDER BY nom, prenom", args.ToArray());
    }

    public static List<Personne> Personnes(DbConnection connection, string filtre = null)
    {
        string sql = "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces FROM personne";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(filtre))
        {
            sql += " WHERE UPPER(nom || ' ' || prenom) LIKE UPPER(?)";
            args.Add("%" + filtre.Trim() + "%");
        }
        return Data.Db.Query<Personne>(connection, sql + " ORDER BY nom, prenom", args.ToArray());
    }

    public static PersonneLib GetLib(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<PersonneLib>(connection, "SELECT * FROM personne_lib WHERE id = ?", id);
    }

    public static Personne Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Personne>(connection,
            "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces FROM personne WHERE id = ?", id);
    }

    public static Personne Create(DbConnection connection, Personne personne, string user, string idLogement = null,
        DateTime? dateDebut = null)
    {
        personne.id = null;
        personne.datedeces = null;
        personne.createObject(user, connection);
        AjouterResidenceInitiale(connection, personne.id, idLogement, dateDebut, user);
        return personne;
    }

    /// <summary>
    /// Option « reprise de données » (§5.1) : ouvre la résidence initiale d'une
    /// personne sans acte de résidence. Ne fait rien si aucun logement n'est choisi.
    /// </summary>
    public static void AjouterResidenceInitiale(DbConnection connection, string idPersonne, string idLogement,
        DateTime? dateDebut, string user)
    {
        if (string.IsNullOrWhiteSpace(idLogement)) return;
        Residence residence = new()
        {
            idpersonne = idPersonne,
            idlogement = idLogement,
            datedebut = dateDebut ?? DateTime.Today,
            idactedebut = null
        };
        residence.createObject(user, connection);
    }

    public static void Update(DbConnection connection, Personne personne, string user)
    {
        personne.updateObject(user, connection);
    }

    public static void Delete(DbConnection connection, string id, string user)
    {
        Personne personne = Get(connection, id) ?? throw new InvalidOperationException("Personne introuvable.");
        personne.deleteToTableWithHisto(user, connection);
    }

    public static List<ResidenceLib> HistoriqueResidences(DbConnection connection, string idPersonne)
    {
        return Data.Db.Query<ResidenceLib>(connection,
            "SELECT * FROM residence_lib WHERE idpersonne = ? ORDER BY datedebut DESC, id DESC", idPersonne);
    }

    public static List<ActePersonneLib> HistoriqueActes(DbConnection connection, string idPersonne)
    {
        return Data.Db.Query<ActePersonneLib>(connection,
            "SELECT * FROM acte_personne_lib WHERE idpersonne = ? ORDER BY dateacte DESC, idacte DESC", idPersonne);
    }

    public static List<ActeLib> HistoriqueDemandes(DbConnection connection, string idPersonne)
    {
        return Data.Db.Query<ActeLib>(connection,
            "SELECT * FROM acte_lib WHERE iddemandeur = ? ORDER BY dateacte DESC, id DESC", idPersonne);
    }

    public static List<FamilleLib> Famille(DbConnection connection, string idPersonne)
    {
        return Data.Db.Query<FamilleLib>(connection,
            "SELECT * FROM famille_lib WHERE idpersonne = ? " +
            "ORDER BY CASE lien WHEN 'CONJOINT' THEN 0 ELSE 1 END, datenaissance, idmembre", idPersonne);
    }

    public static bool AUnMariageOuvert(DbConnection connection, string idPersonne)
    {
        return Count(connection,
            "SELECT COUNT(*) FROM mariage WHERE idactefin IS NULL AND (idconjoint1 = ? OR idconjoint2 = ?)",
            idPersonne, idPersonne) > 0;
    }

    public static bool SontParentEtEnfant(DbConnection connection, string id1, string id2)
    {
        return Count(connection,
            "SELECT COUNT(*) FROM personne WHERE (id = ? AND (idpere = ? OR idmere = ?)) " +
            "OR (id = ? AND (idpere = ? OR idmere = ?))", id1, id2, id2, id2, id1, id1) > 0;
    }

    private void ControlerParents()
    {
        idpere = string.IsNullOrWhiteSpace(idpere) ? null : idpere.Trim();
        idmere = string.IsNullOrWhiteSpace(idmere) ? null : idmere.Trim();
        if (!string.IsNullOrWhiteSpace(id) && (idpere == id || idmere == id))
            throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
        if (!string.IsNullOrEmpty(idpere) && idpere == idmere)
            throw new InvalidOperationException("Le père et la mère doivent être deux personnes distinctes.");
    }

    private void ControlerParents(DbConnection connection)
    {
        ControlerParents();
        if (!string.IsNullOrWhiteSpace(idpere)
            && Convert.ToInt32(Data.Db.Scalar(connection, "SELECT COUNT(*) FROM personne WHERE id = ?", idpere) ?? 0) == 0)
            throw new InvalidOperationException("Le père indiqué est introuvable.");
        if (!string.IsNullOrWhiteSpace(idmere)
            && Convert.ToInt32(Data.Db.Scalar(connection, "SELECT COUNT(*) FROM personne WHERE id = ?", idmere) ?? 0) == 0)
            throw new InvalidOperationException("La mère indiquée est introuvable.");
    }

    private static void Validate(Personne personne)
    {
        if (string.IsNullOrWhiteSpace(personne.nom))
            throw new InvalidOperationException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(personne.idsexe))
            throw new InvalidOperationException("Le sexe est obligatoire.");
        if (!personne.datenaissance.HasValue)
            throw new InvalidOperationException("La date de naissance est obligatoire.");
        if (personne.datedeces.HasValue && personne.datedeces < personne.datenaissance)
            throw new InvalidOperationException("La date de décès ne peut pas précéder la naissance.");
    }

    private static int Count(DbConnection connection, string sql, params object[] args)
    {
        return Convert.ToInt32(Data.Db.Scalar(connection, sql, args) ?? 0);
    }
}
