using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>Vue RECETTE_ACTE : agrégat des actes visés (tableau de bord).</summary>
public sealed class RecetteActe : ClassMAPTable
{
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public string idtypeacte { get; set; }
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
    public DateTime? getJour() => jour;
    public void setJour(DateTime? value) => jour = value;
    public int getNb() => nb;
    public void setNb(int value) => nb = value;
    public decimal getMontant() => montant;
    public void setMontant(decimal value) => montant = value;

    public static DashboardData Charger(DbConnection connection, DateTime du, DateTime au)
    {
        if (au < du)
            throw new InvalidOperationException("La date de fin doit être postérieure ou égale à la date de début.");

        DateTime debut = du.Date;
        DateTime fin = au.Date.AddDays(1);
        DashboardData data = new() { Du = debut, Au = au.Date };
        data.TotalMontant = Convert.ToDecimal(Data.Db.Scalar(connection,
            "SELECT NVL(SUM(montant),0) FROM recette_acte WHERE jour >= ? AND jour < ?", debut, fin) ?? 0);
        data.TotalActes = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT NVL(SUM(nb),0) FROM recette_acte WHERE jour >= ? AND jour < ?", debut, fin) ?? 0);
        data.ParType = Data.Db.Query<RecetteLigne>(connection,
            "SELECT r.idtypeacte, t.nom AS libelle, SUM(r.nb) AS nb, SUM(r.montant) AS montant " +
            "FROM recette_acte r JOIN type_acte t ON t.id = r.idtypeacte " +
            "WHERE r.jour >= ? AND r.jour < ? GROUP BY r.idtypeacte, t.nom ORDER BY montant DESC", debut, fin);
        data.ParJour = Data.Db.Query<RecetteLigne>(connection,
            "SELECT jour AS jour, SUM(nb) AS nb, SUM(montant) AS montant FROM recette_acte " +
            "WHERE jour >= ? AND jour < ? GROUP BY jour ORDER BY jour", debut, fin);
        data.ParCommune = Data.Db.Query<RecetteLigne>(connection,
            "SELECT idcommune, communelib AS libelle, SUM(nb) AS nb, SUM(montant) AS montant FROM recette_acte " +
            "WHERE jour >= ? AND jour < ? GROUP BY idcommune, communelib ORDER BY montant DESC", debut, fin);
        return data;
    }
}

public sealed class DashboardData
{
    public DateTime Du { get; set; }
    public DateTime Au { get; set; }
    public decimal TotalMontant { get; set; }
    public int TotalActes { get; set; }
    public List<RecetteLigne> ParType { get; set; } = new();
    public List<RecetteLigne> ParJour { get; set; } = new();
    public List<RecetteLigne> ParCommune { get; set; } = new();
}

public sealed class RecetteLigne
{
    public string idcommune { get; set; }
    public string idtypeacte { get; set; }
    public string libelle { get; set; }
    public DateTime? jour { get; set; }
    public int nb { get; set; }
    public decimal montant { get; set; }
}
