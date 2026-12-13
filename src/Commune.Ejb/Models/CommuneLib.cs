using ApjCore.Bean;

namespace commune;

/// <summary>Vue COMMUNE_LIB (sans GEOJSON, cf. §3).</summary>
public sealed class CommuneLib : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }

    public CommuneLib() { setNomTable("commune_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
}
