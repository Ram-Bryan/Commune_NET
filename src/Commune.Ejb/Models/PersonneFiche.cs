namespace commune;

/// <summary>DTO de la fiche personne (résidence, actes, demandes, famille).</summary>
public sealed class PersonneFiche
{
    public PersonneLib Personne { get; set; }
    public List<ResidenceView> Residences { get; set; } = new();
    public ResidenceView ResidenceActuelle { get; set; }
    public List<ActeLib> Actes { get; set; } = new();
    public List<ActeLib> Demandes { get; set; } = new();
    public MariageView Mariage { get; set; }
    public List<PersonneLib> Enfants { get; set; } = new();
    public List<Personne> Parents { get; set; } = new();
}

/// <summary>Résidence enrichie du logement, du fokontany et de la commune.</summary>
public sealed class ResidenceView
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idlogement { get; set; }
    public DateTime? datedebut { get; set; }
    public string idactedebut { get; set; }
    public string logementlib { get; set; }
    public string idfokontany { get; set; }
    public string fokontanylib { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
}

/// <summary>Mariage ouvert avec le conjoint et sa date de naissance.</summary>
public sealed class MariageView
{
    public string id { get; set; }
    public string idconjoint1 { get; set; }
    public string idconjoint2 { get; set; }
    public DateTime? datedebut { get; set; }
    public string idactedebut { get; set; }
    public string idactefin { get; set; }
    public string idconjoint { get; set; }
    public string conjointlib { get; set; }
    public DateTime? conjointnaissance { get; set; }
}
