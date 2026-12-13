using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Commune : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }

    public Commune() { setNomTable("commune"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("COM", "getseq_commune");
        id = makePK(connection);
    }

    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;

    public static List<CommuneLib> Liste(DbConnection connection)
    {
        return Data.Db.Query<CommuneLib>(connection, "SELECT id, nom FROM commune_lib ORDER BY nom");
    }
}
