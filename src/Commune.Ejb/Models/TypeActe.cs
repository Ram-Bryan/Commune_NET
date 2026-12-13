using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class TypeActe : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public decimal prix { get; set; }
    public int? dureevalabilitemo { get; set; }

    public TypeActe() { setNomTable("type_acte"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public decimal getPrix() => prix;
    public void setPrix(decimal value) => prix = value;
    public int? getDureevalabilitemo() => dureevalabilitemo;
    public void setDureevalabilitemo(int? value) => dureevalabilitemo = value;

    public static List<TypeActe> Liste(DbConnection connection)
    {
        return Data.Db.Query<TypeActe>(connection,
            "SELECT id, nom, prix, dureevalabilitemo FROM type_acte ORDER BY nom");
    }

    public static TypeActe Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection,
            "SELECT id, nom, prix, dureevalabilitemo FROM type_acte WHERE id = ?", id);
    }
}
