using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Personnes;

public sealed class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Recherche { get; set; }

    [BindProperty(SupportsGet = true)]
    public string IdCommune { get; set; }

    [BindProperty(SupportsGet = true)]
    public string IdFokontany { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Statut { get; set; }

    public List<commune.PersonneLib> Lignes { get; private set; } = new();
    public List<commune.CommuneLib> Communes { get; private set; } = new();
    public List<commune.FokontanyLib> Fokontanys { get; private set; } = new();

    public void OnGet()
    {
        using DbConnection connection = new UtilDB().GetConn();
        ReferenceService references = new();
        Communes = references.Communes(connection);
        Fokontanys = references.Fokontanys(connection);
        Lignes = new PersonneService().Liste(connection, Recherche, IdCommune, IdFokontany, Statut);
    }
}
