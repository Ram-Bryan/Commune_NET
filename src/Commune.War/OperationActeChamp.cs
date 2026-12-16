using System.Net;
using System.Text;
using ApjCore.Affichage;
using commune;

namespace commune;

public sealed class OperationActeChamp : Champ
{
    public OperationActeChamp() : base("operation", "Opération métier") { }

    public override string getHtmlInsert()
    {
        string name = WebUtility.HtmlEncode(getNom());
        StringBuilder html = new StringBuilder("<div class='mb-3'><label class='form-label' for='")
            .Append(name).Append("'>").Append(WebUtility.HtmlEncode(getLibelle()))
            .Append("</label><select class='").Append(WebUtility.HtmlEncode(getCss()))
            .Append("' id='").Append(name).Append("' name='").Append(name).Append("' required>");
        foreach (OperationActe operation in Enum.GetValues<OperationActe>())
        {
            string code = ConstanteCommune.Operation(operation);
            html.Append("<option value='").Append(WebUtility.HtmlEncode(code)).Append("'");
            if (string.Equals(getValeur(), code, StringComparison.OrdinalIgnoreCase)) html.Append(" selected");
            html.Append('>').Append(WebUtility.HtmlEncode(LibelleOperation(operation))).Append("</option>");
        }
        return html.Append("</select></div>").ToString();
    }

    private static string LibelleOperation(OperationActe operation) => operation switch
    {
        OperationActe.NAISSANCE => "Naissance",
        OperationActe.DECES => "Décès",
        OperationActe.MARIAGE => "Mariage",
        OperationActe.DIVORCE => "Divorce",
        OperationActe.DEMENAGEMENT => "Déménagement",
        OperationActe.RESIDENCE => "Certificat de résidence",
        OperationActe.CERTIFICATION => "Certification",
        OperationActe.LEGALISATION => "Légalisation",
        OperationActe.CIN => "Carte d'identité nationale",
        OperationActe.AUTRE => "Autre (aucun effet générique)",
        _ => ConstanteCommune.Operation(operation)
    };
}
