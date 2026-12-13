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

    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
}
