using ApjCore.Bean;

namespace commune;

/// <summary>Vue LOGEMENT_LIB (avec fokontany et commune, sans GEOJSON).</summary>
public sealed class LogementLib : ClassMAPTable
{
    public string id { get; set; }
    public string idfokontany { get; set; }
    public string nom { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public string fokontanylib { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public int nombrepersonnes { get; set; }

    public LogementLib() { setNomTable("logement_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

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
    public string getFokontanylib() => fokontanylib;
    public void setFokontanylib(string value) => fokontanylib = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getCommunelib() => communelib;
    public void setCommunelib(string value) => communelib = value;
    public int getNombrepersonnes() => nombrepersonnes;
    public void setNombrepersonnes(int value) => nombrepersonnes = value;
}
