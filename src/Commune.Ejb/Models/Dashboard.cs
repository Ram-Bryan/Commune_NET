using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Dashboard : ClassMAPTable
{
    // --- colonnes de DASHBOARD_LIB ---
    public string id { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public string idtypeacte { get; set; }
    public string typelib { get; set; }
    public DateTime? jour { get; set; }
    public int nb { get; set; }
    public decimal montant { get; set; }

    // --- affichage des lignes agrégées (pas une colonne de la vue) ---
    public string libelle { get; set; }

    // --- résultat du chargement ---
    public DateTime Du { get; set; }
    public DateTime Au { get; set; }
    public decimal TotalMontant { get; set; }
    public int TotalActes { get; set; }
    public decimal MontantMoyen { get; set; }
    public List<Dashboard> ParJour { get; set; } = new();
    public List<Dashboard> ParType { get; set; } = new();
    public List<Dashboard> ParCommune { get; set; } = new();

    public Dashboard() { setNomTable("dashboard_lib"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    // getX / setX des colonnes de la vue, dans le style actuel
    public string getId() => id;                     public void setId(string v) => id = v;
    public string getIdcommune() => idcommune;       public void setIdcommune(string v) => idcommune = v;
    public string getCommunelib() => communelib;     public void setCommunelib(string v) => communelib = v;
    public string getIdtypeacte() => idtypeacte;     public void setIdtypeacte(string v) => idtypeacte = v;
    public string getTypelib() => typelib;           public void setTypelib(string v) => typelib = v;
    public DateTime? getJour() => jour;              public void setJour(DateTime? v) => jour = v;
    public int getNb() => nb;                        public void setNb(int v) => nb = v;
    public decimal getMontant() => montant;          public void setMontant(decimal v) => montant = v;

    public Dashboard Charger(DbConnection connection, DateTime du, DateTime au, string ordre = "DESC")
    {
        if (au < du)
            throw new InvalidOperationException("La date de fin doit être postérieure ou égale à la date de début.");

        bool montantCroissant = string.Equals(ordre, "ASC", StringComparison.OrdinalIgnoreCase);
        bool montantDecroissant = string.Equals(ordre, "DESC", StringComparison.OrdinalIgnoreCase);
        if (!montantCroissant && !montantDecroissant)
            ordre = "DESC";

        DateTime debut = du.Date;
        DateTime fin = au.Date.AddDays(1);

        // une seule requête : une ligne par (commune, type d'acte, jour)
        List<Dashboard> lignes = Data.Db.Query<Dashboard>(connection,
            "SELECT id, idcommune, communelib, idtypeacte, typelib, jour, nb, montant " +
            "FROM dashboard_lib WHERE jour >= ? AND jour < ?", debut, fin);

        // Ancienne version LINQ conservée pour pouvoir la réactiver facilement.
        // ParJour = lignes.GroupBy(x => x.jour).OrderBy(g => g.Key)
        //     .Select(g => new Dashboard {
        //         jour = g.Key, libelle = g.Key?.ToString("dd/MM/yyyy"),
        //         nb = g.Sum(x => x.nb), montant = g.Sum(x => x.montant) }).ToList();
        //
        // ParType = lignes.GroupBy(x => x.idtypeacte)
        //     .Select(g => new Dashboard {
        //         idtypeacte = g.Key, libelle = g.First().typelib,
        //         nb = g.Sum(x => x.nb), montant = g.Sum(x => x.montant) })
        //     .OrderByDescending(x => x.montant).ToList();
        //
        // ParCommune = lignes.GroupBy(x => x.idcommune)
        //     .Select(g => new Dashboard {
        //         idcommune = g.Key, libelle = g.First().communelib,
        //         nb = g.Sum(x => x.nb), montant = g.Sum(x => x.montant) })
        //     .OrderByDescending(x => x.montant).ToList();

        // Les sommes passent par l'utilitaire APJ. La requête source reste paramétrée
        // (contrairement à rechercherGroupe, qui construit le filtre en SQL texte).
        ParJour = lignes.GroupBy(x => x.jour).OrderBy(g => g.Key)
            .Select(g => new Dashboard {
                jour = g.Key, libelle = g.Key?.ToString("dd/MM/yyyy"),
                nb = (int)SommeApj(g, nameof(nb)),
                montant = (decimal)SommeApj(g, nameof(montant)) }).ToList();

        ParType = lignes.GroupBy(x => x.idtypeacte)
            .Select(g => new Dashboard {
                idtypeacte = g.Key, libelle = g.First().typelib,
                nb = (int)SommeApj(g, nameof(nb)),
                montant = (decimal)SommeApj(g, nameof(montant)) })
            .OrderByDescending(x => x.montant).ToList();

        // Ancienne version : n'affiche que les communes avec au moins une recette.
        // ParCommune = lignes.GroupBy(x => x.idcommune)
        //     .Select(g => new Dashboard {
        //         idcommune = g.Key, libelle = g.First().communelib,
        //         nb = (int)SommeApj(g, nameof(nb)),
        //         montant = (decimal)SommeApj(g, nameof(montant)) })
        //     .OrderByDescending(x => x.montant).ToList();

        // Nouvelle version : inclut toutes les communes, avec 0 lorsqu'elles
        // n'ont aucune recette sur la période. DESC est le tri par défaut.
        ParCommune = ChargerClassementToutesCommunes(connection, debut, fin, ordre);

        Du = debut;
        Au = au.Date;
        TotalMontant = lignes.Sum(x => x.montant);
        TotalActes = lignes.Sum(x => x.nb);
        MontantMoyen = TotalActes == 0 ? 0 : TotalMontant / TotalActes;
        return this;
    }

    private static double SommeApj(IEnumerable<Dashboard> lignes, string nomColonne)
    {
        ClassMAPTable[] elements = lignes.Cast<ClassMAPTable>().ToArray();
        return AdminGen.calculSommeDouble(elements, nomColonne);
    }

    private static List<Dashboard> ChargerClassementToutesCommunes(
        DbConnection connection, DateTime debut, DateTime fin, string ordre)
    {
        bool montantCroissant = string.Equals(ordre, "ASC", StringComparison.OrdinalIgnoreCase);
        string clauseTri = montantCroissant
            ? "ORDER BY montant ASC, c.nom, c.id"
            : "ORDER BY montant DESC, c.nom, c.id";

        return Data.Db.Query<Dashboard>(connection,
            "SELECT c.id AS idcommune, c.nom AS communelib, " +
            "       NVL(SUM(d.nb), 0) AS nb, NVL(SUM(d.montant), 0) AS montant " +
            "FROM commune c " +
            "LEFT JOIN dashboard_lib d ON d.idcommune = c.id " +
            "    AND d.jour >= ? AND d.jour < ? " +
            "GROUP BY c.id, c.nom " + clauseTri, debut, fin)
            .Select(x =>
            {
                x.libelle = x.communelib;
                return x;
            })
            .ToList();
    }
}