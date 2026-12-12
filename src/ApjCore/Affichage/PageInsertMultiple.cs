using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Reflection;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Affichage
{
    public class PageInsertMultiple : Page
    {
        private Formulaire formufle;
        private ClassMAPTable fille;
        private int nombreLigne;
        private int tailleFille;
        private string[] tabIndice;

        public PageInsertMultiple(ClassMAPTable mere, ClassMAPTable fille, IDictionary<string, string> request, int nbLine, string[] tabIndice = null, ApjCore.Abstractions.IUserEjb utilisateur = null)
            : base(mere, request)
        {
            this.fille = fille;
            setUtilisateur(utilisateur);
            this.tabIndice = NormalizeIndices(tabIndice);
            nombreLigne = Math.Max(1, nbLine);
            string action = getParamSansNull("acte");
            string id = getParamSansNull(mere.getAttributIDName());
            if ((string.Equals(action, "update", StringComparison.OrdinalIgnoreCase) || string.Equals(action, "dupliquer", StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrEmpty(id))
                ChargerExistants(id, string.Equals(action, "dupliquer", StringComparison.OrdinalIgnoreCase));
            MakeFormulaires();
        }

        public Formulaire getFormufle() { return formufle; }
        public ClassMAPTable getFille() { return fille; }
        public void setFille(ClassMAPTable value) { fille = value; }
        public int getNombreLigne() { return nombreLigne; }
        public void setNombreLigne(int value) { nombreLigne = Math.Max(1, value); }
        public int getTailleFille() { return tailleFille; }
        public void setTabIndice(string[] value) { tabIndice = value; }
        public string[] getTabIndice() { return tabIndice; }

        private void ChargerExistants(string id, bool dupliquer)
        {
            using (DbConnection connection = new UtilDB().GetConn())
            {
                ClassMAPTable loaded = getBase().getById(id, getBase().getNomTable(), connection);
                if (loaded != null) setBase(loaded);
                ClassMere mere = (ClassMere)getBase();
                string liaison = mere.getLiaisonFille();
                if (!string.IsNullOrEmpty(liaison))
                {
                    ((ClassFille)fille).setLiaisonMere(liaison);
                    CGenUtil.setValChamp(fille, fille.getFieldByName(liaison), id);
                }
                object[] values = CGenUtil.rechercher(fille, null, null, connection, string.Empty);
                List<ClassFille> rows = new List<ClassFille>();
                foreach (object value in values)
                {
                    ClassFille row = (ClassFille)value;
                    if (dupliquer) row.setTuppleId(null);
                    rows.Add(row);
                }
                mere.setFille(rows.ToArray());
                tailleFille = rows.Count;
                nombreLigne = Math.Max(nombreLigne, tailleFille + 1);
            }
        }

        private void MakeFormulaires()
        {
            PageInsert parent = new PageInsert(getBase(), getReq(), getUtilisateur());
            formu = parent.getFormu();
            List<Champ> childFields = new List<Champ>();
            // Parité Java (PageInsertMultiple.makeFormulaire) : les colonnes filles
            // proviennent de la table réelle, pas de toutes les propriétés héritées.
            ApjCore.Bean.Champ[] colonnes = ListeColonneTable.getFromListe(fille, null);
            ClassFille[] existantes = ((ClassMere)getBase()).getFille() ?? new ClassFille[0];
            for (int row = 0; row < nombreLigne; row++)
            {
                foreach (ApjCore.Bean.Champ colonne in colonnes)
                {
                    string baseName = colonne.getNomColonne();
                    PropertyInfo property = colonne.getNomClasse();
                    if (property == null || !property.CanRead || !property.CanWrite) continue;
                    string name = baseName + "_" + row;
                    Champ champ = PageInsert.CreateChamp(name, property.PropertyType);
                    string value = getParamSansNull(name);
                    if (value == null && row < existantes.Length)
                        value = PageInsert.FormatValue(property.GetValue(existantes[row]));
                    champ.setValeur(value);
                    if (baseName.Equals(fille.getAttributIDName(), StringComparison.OrdinalIgnoreCase)
                        || baseName.Equals("mere", StringComparison.OrdinalIgnoreCase)
                        || baseName.Equals(((ClassMere)getBase()).getLiaisonFille(), StringComparison.OrdinalIgnoreCase)) champ.setVisible(false);
                    childFields.Add(champ);
                }
            }
            formufle = new Formulaire();
            formufle.setListeChamp(childFields.ToArray());
            formufle.setObjet(fille);
            formufle.setNbLigne(nombreLigne);
            formufle.setEstFille(true);
        }

        public void preparerDataFormu()
        {
            using (DbConnection connection = new UtilDB().GetConn())
            {
                formu.getAllData(connection);
                formufle.getAllDataFille(connection);
            }
        }

        public override ClassMAPTable getObjectAvecValeur()
        {
            Page page = new Page(getBase(), getReq());
            return page.getObjectAvecValeur();
        }

        public ClassMAPTable[] getObjectFilleAvecValeur() { return GetObjectFilles(true); }
        public ClassMAPTable[] getObjectFilleAvecValeurSansControle() { return GetObjectFilles(false); }

        private static string[] NormalizeIndices(string[] values)
        {
            if (values == null) return null;
            List<string> indices = new List<string>();
            foreach (string value in values)
            {
                if (string.IsNullOrWhiteSpace(value)) continue;
                foreach (string part in value.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    indices.Add(part.Trim());
            }
            return indices.ToArray();
        }

        // Portage de PageInsertMultiple.getObjectFilleAvecValeur : seules les lignes
        // cochées (name='ids') sont construites. Sans case cochée, Java lève
        // « Vous devez cocher » ; la variante SansControle renvoie un tableau vide.
        private ClassMAPTable[] GetObjectFilles(bool strict)
        {
            string[] indices = tabIndice;
            if (indices == null || indices.Length == 0)
            {
                if (strict) throw new Exception("Vous devez cocher");
                return new ClassMAPTable[0];
            }

            List<ClassMAPTable> result = new List<ClassMAPTable>();
            PropertyInfo[] properties = ListeColonneTable.getFieldListeHeritage(fille);
            foreach (string text in indices)
            {
                if (!int.TryParse(text, out int row) || row < 0) continue;
                if (row >= nombreLigne) nombreLigne = row + 1;
                Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (PropertyInfo property in properties)
                {
                    if (!property.CanWrite) continue;
                    string value = getParamSansNull(property.Name + "_" + row);
                    if (value != null) values[property.Name] = value;
                }
                ClassMAPTable child = (ClassMAPTable)Activator.CreateInstance(fille.GetType());
                Page childPage = new Page(child, values);
                childPage.getObjectAvecValeur();
                result.Add(child);
            }

            if (result.Count == 0 && strict) throw new Exception("Vous devez cocher");
            return result.ToArray();
        }
    }
}