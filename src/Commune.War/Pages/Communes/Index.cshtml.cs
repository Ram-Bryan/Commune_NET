using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Communes;

public sealed class IndexModel : PageModel
{
    public List<CommuneRow> Lignes { get; private set; } = new();

    public void OnGet()
    {
        using DbConnection connection = new UtilDB().GetConn();
        Lignes = Db.Query<CommuneRow>(connection,
            "SELECT c.id, c.nom, " +
            "(SELECT COUNT(*) FROM fokontany f WHERE f.idcommune = c.id) AS nbfokontany, " +
            "CASE WHEN c.geojson IS NOT NULL THEN 1 ELSE 0 END AS ageo " +
            "FROM commune c ORDER BY c.nom");
    }
}

public sealed class CommuneRow
{
    public string id { get; set; }
    public string nom { get; set; }
    public int nbfokontany { get; set; }
    public int ageo { get; set; }
}
