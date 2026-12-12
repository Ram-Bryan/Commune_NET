using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net;
using System.Text;
using ApjCore.Bean;

namespace ApjCore.Affichage
{
    public class Formulaire
    {
        private Champ[] listeChamp = new Champ[0];
        private ClassMAPTable objet;
        private int nbLigne;
        private string anotherButton = string.Empty;
        private bool estFille;
        private bool afficherActionsInsert;
        private string[] colOrdre;

        public Champ[] getListeChamp() { return listeChamp; }
        public void setListeChamp(Champ[] value) { listeChamp = value ?? new Champ[0]; }
        public ClassMAPTable getObjet() { return objet; }
        public void setObjet(ClassMAPTable value) { objet = value; }
        public int getNbLigne() { return nbLigne; }
        public void setNbLigne(int value) { nbLigne = value; }
        public string getAnotherButton() { return anotherButton; }
        public void setAnotherButton(string value) { anotherButton = value ?? string.Empty; }
        public void setEstFille(bool value) { estFille = value; }
        public bool isEstFille() { return estFille; }

        public Champ getChamp(string nomChamp)
        {
            foreach (Champ champ in listeChamp)
                if (champ != null && string.Equals(champ.getNom(), nomChamp, StringComparison.OrdinalIgnoreCase)) return champ;
            return null;
        }

        public void changerEnChamp(Champ[] listes)
        {
            if (listes == null) return;
            foreach (Champ nouveau in listes)
            {
                if (nouveau == null) continue;
                for (int i = 0; i < listeChamp.Length; i++)
                {
                    string fieldName = listeChamp[i].getNom();
                    bool match = estFille
                        ? fieldName != null && fieldName.StartsWith(nouveau.getNom() + "_", StringComparison.OrdinalIgnoreCase)
                        : string.Equals(fieldName, nouveau.getNom(), StringComparison.OrdinalIgnoreCase);
                    if (!match) continue;

                    string valeurChamp = listeChamp[i].getValeur();
                    nouveau.setValeur(valeurChamp);
                    if (estFille && nouveau is Liste liste)
                    {
                        Liste replacement = new Liste(fieldName, liste.getSingleton(), liste.getColAffiche(), liste.getColValeur());
                        replacement.setLibelle(listeChamp[i].getLibelle());
                        replacement.setValeur(valeurChamp);
                        replacement.setVisible(listeChamp[i].getVisible());
                        listeChamp[i] = replacement;
                    }
                    else
                    {
                        string ancienNom = fieldName;
                        listeChamp[i] = nouveau;
                        if (estFille) listeChamp[i].setNom(ancienNom);
                    }
                }
            }
        }

        public ListeChamp getChampMulitple(string nom)
        {
            List<Champ> fields = new List<Champ>();
            foreach (Champ champ in listeChamp)
            {
                string fieldName = champ == null ? null : champ.getNom();
                if (string.IsNullOrEmpty(fieldName)) continue;
                string[] split = fieldName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length < 2) continue;
                string gauche = string.Empty;
                for (int i = 0; i < split.Length - 1; i++) gauche += split[i];
                if (string.Equals(gauche, nom, StringComparison.OrdinalIgnoreCase)) fields.Add(champ);
            }
            return new ListeChamp(this, fields);
        }

        public string[] getColOrdre() { return colOrdre; }

        public void setColOrdre(string[] ordre)
        {
            colOrdre = ordre;
        }

        public void getAllData(DbConnection connection)
        {
            foreach (Champ champ in listeChamp)
                if (champ is Liste liste) liste.findData(connection);
        }

        public void getAllDataFille(DbConnection connection) { getAllData(connection); }

        public string getHtmlInsert()
        {
            StringBuilder html = new StringBuilder();
            foreach (Champ champ in listeChamp) html.Append(champ.getHtmlInsert());
            html.Append(anotherButton);
            if (afficherActionsInsert)
            {
                html.Append("<div class='box-footer'><button type='submit' name='Submit2' class='btn btn-primary'>Ajouter</button>")
                    .Append("<button type='reset' class='btn btn-secondary'>Réinitialiser</button></div>");
            }
            return html.ToString();
        }

        public string getHtmlEnsemble()
        {
            return "<div class='apj-search-fields'>" + getHtmlInsert()
                + "<div class='form-actions'><button type='submit' name='afficher' value='Rechercher' class='btn btn-primary'>Rechercher</button>"
                + "<button type='reset' class='btn btn-secondary'>Réinitialiser</button></div></div>";
        }

        public string getHtmlTableauInsert()
        {
            SortedSet<int> indices = new SortedSet<int>();
            foreach (Champ champ in listeChamp)
            {
                int index = FieldRowIndex(champ.getNom());
                if (index >= 0) indices.Add(index);
            }
            if (indices.Count == 0) return getHtmlInsert();
            int firstIndex = indices.Min;

            List<string> columns = new List<string>();
            if (colOrdre != null)
            {
                foreach (string column in colOrdre)
                    if (!string.IsNullOrEmpty(column)) columns.Add(column);
            }
            else
            {
                foreach (Champ field in listeChamp)
                {
                    string name = field.getNom();
                    int index = FieldRowIndex(name);
                    if (index < 0) continue;
                    string baseName = name.Substring(0, name.LastIndexOf('_'));
                    bool exists = false;
                    foreach (string column in columns)
                        if (string.Equals(column, baseName, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }
                    if (!exists) columns.Add(baseName);
                }
            }

            StringBuilder html = new StringBuilder("<div class='table-responsive'><table class='table'><thead><tr>");
            // Parité Java (Formulaire.makeHtmlInsertTableauIndexTemplate) : colonne de
            // cases à cocher "ids" + case "tout cocher" pour choisir les lignes filles.
            html.Append("<th class='contenuetable' style='text-align: center'><input onclick=\"CocheToutCheckbox(this, 'ids')\" type='checkbox'></th>");
            foreach (string column in columns)
            {
                Champ field = getChampTableau(column, firstIndex);
                if (field == null || !field.getVisible()) continue;
                html.Append("<th>").Append(WebUtility.HtmlEncode(field.getLibelle() ?? field.getNom())).Append("</th>");
            }
            html.Append("</tr></thead><tbody>");
            foreach (int index in indices)
            {
                html.Append("<tr>");
                html.Append("<td style=\"text-align: center;vertical-align: middle;\" align=center><input type='checkbox' value='")
                    .Append(index).Append("' name='ids' id='checkbox").Append(index).Append("'/></td>");
                foreach (string column in columns)
                {
                    Champ champ = getChampTableau(column, index);
                    if (champ == null) continue;
                    if (champ.getVisible()) html.Append("<td>").Append(champ.getHtmlTableauInsert(index)).Append("</td>");
                    else html.Append(champ.getHtmlTableauInsert(index));
                }
                // Les champs invisibles hors colOrdre doivent quand même être soumis.
                foreach (Champ champ in listeChamp)
                {
                    string name = champ.getNom();
                    if (name == null || FieldRowIndex(name) != index) continue;
                    string baseName = name.Substring(0, name.LastIndexOf('_'));
                    bool listed = false;
                    foreach (string column in columns)
                        if (string.Equals(column, baseName, StringComparison.OrdinalIgnoreCase)) { listed = true; break; }
                    if (listed || champ.getVisible()) continue;
                    html.Append(champ.getHtmlTableauInsert(index));
                }
                html.Append("</tr>");
            }
            return html.Append("</tbody></table></div>").ToString();
        }

        private static int FieldRowIndex(string name)
        {
            if (string.IsNullOrEmpty(name)) return -1;
            int separator = name.LastIndexOf('_');
            if (separator <= 0 || separator == name.Length - 1) return -1;
            return int.TryParse(name.Substring(separator + 1), out int index) ? index : -1;
        }

        private Champ getChampTableau(string baseName, int index)
        {
            string expected = baseName + "_" + index;
            foreach (Champ champ in listeChamp)
                if (string.Equals(champ.getNom(), expected, StringComparison.OrdinalIgnoreCase)) return champ;
            return null;
        }

        public void makeHtmlInsertTabIndex() { afficherActionsInsert = true; }
        public void makeHtmlInsertTableauIndex() { }
    }
}