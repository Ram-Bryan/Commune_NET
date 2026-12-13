using System.Data.Common;

namespace commune.Services;

/// <summary>Listes de référence et libellés utilisés par les écrans.</summary>
public sealed class ReferenceService
{
    public List<Personne> Personnes(DbConnection connection, string filtre = null)
    {
        string sql = "SELECT p.id, p.nom, p.prenom, p.idsexe, p.datenaissance, p.lieunaissance, p.idpere, p.idmere, p.datedeces FROM personne p";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(filtre))
        {
            sql += " WHERE UPPER(p.nom || ' ' || p.prenom) LIKE UPPER(?)";
            args.Add("%" + filtre.Trim() + "%");
        }
        sql += " ORDER BY p.nom, p.prenom";
        return Data.Db.Query<Personne>(connection, sql, args.ToArray());
    }

    public Personne Personne(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Personne>(connection, "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces FROM personne WHERE id = ?", id);
    }

    public List<Sexe> Sexes(DbConnection connection)
    {
        return Data.Db.Query<Sexe>(connection, "SELECT id, libelle FROM sexe ORDER BY libelle");
    }

    public List<TypeActe> TypesActe(DbConnection connection)
    {
        return Data.Db.Query<TypeActe>(connection, "SELECT id, nom, prix, dureevalabilitemo FROM type_acte ORDER BY nom");
    }

    public TypeActe TypeActe(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection, "SELECT id, nom, prix, dureevalabilitemo FROM type_acte WHERE id = ?", id);
    }

    public List<CommuneLib> Communes(DbConnection connection)
    {
        return Data.Db.Query<CommuneLib>(connection, "SELECT id, nom FROM commune_lib ORDER BY nom");
    }

    public List<FokontanyLib> Fokontanys(DbConnection connection, string idCommune = null)
    {
        string sql = "SELECT id, idcommune, nom, communelib FROM fokontany_lib";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(idCommune))
        {
            sql += " WHERE idcommune = ?";
            args.Add(idCommune);
        }
        sql += " ORDER BY communelib, nom";
        return Data.Db.Query<FokontanyLib>(connection, sql, args.ToArray());
    }

    public List<LogementLib> Logements(DbConnection connection, string idFokontany = null)
    {
        string sql = "SELECT id, idfokontany, nom, longitude, latitude, fokontanylib, idcommune, communelib FROM logement_lib";
        List<object> args = new();
        if (!string.IsNullOrWhiteSpace(idFokontany))
        {
            sql += " WHERE idfokontany = ?";
            args.Add(idFokontany);
        }
        sql += " ORDER BY communelib, fokontanylib, nom";
        return Data.Db.Query<LogementLib>(connection, sql, args.ToArray());
    }
}
