using System.Data.Common;
using ApjCore.Utilitaire;

namespace commune;

public sealed partial class Personne
{
    public override void controler(DbConnection connection)
    {
        Validate(this);
        ControlerParents();
    }

    public override void controlerUpdate(DbConnection connection)
    {
        Personne existing = Get(connection, id) ?? throw new InvalidOperationException("Personne introuvable.");
        datedeces = existing.datedeces;
        Validate(this);
        ControlerParents();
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
        if (!string.IsNullOrWhiteSpace(idLogement))
        {
            Residence residence = new()
            {
                idpersonne = personne.id,
                idlogement = idLogement,
                datedebut = dateDebut ?? DateTime.Today,
                idactedebut = null
            };
            residence.createObject(user, connection);
        }
        return personne;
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

    public static PersonneFiche Fiche(DbConnection connection, string id)
    {
        PersonneLib personne = GetLib(connection, id);
        if (personne == null) return null;
        PersonneFiche fiche = new() { Personne = personne };
        fiche.Residences = Data.Db.Query<ResidenceView>(connection,
            "SELECT r.id, r.idpersonne, r.idlogement, r.datedebut, r.idactedebut, l.nom AS logementlib, " +
            "l.idfokontany, f.nom AS fokontanylib, f.idcommune, c.nom AS communelib, l.longitude, l.latitude " +
            "FROM residence r JOIN logement l ON l.id = r.idlogement " +
            "JOIN fokontany f ON f.id = l.idfokontany JOIN commune c ON c.id = f.idcommune " +
            "WHERE r.idpersonne = ? ORDER BY r.datedebut DESC, r.id DESC", id);
        fiche.ResidenceActuelle = fiche.Residences.FirstOrDefault();
        fiche.Actes = Data.Db.Query<ActeLib>(connection,
            "SELECT a.* FROM acte_lib a JOIN acte_personne ap ON ap.idacte = a.id " +
            "WHERE ap.idpersonne = ? ORDER BY a.dateacte DESC, a.id DESC", id);
        fiche.Demandes = Data.Db.Query<ActeLib>(connection,
            "SELECT * FROM acte_lib WHERE iddemandeur = ? ORDER BY dateacte DESC, id DESC", id);
        fiche.Mariage = Data.Db.QueryFirst<MariageView>(connection,
            "SELECT m.id, m.idconjoint1, m.idconjoint2, m.datedebut, m.idactedebut, m.idactefin, " +
            "CASE WHEN m.idconjoint1 = ? THEN m.idconjoint2 ELSE m.idconjoint1 END AS idconjoint, " +
            "p.nom || ' ' || p.prenom AS conjointlib, p.datenaissance AS conjointnaissance " +
            "FROM mariage m JOIN personne p ON p.id = CASE WHEN m.idconjoint1 = ? THEN m.idconjoint2 ELSE m.idconjoint1 END " +
            "WHERE m.idactefin IS NULL AND (m.idconjoint1 = ? OR m.idconjoint2 = ?)", id, id, id, id);
        fiche.Enfants = Data.Db.Query<PersonneLib>(connection,
            "SELECT * FROM personne_lib WHERE idpere = ? OR idmere = ? ORDER BY datenaissance", id, id);
        fiche.Parents = Data.Db.Query<Personne>(connection,
            "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces FROM personne " +
            "WHERE id IN (?, ?)", personne.idpere, personne.idmere);
        return fiche;
    }

    private void ControlerParents()
    {
        if (!string.IsNullOrWhiteSpace(id) && (idpere == id || idmere == id))
            throw new InvalidOperationException("Une personne ne peut pas être son propre parent.");
        if (!string.IsNullOrEmpty(idpere) && idpere == idmere)
            throw new InvalidOperationException("Le père et la mère doivent être deux personnes distinctes.");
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
