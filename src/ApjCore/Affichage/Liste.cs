using System;
using System.Data.Common;
using System.Net;
using System.Text;
using ApjCore.Bean;

namespace ApjCore.Affichage
{
    public class Liste : Champ
    {
        private string colAffiche;
        private string colValeur;
        private ClassMAPTable singleton;
        private ClassMAPTable[] baseListe = new ClassMAPTable[0];
        private string apresW = string.Empty;

        public Liste() { }
        public Liste(string nom) : base(nom) { }
        public Liste(string nom, ClassMAPTable source, string colonneAffiche, string colonneValeur)
            : base(nom)
        {
            singleton = source;
            colAffiche = colonneAffiche;
            colValeur = colonneValeur;
        }

        public ClassMAPTable getSingleton() { return singleton; }
        public void setSingleton(ClassMAPTable value) { singleton = value; }
        public ClassMAPTable[] getBase() { return baseListe; }
        public void setBase(ClassMAPTable[] value) { baseListe = value ?? new ClassMAPTable[0]; }
        public string getColAffiche() { return colAffiche; }
        public void setColAffiche(string value) { colAffiche = value; }
        public string getColValeur() { return colValeur; }
        public void setColValeur(string value) { colValeur = value; }
        public string getApresW() { return apresW; }
        public void setApresW(string value) { apresW = value ?? string.Empty; }

        public void findData(DbConnection connection)
        {
            if (singleton == null) return;
            string order = string.IsNullOrEmpty(colAffiche) ? string.Empty : " order by " + colAffiche + " ASC";
            object[] rows = CGenUtil.rechercher(singleton, null, null, connection, apresW + order);
            ClassMAPTable[] typed = (ClassMAPTable[])Array.CreateInstance(singleton.GetType(), rows.Length);
            Array.Copy(rows, typed, rows.Length);
            baseListe = typed;
        }

        public override string getHtmlInsert()
        {
            string name = WebUtility.HtmlEncode(getNom() ?? string.Empty);
            if (!getVisible()) return "<input type='hidden' name='" + name + "' value='" + WebUtility.HtmlEncode(getValeur()) + "' />";
            string required = getObligatoire() ? " required" : string.Empty;
            StringBuilder html = new StringBuilder();
            html.Append("<div class='mb-3'><label class='form-label' for='").Append(name).Append("'>")
                .Append(WebUtility.HtmlEncode(getLibelle() ?? getNom() ?? string.Empty)).Append("</label><select class='")
                .Append(WebUtility.HtmlEncode(getCss() ?? string.Empty)).Append("' id='").Append(name)
                .Append("' name='").Append(name).Append("'").Append(required).Append("><option value=''></option>");
            foreach (ClassMAPTable option in baseListe)
            {
                string text = Convert.ToString(CGenUtil.getValeurFieldByMethod(option, colAffiche)) ?? string.Empty;
                string value = Convert.ToString(CGenUtil.getValeurFieldByMethod(option, colValeur)) ?? string.Empty;
                html.Append("<option value='").Append(WebUtility.HtmlEncode(value)).Append("'");
                if (string.Equals(value, getValeur(), StringComparison.OrdinalIgnoreCase)) html.Append(" selected");
                html.Append('>').Append(WebUtility.HtmlEncode(text)).Append("</option>");
            }
            html.Append("</select></div>");
            return html.ToString();
        }

        // Portage de Liste.makeHtmlTabInsert : dans un tableau multi-lignes (fille),
        // le champ doit rester une liste déroulante et non un simple <input>.
        // Le nom porte déjà le suffixe de ligne (ex. "idfilm_0") : on le réutilise tel quel.
        public override string getHtmlTableauInsert(int ligne)
        {
            string name = WebUtility.HtmlEncode(getNom() ?? string.Empty);
            if (!getVisible()) return "<input type='hidden' name='" + name + "' value='" + WebUtility.HtmlEncode(getValeur()) + "' />";
            StringBuilder html = new StringBuilder();
            html.Append("<select class='")
                .Append(WebUtility.HtmlEncode(getCss() ?? string.Empty)).Append("' id='").Append(name)
                .Append("' name='").Append(name).Append("'><option value=''></option>");
            foreach (ClassMAPTable option in baseListe)
            {
                string text = Convert.ToString(CGenUtil.getValeurFieldByMethod(option, colAffiche)) ?? string.Empty;
                string value = Convert.ToString(CGenUtil.getValeurFieldByMethod(option, colValeur)) ?? string.Empty;
                html.Append("<option value='").Append(WebUtility.HtmlEncode(value)).Append("'");
                if (string.Equals(value, getValeur(), StringComparison.OrdinalIgnoreCase)) html.Append(" selected");
                html.Append('>').Append(WebUtility.HtmlEncode(text)).Append("</option>");
            }
            html.Append("</select>");
            return html.ToString();
        }
    }
}