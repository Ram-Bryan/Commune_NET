using System;
using System.Globalization;
using System.Net;
using System.Text;

namespace ApjCore.Affichage
{
    public class Champ
    {
        private string nom;
        private string libelle;
        private string valeur;
        private string defaut;
        private string type = "text";
        private string css = "form-control";
        private string autre = string.Empty;
        private string acClasseMapping;
        private string acValeur;
        private string acNomTable;
        private string acAWhere;
        private string champRetour;
        private string champRetourMapping;
        private bool visible = true;
        private bool obligatoire;

        public Champ() { }
        public Champ(string nom) { this.nom = nom; libelle = nom; }
        public Champ(string nom, string libelle) { this.nom = nom; this.libelle = libelle; }

        public string getNom() { return nom; }
        public void setNom(string value) { nom = value; }
        public string getLibelle() { return libelle; }
        public void setLibelle(string value) { libelle = value; }
        public string getValeur()
        {
            if (string.IsNullOrEmpty(valeur) || string.Equals(valeur, "null", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(defaut) || string.Equals(defaut, "null", StringComparison.OrdinalIgnoreCase))
                {
                    return string.Empty;
                }
                return defaut;
            }
            return valeur;
        }
        public void setValeur(string value) { valeur = value; }
        public string getDefaut() { return defaut; }
        public void setDefaut(string value) { defaut = value; }
        public string getType() { return type; }
        public void setType(string value) { type = string.IsNullOrEmpty(value) ? "text" : value; }
        public string getCss() { return css; }
        public void setCss(string value) { css = value; }
        public string getAutre() { return autre; }
        public void setAutre(string value) { autre = value ?? string.Empty; }
        public void setPageAppelComplete(string classeMapping, string valeur, string nomTable)
        {
            acClasseMapping = classeMapping;
            acValeur = valeur;
            acNomTable = nomTable;
        }
        public void setPageAppelComplete(string classeMapping, string valeur, string nomTable, string champRetour, string champRetourMapping)
        {
            setPageAppelComplete(classeMapping, valeur, nomTable);
            this.champRetour = champRetour;
            this.champRetourMapping = champRetourMapping;
        }
        public void setPageAppelCompleteAWhere(string classeMapping, string valeur, string nomTable, string champRetour, string champRetourMapping, string aWhere)
        {
            setPageAppelComplete(classeMapping, valeur, nomTable, champRetour, champRetourMapping);
            acAWhere = aWhere;
        }
        public bool getVisible() { return visible; }
        public void setVisible(bool value) { visible = value; }
        public static void setVisible(Champ[] fields, bool value)
        {
            if (fields == null) return;
            foreach (Champ field in fields)
                if (field != null) field.setVisible(value);
        }
        public bool getObligatoire() { return obligatoire; }
        public void setObligatoire(bool value) { obligatoire = value; }

        public virtual void makeHtml() { }

        public virtual string getHtmlInsert()
        {
            string rawValue = getValeur();
            string name = WebUtility.HtmlEncode(nom ?? string.Empty);
            if (!visible)
                return "<input type='hidden' name='" + name + "' value='" + WebUtility.HtmlEncode(rawValue) + "' />";

            string inputType = type;
            if (inputType != "date" && inputType != "number" && inputType != "email" && inputType != "password" && inputType != "hidden")
                inputType = "text";
            string value = WebUtility.HtmlEncode(FormatValueForInputType(rawValue, inputType));
            string required = obligatoire ? " required" : string.Empty;

            if (string.IsNullOrEmpty(acClasseMapping))
            {
                return "<div class='mb-3'><label class='form-label' for='" + name + "'>"
                    + WebUtility.HtmlEncode(libelle ?? nom ?? string.Empty) + "</label><input class='"
                    + WebUtility.HtmlEncode(css ?? string.Empty) + "' id='" + name + "' name='" + name
                    + "' type='" + inputType + "' value='" + value + "'" + required + " " + autre + " /></div>";
            }

            StringBuilder html = new StringBuilder();
            html.Append("<div class='mb-3'><label class='form-label' for='").Append(name).Append("libelle'>")
                .Append(WebUtility.HtmlEncode(libelle ?? nom ?? string.Empty)).Append("</label>");
            html.Append("<div class='d-flex input-with-addons' style='display:inline-flex; align-items:baseline;'>");
            html.Append("<input data-type='String' name='").Append(name).Append("libelle' type='text' class='")
                .Append(WebUtility.HtmlEncode(css ?? string.Empty)).Append("' id='").Append(name)
                .Append("libelle' value='").Append(value).Append("' autocomplete='off'")
                .Append(" data-ac-classe='").Append(WebUtility.HtmlEncode(acClasseMapping ?? string.Empty))
                .Append("' data-ac-valeur='").Append(WebUtility.HtmlEncode(acValeur ?? string.Empty))
                .Append("' data-ac-table='").Append(WebUtility.HtmlEncode(acNomTable ?? string.Empty))
                .Append("' data-ac-where='").Append(WebUtility.HtmlEncode(acAWhere ?? string.Empty))
                .Append("' data-champ-retour='").Append(WebUtility.HtmlEncode(champRetour ?? string.Empty))
                .Append("' data-champ-retour-mapping='").Append(WebUtility.HtmlEncode(champRetourMapping ?? string.Empty))
                .Append("' data-ac-hidden='").Append(name).Append("'")
                .Append(required).Append(" ").Append(autre).Append(" />");
            html.Append("<input data-type='String' type='hidden' name='").Append(name)
                .Append("' id='").Append(name).Append("' value='").Append(value).Append("' />");
            html.Append("<button type='button' class='btn btn-secondary btn-small' id='").Append(name)
                .Append("searchBtn'><i class=\"material-symbols-rounded\">search</i></button>");
            html.Append("</div></div>");
            return html.ToString();
        }

        public virtual string getHtmlTableauInsert(int ligne)
        {
            string rawValue = getValeur();
            string name = WebUtility.HtmlEncode(nom ?? string.Empty);
            if (!visible) return "<input type='hidden' name='" + name + "' value='" + WebUtility.HtmlEncode(rawValue) + "' />";
            string inputType = type == "number" || type == "date" ? type : "text";
            string value = WebUtility.HtmlEncode(FormatValueForInputType(rawValue, inputType));
            return "<input class='" + WebUtility.HtmlEncode(css ?? string.Empty) + "' name='" + name
                + "' type='" + inputType + "' value='" + value + "' " + autre + " />";
        }

        // Un <input type="date"> n'accepte que le format ISO yyyy-MM-dd. Les valeurs
        // et défauts du framework sont en dd/MM/yyyy (ex. Utilitaire.dateDuJour()) :
        // sans conversion le navigateur vide le champ et la date est soumise à null.
        private static string FormatValueForInputType(string value, string inputType)
        {
            if (!string.Equals(inputType, "date", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(value))
                return value;
            if (DateTime.TryParseExact(value.Trim(),
                    new[] { "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss" },
                    CultureInfo.GetCultureInfo("fr-FR"), DateTimeStyles.None, out DateTime parsed))
                return parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return value;
        }
    }
}