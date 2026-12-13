using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class TypeActeNecessaire : ClassMAPTable
{
    public string id { get; set; }
    public string idtypemere { get; set; }
    public string idtyperequis { get; set; }

    public TypeActeNecessaire() { setNomTable("type_acte_necessaire"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("TAN", "getseq_type_acte_necessaire");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdtypemere() => idtypemere;
    public void setIdtypemere(string value) => idtypemere = value;
    public string getIdtyperequis() => idtyperequis;
    public void setIdtyperequis(string value) => idtyperequis = value;
}
