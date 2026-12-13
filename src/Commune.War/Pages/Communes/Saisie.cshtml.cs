using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CommuneEntity = commune.Commune;

namespace Commune.War.Pages.Communes;

public sealed class SaisieModel : PageModel
{
    [BindProperty]
    public string Id { get; set; }

    [BindProperty]
    public string Nom { get; set; }

    [BindProperty]
    public string GeoJson { get; set; }

    public bool EstModification => !string.IsNullOrWhiteSpace(Id);
    public string Erreur { get; set; }

    public void OnGet(string id = null)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        using DbConnection connection = new UtilDB().GetConn();
        CommuneEntity existante = Db.QueryFirst<CommuneEntity>(connection,
            "SELECT id, nom FROM commune WHERE id = ?", id);
        if (existante == null) return;
        Id = existante.id;
        Nom = existante.nom;
        GeoJson = new GeoService().ReadGeometry(connection, "commune", id);
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Nom))
        {
            Erreur = "Le nom est obligatoire.";
            return Page();
        }

        GeoService geo = new();
        if (!geo.ValidateGeometry(GeoJson, out string normalized, out string error))
        {
            Erreur = error;
            return Page();
        }

        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            CommuneEntity entite;
            if (string.IsNullOrWhiteSpace(Id))
            {
                entite = new CommuneEntity { nom = Nom.Trim() };
                entite.createObject(user, connection);
                Id = entite.id;
            }
            else
            {
                entite = Db.QueryFirst<CommuneEntity>(connection, "SELECT id, nom FROM commune WHERE id = ?", Id)
                    ?? throw new InvalidOperationException("Commune introuvable.");
                entite.nom = Nom.Trim();
                entite.updateObject(user, connection);
            }
            geo.WriteGeometry(connection, "commune", Id, normalized);
            database.valider();
            TempData["Message"] = "Commune enregistrée.";
            return RedirectToPage("Fiche", new { id = Id });
        }
        catch (Exception ex)
        {
            database.annuler();
            Erreur = ex.Message;
            return Page();
        }
    }
}
