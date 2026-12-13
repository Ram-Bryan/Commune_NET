using ApjCore.Bean;

namespace commune;

/// <summary>Vue FOKONTANY_LIB (sans GEOJSON, cf. §3).</summary>
public sealed class FokontanyLib : ClassMAPTable
{
    public string id { get; set; }
    public string idcommune { get; set; }
    public string nom { get; set; }
    public string communelib { get; set; }
    public int nombrelogements { get; set; }

    public FokontanyLib() { setNomTable("fokontany_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getCommunelib() => communelib;
    public void setCommunelib(string value) => communelib = value;
    public int getNombrelogements() => nombrelogements;
    public void setNombrelogements(int value) => nombrelogements = value;
}
