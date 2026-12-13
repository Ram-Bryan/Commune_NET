using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed partial class Personne : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public string prenom { get; set; }
    public string idsexe { get; set; }
    public DateTime? datenaissance { get; set; }
    public string lieunaissance { get; set; }
    public string idpere { get; set; }
    public string idmere { get; set; }
    public DateTime? datedeces { get; set; }

    public Personne() { setNomTable("personne"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("PER", "getseq_personne");
        id = makePK(connection);
    }

    public override string[] getMotCles() => new[] { "nom", "prenom" };
    public override string[] getValMotCles() => new[] { "nom", "prenom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getPrenom() => prenom;
    public void setPrenom(string value) => prenom = value;
    public string getIdsexe() => idsexe;
    public void setIdsexe(string value) => idsexe = value;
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

    public bool EstVivant => !datedeces.HasValue;

    public int AgeAu(DateTime date)
    {
        if (!datenaissance.HasValue) return 0;
        int age = date.Year - datenaissance.Value.Year;
        if (date < datenaissance.Value.AddYears(age)) age--;
        return age;
    }
}
