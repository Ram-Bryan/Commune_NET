using ApjCore.Bean;

namespace commune;

/// <summary>Vue RESIDENCE_ACTUELLE : dernière résidence des personnes vivantes.</summary>
public sealed class ResidenceActuelle : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idlogement { get; set; }
    public DateTime? datedebut { get; set; }
    public string idactedebut { get; set; }

    public ResidenceActuelle() { setNomTable("residence_actuelle"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdpersonne() => idpersonne;
    public void setIdpersonne(string value) => idpersonne = value;
    public string getIdlogement() => idlogement;
    public void setIdlogement(string value) => idlogement = value;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? value) => datedebut = value;
    public string getIdactedebut() => idactedebut;
    public void setIdactedebut(string value) => idactedebut = value;
}
