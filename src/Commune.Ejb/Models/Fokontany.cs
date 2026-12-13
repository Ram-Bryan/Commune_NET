using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Fokontany : ClassMAPTable
{
    public string id { get; set; }
    public string idcommune { get; set; }
    public string nom { get; set; }

    public Fokontany() { setNomTable("fokontany"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("FOK", "getseq_fokontany");
        id = makePK(connection);
    }

    public override void controlerDelete(DbConnection connection)
    {
        int references = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM logement WHERE idfokontany = ?", id) ?? 0);
        if (references > 0)
            throw new InvalidOperationException("Suppression impossible : le fokontany contient des logements.");
    }

    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;

    public static List<FokontanyLib> Liste(DbConnection connection, string idCommune = null)
    {
        string sql = "SELECT id, idcommune, nom, communelib FROM fokontany_lib";
        object[] parameters = Array.Empty<object>();
        if (!string.IsNullOrWhiteSpace(idCommune))
        {
            sql += " WHERE idcommune = ?";
            parameters = new object[] { idCommune };
        }
        return Data.Db.Query<FokontanyLib>(connection, sql + " ORDER BY communelib, nom", parameters);
    }
}
