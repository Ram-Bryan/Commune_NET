using ApjCore.Bean;
using System.Data.Common;

namespace commune;

/// <summary>Vue RESIDENCE_ACTUELLE : dernière résidence des personnes vivantes.</summary>
public sealed class ResidenceActuelle : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idlogement { get; set; }
    public DateTime? datedebut { get; set; }
    public DateTime? datefin { get; set; }
    public string idactedebut { get; set; }
    public string nom { get; set; }
    public string prenom { get; set; }
    public string personne { get; set; }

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
    public DateTime? getDatefin() => datefin;
    public void setDatefin(DateTime? value) => datefin = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getPrenom() => prenom;
    public void setPrenom(string value) => prenom = value;
    public string getPersonne() => personne;
    public void setPersonne(string value) => personne = value;

    public static List<ResidenceActuelle> ListePourLogement(DbConnection connection, string idLogement)
    {
        return Data.Db.Query<ResidenceActuelle>(connection,
            "SELECT id, idpersonne, idlogement, datedebut, datefin, idactedebut, nom, prenom, personne " +
            "FROM residence_actuelle WHERE idlogement = ? ORDER BY personne",
            idLogement);
    }
}
