using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Sexe : ClassMAPTable
{
    public string id { get; set; }
    public string libelle { get; set; }

    public Sexe() { setNomTable("sexe"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getLibelle() => libelle;
    public void setLibelle(string value) => libelle = value;

    public static List<Sexe> Liste(DbConnection connection)
    {
        return Data.Db.Query<Sexe>(connection, "SELECT id, libelle FROM sexe ORDER BY libelle");
    }
}
