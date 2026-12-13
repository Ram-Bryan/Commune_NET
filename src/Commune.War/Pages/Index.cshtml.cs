using System.Data.Common;
using ApjCore.Utilitaire;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages;

public sealed class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Du { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Au { get; set; }

    public DashboardData Data { get; private set; }
    public string Erreur { get; private set; }

    public void OnGet()
    {
        DateTime aujourdHui = DateTime.Today;
        DateTime debutDefaut = new(aujourdHui.Year, aujourdHui.Month, 1);
        DateTime dateDu = ParseDate(Du, debutDefaut);
        DateTime dateAu = ParseDate(Au, aujourdHui);
        if (dateAu < dateDu)
        {
            Erreur = "La date de fin doit être postérieure ou égale à la date de début.";
            dateAu = dateDu;
        }
        Du = dateDu.ToString("yyyy-MM-dd");
        Au = dateAu.ToString("yyyy-MM-dd");

        using DbConnection connection = new UtilDB().GetConn();
        Data = new DashboardService().Charger(connection, dateDu, dateAu);
    }

    private static DateTime ParseDate(string valeur, DateTime defaut)
    {
        return DateTime.TryParse(valeur, out DateTime date) ? date.Date : defaut.Date;
    }
}
