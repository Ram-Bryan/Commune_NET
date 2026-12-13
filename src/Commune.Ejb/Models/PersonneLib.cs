using ApjCore.Bean;

namespace commune;

/// <summary>Vue PERSONNE_LIB : personne + sexe + résidence actuelle + géographie.</summary>
public sealed class PersonneLib : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public string prenom { get; set; }
    public string nomcomplet { get; set; }
    public string idsexe { get; set; }
    public string sexelib { get; set; }
    public DateTime? datenaissance { get; set; }
    public string lieunaissance { get; set; }
    public string idpere { get; set; }
    public string idmere { get; set; }
    public DateTime? datedeces { get; set; }
    public string statutlib { get; set; }
    public string idlogement { get; set; }
    public string logementlib { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public string idfokontany { get; set; }
    public string fokontanylib { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }

    public PersonneLib() { setNomTable("personne_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getPrenom() => prenom;
    public void setPrenom(string value) => prenom = value;
    public string getNomcomplet() => nomcomplet;
    public void setNomcomplet(string value) => nomcomplet = value;
    public string getIdsexe() => idsexe;
    public void setIdsexe(string value) => idsexe = value;
    public string getSexelib() => sexelib;
    public void setSexelib(string value) => sexelib = value;
    public DateTime? getDatenaissance() => datenaissance;
    public void setDatenaissance(DateTime? value) => datenaissance = value;
    public string getLieunaissance() => lieunaissance;
    public void setLieunaissance(string value) => lieunaissance = value;
    public string getIdpere() => idpere;
    public void setIdpere(string value) => idpere = value;
    public string getIdmere() => idmere;
    public void setIdmere(string value) => idmere = value;
    public DateTime? getDatedeces() => datedeces;
    public void setDatedeces(DateTime? value) => datedeces = value;
    public string getStatutlib() => statutlib;
    public void setStatutlib(string value) => statutlib = value;
    public string getIdlogement() => idlogement;
    public void setIdlogement(string value) => idlogement = value;
    public string getLogementlib() => logementlib;
    public void setLogementlib(string value) => logementlib = value;
    public string getIdfokontany() => idfokontany;
    public void setIdfokontany(string value) => idfokontany = value;
    public string getFokontanylib() => fokontanylib;
    public void setFokontanylib(string value) => fokontanylib = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getCommunelib() => communelib;
    public void setCommunelib(string value) => communelib = value;
}
