using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Logements;

public sealed class IndexModel : PageModel
{
    public List<LogementRow> Lignes { get; private set; } = new();

    public void OnGet()
    {
        using DbConnection connection = new UtilDB().GetConn();
        Lignes = Db.Query<LogementRow>(connection,
            "SELECT l.id, l.nom, l.idfokontany, f.nom AS fokontanylib, f.idcommune, c.nom AS communelib, " +
            "l.longitude, l.latitude, " +
            "(SELECT COUNT(*) FROM residence_actuelle r WHERE r.idlogement = l.id) AS nbresidents " +
            "FROM logement l JOIN fokontany f ON f.id = l.idfokontany JOIN commune c ON c.id = f.idcommune " +
            "ORDER BY c.nom, f.nom, l.nom");
    }
}

public sealed class LogementRow
{
    public string id { get; set; }
    public string nom { get; set; }
    public string idfokontany { get; set; }
    public string fokontanylib { get; set; }
    public string idcommune { get; set; }
    public string communelib { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public int nbresidents { get; set; }
}
