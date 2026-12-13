using System;
using System.Net;
using System.Reflection;
using System.Text;
using ApjCore.Bean;

namespace ApjCore.Affichage
{
    public class TableauRecherche
    {
        private ClassMAPTable[] data = new ClassMAPTable[0];
        private string[][] dataDirecte;
        private string[] entetes = new string[0];
        private string[] libelleAffiche;
        private string[] liens;
        private string[] colonnesLien;
        private string[] attributsLien;
        private string pagination = string.Empty;
        private string html;

        public TableauRecherche() { }

        public TableauRecherche(ClassMAPTable[] donnees, string[] entetes)
        {
            data = donnees ?? new ClassMAPTable[0];
            this.entetes = entetes ?? new string[0];
        }

        public TableauRecherche(ClassMAPTable[] donnees, string[] entetes, string critereLienTab, PropertyInfo[] champs)
            : this(donnees, entetes)
        {
        }

        public TableauRecherche(string[][] donnees, string[] entetes)
        {
            dataDirecte = donnees ?? new string[0][];
            this.entetes = entetes ?? new string[0];
        }

        public ClassMAPTable[] getData() { return data; }
        public void setData(ClassMAPTable[] value) { data = value ?? new ClassMAPTable[0]; html = null; }
        public string[] getLibeEntete() { return entetes; }
        public void setLibeEntete(string[] value) { entetes = value ?? new string[0]; html = null; }
        public string[] getLibelleAffiche() { return libelleAffiche; }
        public void setLibelleAffiche(string[] value) { libelleAffiche = value; html = null; }
        public void setLien(string[] value) { liens = value; html = null; }
        public void setColonneLien(string[] value) { colonnesLien = value; html = null; }
        public void setAttLien(string[] value) { attributsLien = value; html = null; }
        public string getPagination() { return pagination; }
        public void setPagination(string value) { pagination = value ?? string.Empty; html = null; }
        public void setHtml(string value) { html = value; }

        public string getHtml()
        {
            if (html != null) return html;
            StringBuilder output = new StringBuilder("<div class='table-responsive'><table class='table table-striped table-hover'><thead><tr>");
            for (int column = 0; column < entetes.Length; column++)
            {
                string label = libelleAffiche != null && column < libelleAffiche.Length
                    ? WebUtility.HtmlDecode(libelleAffiche[column])
                    : entetes[column];
                output.Append("<th>").Append(WebUtility.HtmlEncode(label ?? string.Empty)).Append("</th>");
            }
            output.Append("</tr></thead><tbody>");

            if (dataDirecte != null)
            {
                foreach (string[] row in dataDirecte)
                {
                    output.Append("<tr>");
                    for (int column = 0; column < entetes.Length; column++)
                    {
                        string value = row != null && column < row.Length ? row[column] : string.Empty;
                        output.Append("<td>").Append(WebUtility.HtmlEncode(value ?? string.Empty)).Append("</td>");
                    }
                    output.Append("</tr>");
                }
            }
            else
            {
                foreach (ClassMAPTable row in data)
                {
                    output.Append("<tr>");
                    for (int column = 0; column < entetes.Length; column++)
                    {
                        object raw = CGenUtil.getValeurFieldByMethod(row, entetes[column]);
                        string value = Convert.ToString(raw, System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty;
                        output.Append("<td>");
                        if (HasLink(column))
                        {
                            string id = GetLinkValue(row, column);
                            int linkIndex = GetLinkIndex(column);
                            string attribute = attributsLien != null && attributsLien.Length > linkIndex ? attributsLien[linkIndex] : row.getAttributIDName();
                            string target = liens[linkIndex] ?? string.Empty;
                            string separator = target.Contains('?') ? "&" : "?";
                            output.Append("<a href='").Append(WebUtility.HtmlEncode(target)).Append(separator)
                                .Append(WebUtility.UrlEncode(attribute)).Append("=").Append(WebUtility.UrlEncode(id)).Append("'>")
                                .Append(WebUtility.HtmlEncode(value)).Append("</a>");
                        }
                        else
                        {
                            output.Append(WebUtility.HtmlEncode(value));
                        }
                        output.Append("</td>");
                    }
                    output.Append("</tr>");
                }
            }

            output.Append("</tbody></table></div>").Append(pagination);
            html = output.ToString();
            return html;
        }

        private bool HasLink(int column)
        {
            return GetLinkIndex(column) >= 0;
        }

        private int GetLinkIndex(int column)
        {
            if (liens == null || colonnesLien == null || column >= entetes.Length) return -1;
            for (int i = 0; i < colonnesLien.Length && i < liens.Length; i++)
                if (string.Equals(colonnesLien[i], entetes[column], StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        private string GetLinkValue(ClassMAPTable row, int column)
        {
            int linkIndex = GetLinkIndex(column);
            string attribute = attributsLien != null && attributsLien.Length > linkIndex && linkIndex >= 0
                ? attributsLien[linkIndex] : row.getAttributIDName();
            object value = CGenUtil.getValeurFieldByMethod(row, attribute);
            return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }
}