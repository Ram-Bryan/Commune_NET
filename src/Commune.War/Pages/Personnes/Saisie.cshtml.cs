using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonneEntity = commune.Personne;

namespace Commune.War.Pages.Personnes;

public sealed class SaisieModel : PageModel
{
    [BindProperty]
    public string Id { get; set; }

    [BindProperty]
    public string Nom { get; set; }

    [BindProperty]
    public string Prenom { get; set; }

    [BindProperty]
    public string Idsexe { get; set; }

    [BindProperty]
    public DateTime? Datenaissance { get; set; }

    [BindProperty]
    public string Lieunaissance { get; set; }

    [BindProperty]
    public string Idpere { get; set; }

    [BindProperty]
    public string Idmere { get; set; }

    [BindProperty]
    public string Idlogement { get; set; }

    [BindProperty]
    public DateTime? DateDebut { get; set; }

    public bool EstModification => !string.IsNullOrWhiteSpace(Id);
    public string Erreur { get; set; }
    public DateTime? DateDeces { get; private set; }
    public List<commune.PersonneLib> Personnes { get; private set; } = new();
    public List<commune.Sexe> Sexes { get; private set; } = new();
    public List<commune.LogementLib> Logements { get; private set; } = new();

    public void OnGet(string id = null)
    {
        LoadReferences();
        if (string.IsNullOrWhiteSpace(id)) return;

        using DbConnection connection = new UtilDB().GetConn();
        PersonneEntity existante = new PersonneService().Get(connection, id);
        if (existante == null) return;
        Id = existante.id;
        Nom = existante.nom;
        Prenom = existante.prenom;
        Idsexe = existante.idsexe;
        Datenaissance = existante.datenaissance;
        Lieunaissance = existante.lieunaissance;
        Idpere = existante.idpere;
        Idmere = existante.idmere;
        DateDeces = existante.datedeces;
    }

    public IActionResult OnPost()
    {
        LoadReferences();

        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            PersonneEntity personne = new()
            {
                id = string.IsNullOrWhiteSpace(Id) ? null : Id,
                nom = Nom?.Trim(),
                prenom = Prenom?.Trim(),
                idsexe = Idsexe,
                datenaissance = Datenaissance,
                lieunaissance = Lieunaissance?.Trim(),
                idpere = string.IsNullOrWhiteSpace(Idpere) ? null : Idpere,
                idmere = string.IsNullOrWhiteSpace(Idmere) ? null : Idmere
            };

            PersonneService service = new();
            if (EstModification)
            {
                service.Update(connection, personne, user);
                database.valider();
                TempData["Message"] = "Personne modifiée.";
                return RedirectToPage("Fiche", new { id = personne.id });
            }

            service.Create(connection, personne, user,
                string.IsNullOrWhiteSpace(Idlogement) ? null : Idlogement, DateDebut);
            database.valider();
            TempData["Message"] = "Personne enregistrée.";
            return RedirectToPage("Fiche", new { id = personne.id });
        }
        catch (Exception ex)
        {
            database.annuler();
            Erreur = ex.Message;
            return Page();
        }
    }

    private void LoadReferences()
    {
        using DbConnection connection = new UtilDB().GetConn();
        ReferenceService references = new();
        Personnes = new PersonneService().Liste(connection, null, null, null, null);
        Sexes = references.Sexes(connection);
        Logements = references.Logements(connection);
    }
}
