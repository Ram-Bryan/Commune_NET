using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Actes;

public sealed class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Recherche { get; set; }

    [BindProperty(SupportsGet = true)]
    public string IdType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Etat { get; set; }

    [BindProperty(SupportsGet = true)]
    public string IdCommune { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Du { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Au { get; set; }

    public List<commune.ActeLib> Lignes { get; private set; } = new();
    public List<commune.TypeActe> Types { get; private set; } = new();
    public List<commune.CommuneLib> Communes { get; private set; } = new();

    public void OnGet()
    {
        using DbConnection connection = new UtilDB().GetConn();
        ReferenceService references = new();
        Types = references.TypesActe(connection);
        Communes = references.Communes(connection);
        Lignes = new ActeService().Liste(connection, Recherche, IdType, Etat, IdCommune,
            ParseDate(Du), ParseDate(Au));
    }

    private static DateTime? ParseDate(string valeur)
    {
        return DateTime.TryParse(valeur, out DateTime date) ? date.Date : null;
    }
}
