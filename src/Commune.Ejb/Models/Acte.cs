using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>
/// ACTE : une seule table pour les neuf types d'actes. ClassMere dont la fille
/// ACTE_PERSONNE porte les personnes concernées (cf. docs/projet.md §3).
/// </summary>
public sealed class Acte : ClassMere
{
    public string id { get; set; }
    public string idtypeacte { get; set; }
    public string idcommune { get; set; }
    public string iddemandeur { get; set; }
    public DateTime? dateacte { get; set; }
    public DateTime? dateevenement { get; set; }
    public string idlogement { get; set; }
    public decimal montant { get; set; }
    public DateTime? dateexpiration { get; set; }
    public string idacteprecedent { get; set; }
    public string designation { get; set; }
    public int? originalpresente { get; set; }
    public int? copiepresentee { get; set; }
    public int? signatairepresent { get; set; }

    public Acte()
    {
        setNomTable("acte");
        setLiaisonFille("idacte");
        setNomClasseFille(typeof(ActePersonne).FullName);
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override string getNomTableFille() => "acte_personne";

    protected override Type getTypeFille() => typeof(ActePersonne);

    public override void construirePK(DbConnection connection)
    {
        preparePk("ACT", "getseq_acte");
        id = makePK(connection);
    }

    /// <summary>Un acte visé est définitif : l'annulation du visa est interdite (§4).</summary>
    public override void annulerVisa(string u, DbConnection c)
    {
        throw new InvalidOperationException("Un acte visé est définitif : son visa ne peut pas être annulé.");
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdtypeacte() => idtypeacte;
    public void setIdtypeacte(string value) => idtypeacte = value;
    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getIddemandeur() => iddemandeur;
    public void setIddemandeur(string value) => iddemandeur = value;
    public DateTime? getDateacte() => dateacte;
    public void setDateacte(DateTime? value) => dateacte = value;
    public DateTime? getDateevenement() => dateevenement;
    public void setDateevenement(DateTime? value) => dateevenement = value;
    public string getIdlogement() => idlogement;
    public void setIdlogement(string value) => idlogement = value;
    public decimal getMontant() => montant;
    public void setMontant(decimal value) => montant = value;
    public DateTime? getDateexpiration() => dateexpiration;
    public void setDateexpiration(DateTime? value) => dateexpiration = value;
    public string getIdacteprecedent() => idacteprecedent;
    public void setIdacteprecedent(string value) => idacteprecedent = value;
    public string getDesignation() => designation;
    public void setDesignation(string value) => designation = value;
    public int? getOriginalpresente() => originalpresente;
    public void setOriginalpresente(int? value) => originalpresente = value;
    public int? getCopiepresentee() => copiepresentee;
    public void setCopiepresentee(int? value) => copiepresentee = value;
    public int? getSignatairepresent() => signatairepresent;
    public void setSignatairepresent(int? value) => signatairepresent = value;

    /// <summary>Date du fait : DATE_EVENEMENT, à défaut DATE_ACTE (§3).</summary>
    public DateTime DateEvenementEffective => dateevenement ?? dateacte ?? DateTime.Today;
}
