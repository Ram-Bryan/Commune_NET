using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ApjCore.Utilitaire;
using commune;
using user;

namespace Commune.War.Pages.Auth;

[AllowAnonymous]
public sealed class LoginModel : PageModel
{
    [BindProperty]
    public string Login { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string Erreur { get; set; }
    public string ReturnUrl { get; set; }

    public void OnGet(string returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrEmpty(Password))
        {
            Erreur = "Identifiant et mot de passe obligatoires.";
            return Page();
        }

        try
        {
            user.UserEJBBean ejb = new();
            ejb.testLogin(Login.Trim(), Password, null, null);
            var utilisateur = ejb.getUser();

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.getTuppleID()),
                new Claim(ClaimTypes.Name, utilisateur.getLoginuser() ?? Login.Trim()),
                new Claim("nomuser", utilisateur.getNomuser() ?? utilisateur.getLoginuser() ?? Login.Trim()),
                new Claim("adruser", utilisateur.getAdruser() ?? string.Empty),
                new Claim("idrole", utilisateur.getIdrole() ?? string.Empty),
                new Claim("rang", utilisateur.getRang().ToString())
            };
            ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/" : returnUrl);
        }
        catch (Exception ex)
        {
            Erreur = ex.Message;
            return Page();
        }
    }
}