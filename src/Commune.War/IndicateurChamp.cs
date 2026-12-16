using System.Net;
using System.Text;
using ApjCore.Affichage;

namespace commune;

/// <summary>Liste déroulante Oui/Non pour un indicateur 0/1 du framework.</summary>
public sealed class IndicateurChamp : Champ
{
    public IndicateurChamp(string nom, string libelle) : base(nom, libelle) { }

    public override string getHtmlInsert()
    {
        string name = WebUtility.HtmlEncode(getNom());
        string valeur = getValeur();
        StringBuilder html = new StringBuilder("<div class='mb-3'><label class='form-label' for='")
            .Append(name).Append("'>").Append(WebUtility.HtmlEncode(getLibelle()))
            .Append("</label><select class='").Append(WebUtility.HtmlEncode(getCss()))
            .Append("' id='").Append(name).Append("' name='").Append(name).Append("'>");
        html.Append("<option value='0'").Append(valeur == "1" ? string.Empty : " selected").Append(">Non</option>");
        html.Append("<option value='1'").Append(valeur == "1" ? " selected" : string.Empty).Append(">Oui</option>");
        return html.Append("</select></div>").ToString();
    }
}
