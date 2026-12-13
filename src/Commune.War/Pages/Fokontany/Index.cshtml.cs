using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Fokontany;

public sealed class IndexModel : PageModel
{
    public List<FokontanyRow> Lignes { get; private set; } = new();

    public void OnGet()
    {
        using DbConnection connection = new UtilDB().GetConn();
        Lignes = Db.Query<FokontanyRow>(connection,
            "SELECT f.id, f.nom, c.nom AS communelib, " +
            "(SELECT COUNT(*) FROM logement l WHERE l.idfokontany = f.id) AS nblogements, " +
            "CASE WHEN f.geojson IS NOT NULL THEN 1 ELSE 0 END AS ageo " +
            "FROM fokontany f JOIN commune c ON c.id = f.idcommune ORDER BY c.nom, f.nom");
    }
}

public sealed class FokontanyRow
{
    public string id { get; set; }
    public string nom { get; set; }
    public string communelib { get; set; }
    public int nblogements { get; set; }
    public int ageo { get; set; }
}
