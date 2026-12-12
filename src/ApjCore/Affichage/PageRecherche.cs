using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Net;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Affichage
{
    public class PageRecherche : Page
    {
        private ClassMAPTable critere;
        private ClassMAPTable[] liste = new ClassMAPTable[0];
        private string[] colonnesIntervalle = new string[0];
        private string[] entetes = new string[0];
        private int nombreParPage = 25;
        private int numPage = 1;
        private int totalRows;
        private TableauRecherche tableau;
        private TableauRecherche tableauRecap;
        private string[] libelleAffiche;
        private string aWhere = string.Empty;

        public PageRecherche() { }

        public PageRecherche(ClassMAPTable objet, IDictionary<string, string> request, string[] criteres,
            string[] intervalles, int nbRange, string[] entetes, int nbAff)
            : base(objet, request)
        {
            critere = (ClassMAPTable)Activator.CreateInstance(objet.GetType());
            critere.setNomTable(objet.getNomTable());
            critere.setNomTableSelect(objet.getNomTableSelect());
            colonnesIntervalle = intervalles ?? new string[0];
            this.entetes = entetes ?? new string[0];
            string page = getParamSansNull("numPag");
            if (!string.IsNullOrEmpty(page) && int.TryParse(page, out int parsedPage)) numPage = Math.Max(1, parsedPage);
            string npp = getParamSansNull("npp");
            if (!string.IsNullOrEmpty(npp) && int.TryParse(npp, out int parsedNpp) && parsedNpp > 0) nombreParPage = parsedNpp;

            List<Champ> fields = new List<Champ>();
            if (criteres != null)
            {
                foreach (string name in criteres)
                {
                    Champ field = PageInsert.CreateChamp(name, FindProperty(critere, name)?.PropertyType ?? typeof(string));
                    field.setValeur(getParamSansNull(name));
                    fields.Add(field);
                }
            }
            foreach (string name in colonnesIntervalle)
            {
                foreach (string suffix in new[] { "1", "2" })
                {
                    Champ field = new Champ(name + suffix, name + (suffix == "1" ? " min" : " max"));
                    field.setType("date");
                    field.setValeur(getParamSansNull(name + suffix));
                    fields.Add(field);
                }
            }
            formu = new Formulaire();
            formu.setListeChamp(fields.ToArray());
            formu.setObjet(objet);
        }

        public ClassMAPTable[] getListe() { return liste; }
        public void setListe(ClassMAPTable[] value) { liste = value ?? new ClassMAPTable[0]; }
        public TableauRecherche getTableau() { return tableau; }
        public void setTableau(TableauRecherche value) { tableau = value; }
        public TableauRecherche getTableauRecap() { return tableauRecap; }
        public ClassMAPTable getCritere() { return critere; }
        public int getNumPage() { return numPage; }
        public int getNombrePage() { return Math.Max(1, (int)Math.Ceiling((double)totalRows / nombreParPage)); }
        public void setLibelleAffiche(string[] value) { libelleAffiche = value; if (tableau != null) tableau.setLibelleAffiche(value); }
        public string getAWhere() { return aWhere; }
        public void setAWhere(string value) { aWhere = value ?? string.Empty; }

        public void creerObjetPage(string[] libEntete)
        {
            creerObjetPage(libEntete, null);
        }

        public void creerObjetPage(string[] libEntete, string[] colSomme)
        {
            entetes = libEntete ?? new string[0];
            // Comme PageRecherche.makeCritere() en Java : seuls les champs du
            // formulaire de recherche alimentent le critère. Il ne faut PAS
            // recopier tous les paramètres de la requête sur l'objet critère :
            // un "id" de fiche (ex. fiche programme) écraserait sinon la colonne
            // "id" du critère et filtrerait à tort les lignes filles.
            foreach (Champ champ in formu.getListeChamp())
            {
                if (champ == null || string.IsNullOrEmpty(champ.getNom())) continue;
                PropertyInfo property = FindProperty(critere, champ.getNom());
                if (property == null || !property.CanWrite) continue;
                string valeur = getParamSansNull(champ.getNom());
                if (valeur == null) continue;
                CGenUtil.setValChamp(critere, property, ConvertValue(valeur, property.PropertyType));
            }

            List<string> values = new List<string>();
            foreach (string column in colonnesIntervalle)
            {
                values.Add(getParamSansNull(column + "1"));
                values.Add(getParamSansNull(column + "2"));
            }

            ResultatEtSomme result;
            using (DbConnection connection = new UtilDB().GetConn())
            {
                formu.getAllData(connection);
                result = CGenUtil.rechercherPage(critere, colonnesIntervalle, values.ToArray(), numPage,
                    aWhere, colSomme, connection, nombreParPage);
            }
            object[] rows = result == null ? new object[0] : result.getResultat() ?? new object[0];
            liste = new ClassMAPTable[rows.Length];
            for (int i = 0; i < rows.Length; i++) liste[i] = (ClassMAPTable)rows[i];
            double[] sums = result == null ? null : result.getSommeEtNombre();
            totalRows = sums != null && sums.Length > 0 ? Convert.ToInt32(sums[sums.Length - 1]) : rows.Length;

            tableau = new TableauRecherche(liste, entetes);
            if (libelleAffiche != null) tableau.setLibelleAffiche(libelleAffiche);
            tableauRecap = new TableauRecherche(new[] { new[] { "Résultats", totalRows.ToString() } }, new[] { "", "" });
            tableau.setPagination(getBasPage());
        }

        public string getBasPage()
        {
            StringBuilder html = new StringBuilder("<nav><ul class='pagination'>");
            html.Append("<li class='page-item'><span class='page-link'>Page ").Append(numPage).Append(" / ").Append(getNombrePage()).Append("</span></li>");
            if (numPage > 1) html.Append(PaginationLink(numPage - 1, "Précédent"));
            if (numPage < getNombrePage()) html.Append(PaginationLink(numPage + 1, "Suivant"));
            html.Append("</ul></nav>");
            return html.ToString();
        }

        private string PaginationLink(int page, string label)
        {
            StringBuilder href = new StringBuilder((getLien() ?? string.Empty) + "?but=" + (getApres() ?? string.Empty)
                + "&numPag=" + page + "&npp=" + nombreParPage);
            foreach (Champ field in formu.getListeChamp())
            {
                if (string.IsNullOrEmpty(field.getValeur())) continue;
                href.Append('&').Append(WebUtility.UrlEncode(field.getNom())).Append('=')
                    .Append(WebUtility.UrlEncode(field.getValeur()));
            }
            return "<li class='page-item'><a class='page-link' href='" + WebUtility.HtmlEncode(href.ToString()) + "'>"
                + WebUtility.HtmlEncode(label) + "</a></li>";
        }

        private static PropertyInfo FindProperty(ClassMAPTable obj, string name)
        {
            return ListeColonneTable.getFieldListeHeritage(obj).FirstOrDefault(property =>
                string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}