using ApjCore.Bean;

namespace commune;

public sealed class ActePersonneLib : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idacte { get; set; }
    public string idtypeacte { get; set; }
    public string typeactelib { get; set; }
    public DateTime? dateacte { get; set; }
    public decimal montant { get; set; }
    public int etat { get; set; }
    public string iddemandeur { get; set; }
    public string demandeurlib { get; set; }
    public string communelib { get; set; }
    public string etatlib { get; set; }

    public ActePersonneLib() { setNomTable("acte_personne_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}