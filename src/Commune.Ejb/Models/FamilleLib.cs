using ApjCore.Bean;

namespace commune;

public sealed class FamilleLib : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idmembre { get; set; }
    public string lien { get; set; }
    public string membrelib { get; set; }
    public DateTime? datenaissance { get; set; }
    public DateTime? datedeces { get; set; }
    public string idlogement { get; set; }

    public FamilleLib() { setNomTable("famille_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}