using ApjCore.Bean;

namespace commune;

/// <summary>Vue RECETTE_ACTE : agrégat des actes visés (tableau de bord).</summary>
public sealed class RecetteActe : ClassMAPTable
{
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public string idtypeacte { get; set; }
    public string typelib { get; set; }
    public DateTime? jour { get; set; }
    public int nb { get; set; }
    public decimal montant { get; set; }

    public RecetteActe() { setNomTable("recette_acte"); }

    public override string getTuppleID() => idcommune + "|" + idtypeacte + "|" + (jour?.ToString("yyyyMMdd") ?? "");
    public override string getAttributIDName() => "idcommune";

    public string getIdcommune() => idcommune;
    public void setIdcommune(string value) => idcommune = value;
    public string getCommunelib() => communelib;
    public void setCommunelib(string value) => communelib = value;
    public string getIdtypeacte() => idtypeacte;
    public void setIdtypeacte(string value) => idtypeacte = value;
    public string getTypelib() => typelib;
    public void setTypelib(string value) => typelib = value;
    public DateTime? getJour() => jour;
    public void setJour(DateTime? value) => jour = value;
    public int getNb() => nb;
    public void setNb(int value) => nb = value;
    public decimal getMontant() => montant;
    public void setMontant(decimal value) => montant = value;

}
