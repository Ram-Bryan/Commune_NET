using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>MARIAGE : ouvert tant que IDACTEFIN est vide (§3).</summary>
public sealed class Mariage : ClassMAPTable
{
    public string id { get; set; }
    public string idconjoint1 { get; set; }
    public string idconjoint2 { get; set; }
    public DateTime? datedebut { get; set; }
    public string idactedebut { get; set; }
    public string idactefin { get; set; }

    public Mariage() { setNomTable("mariage"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("MAR", "getseq_mariage");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdconjoint1() => idconjoint1;
    public void setIdconjoint1(string value) => idconjoint1 = value;
    public string getIdconjoint2() => idconjoint2;
    public void setIdconjoint2(string value) => idconjoint2 = value;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? value) => datedebut = value;
    public string getIdactedebut() => idactedebut;
    public void setIdactedebut(string value) => idactedebut = value;
    public string getIdactefin() => idactefin;
    public void setIdactefin(string value) => idactefin = value;
}
