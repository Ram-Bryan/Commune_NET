using ApjCore.Bean;

namespace commune;

public sealed class ResidenceLib : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string nom { get; set; }
    public string prenom { get; set; }
    public string personne { get; set; }
    public string idlogement { get; set; }
    public string logementlib { get; set; }
    public string idfokontany { get; set; }
    public string fokontanylib { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public DateTime? datedebut { get; set; }
    public DateTime? datefin { get; set; }
    public string idactedebut { get; set; }
    public string typeactelib { get; set; }

    public ResidenceLib() { setNomTable("residence_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}