using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>ACTE_PERSONNE : personnes concernées par un acte (ClassFille de ACTE).</summary>
public sealed class ActePersonne : ClassFille
{
    public string id { get; set; }
    public string idacte { get; set; }
    public string idpersonne { get; set; }

    public ActePersonne()
    {
        setNomTable("acte_personne");
        setLiaisonMere("idacte");
        setNomClasseMere(typeof(Acte).FullName);
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override string getNomTableMere() => "acte";

    protected override Type getTypeMere() => typeof(Acte);

    public override void construirePK(DbConnection connection)
    {
        preparePk("APE", "getseq_acte_personne");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdacte() => idacte;
    public void setIdacte(string value) => idacte = value;
    public string getIdpersonne() => idpersonne;
    public void setIdpersonne(string value) => idpersonne = value;
}
