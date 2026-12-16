using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Logement : ClassMAPTable
{
    public string id { get; set; }
    public string idfokontany { get; set; }
    public string nom { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }

    public Logement() { setNomTable("logement"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("LOG", "getseq_logement");
        id = makePK(connection);
    }

    public override void controler(DbConnection connection)
    {
        Valider(connection);
    }

    public override void controlerUpdate(DbConnection connection)
    {
        if (GetBrut(connection, id) == null)
            throw new InvalidOperationException("Logement introuvable.");
        Valider(connection);
    }

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);
        setMode("modif");
        return updateToTableWithHisto(u, c);
    }

    private void Valider(DbConnection connection)
    {
        id = string.IsNullOrWhiteSpace(id) ? null : id.Trim();
        idfokontany = string.IsNullOrWhiteSpace(idfokontany) ? null : idfokontany.Trim();
        nom = string.IsNullOrWhiteSpace(nom) ? null : nom.Trim();
        if (string.IsNullOrWhiteSpace(idfokontany)
            || Convert.ToInt32(Data.Db.Scalar(connection,
                "SELECT COUNT(*) FROM fokontany WHERE id = ?", idfokontany) ?? 0) == 0)
            throw new InvalidOperationException("Le fokontany du logement est obligatoire et doit exister.");
        if (longitude.HasValue && (longitude.Value < -180 || longitude.Value > 180))
            throw new InvalidOperationException("La longitude doit être comprise entre -180 et 180.");
        if (latitude.HasValue && (latitude.Value < -90 || latitude.Value > 90))
            throw new InvalidOperationException("La latitude doit être comprise entre -90 et 90.");
    }

    private static Logement GetBrut(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Logement>(connection,
            "SELECT id, idfokontany, nom, longitude, latitude FROM logement WHERE id = ?", id);
    }

    public override void controlerDelete(DbConnection connection)
    {
        int residences = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM residence WHERE idlogement = ?", id) ?? 0);
        if (residences > 0)
            throw new InvalidOperationException("Suppression impossible : le logement apparaît dans l'historique de résidence.");
        int actes = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM acte WHERE idlogement = ?", id) ?? 0);
        if (actes > 0)
            throw new InvalidOperationException("Suppression impossible : le logement est référencé par un acte.");
    }

    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdfokontany() => idfokontany;
    public void setIdfokontany(string value) => idfokontany = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public double? getLongitude() => longitude;
    public void setLongitude(double? value) => longitude = value;
    public double? getLatitude() => latitude;
    public void setLatitude(double? value) => latitude = value;

    public static List<LogementLib> Liste(DbConnection connection, string idFokontany = null)
    {
        string sql = "SELECT id, idfokontany, nom, longitude, latitude, fokontanylib, idcommune, communelib FROM logement_lib";
        object[] parameters = Array.Empty<object>();
        if (!string.IsNullOrWhiteSpace(idFokontany))
        {
            sql += " WHERE idfokontany = ?";
            parameters = new object[] { idFokontany };
        }
        return Data.Db.Query<LogementLib>(connection, sql + " ORDER BY communelib, fokontanylib, nom", parameters);
    }
}
