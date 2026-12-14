using ApjCore.Bean;

namespace commune;

/// <summary>Vue ACTE_LIB : acte + type, commune, demandeur et libellé d'état.</summary>
public sealed class ActeLib : ClassMAPTable
{
    public string id { get; set; }
    public string idtypeacte { get; set; }
    public string idcommune { get; set; }
    public string iddemandeur { get; set; }
    public DateTime? dateacte { get; set; }
    public DateTime? dateevenement { get; set; }
    public string idlogement { get; set; }
    public decimal montant { get; set; }
    public int etat { get; set; }
    public string iduser { get; set; }
    public DateTime? dateexpiration { get; set; }
    public string idacteprecedent { get; set; }
    public string idactecible { get; set; }
    public string designation { get; set; }
    public string typeactelib { get; set; }
    public string communelib { get; set; }
    public string demandeurlib { get; set; }
    public string etatlib { get; set; }

    public ActeLib() { setNomTable("acte_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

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
    public int getEtat() => etat;
    public void setEtat(int value) => etat = value;
    public string getIduser() => iduser;
    public void setIduser(string value) => iduser = value;
    public DateTime? getDateexpiration() => dateexpiration;
    public void setDateexpiration(DateTime? value) => dateexpiration = value;
    public string getIdacteprecedent() => idacteprecedent;
    public void setIdacteprecedent(string value) => idacteprecedent = value;
    public string getIdactecible() => idactecible;
    public void setIdactecible(string value) => idactecible = value;
    public string getDesignation() => designation;
    public void setDesignation(string value) => designation = value;
    /// <summary>Libellé lisible utilisé par l'autocomplétion de l'acte cible.</summary>
    public string getLibelle()
    {
        string type = string.IsNullOrWhiteSpace(typeactelib) ? idtypeacte : typeactelib;
        string date = dateacte.HasValue
            ? " du " + dateacte.Value.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.GetCultureInfo("fr-FR"))
            : string.Empty;
        string etat = string.IsNullOrWhiteSpace(etatlib) ? string.Empty : " (" + etatlib + ")";
        return id + " — " + type + date + etat;
    }

    public string getTypeactelib() => typeactelib;
    public void setTypeactelib(string value) => typeactelib = value;
    public string getCommunelib() => communelib;
    public void setCommunelib(string value) => communelib = value;
    public string getDemandeurlib() => demandeurlib;
    public void setDemandeurlib(string value) => demandeurlib = value;
    public string getEtatlib() => etatlib;
    public void setEtatlib(string value) => etatlib = value;
}
