using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Reflection;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Affichage
{
    public class PageInsert : Page
    {
        private ClassMAPTable critere;
        private string champReturn;
        private string champUrl;

        public PageInsert() { }

        public PageInsert(ClassMAPTable objet, IDictionary<string, string> request, ApjCore.Abstractions.IUserEjb utilisateur = null)
            : base(objet, request)
        {
            setUtilisateur(utilisateur);
            critere = objet;
            if (string.Equals(getParamSansNull("acte"), "update", StringComparison.OrdinalIgnoreCase))
            {
                string id = getParamSansNull(objet.getAttributIDName());
                if (!string.IsNullOrEmpty(id))
                {
                    using (DbConnection connection = new UtilDB().GetConn())
                    {
                        ClassMAPTable loaded = objet.getById(id, objet.getNomTable(), connection);
                        if (loaded != null) setBase(loaded);
                    }
                }
            }
            champReturn = getParamSansNull("champReturn");
            champUrl = getParamSansNull("champUrl");
            makeFormulaire();
        }

        public ClassMAPTable getCritere() { return critere; }
        public void setCritere(ClassMAPTable value) { critere = value; }
        public string getChampReturn() { return champReturn; }
        public void setChampReturn(string value) { champReturn = value; }
        public string getChampUrl() { return champUrl; }
        public void setChampUrl(string value) { champUrl = value; }

        public void makeFormulaire()
        {
            // Parité Java (PageInsert.makeFormulaire) : les champs sont construits à
            // partir des colonnes réelles de la table (ListeColonneTable.getFromListe),
            // et non de toutes les propriétés héritées (etat, iduser, service, etc.).
            List<Champ> champs = new List<Champ>();
            bool isUpdate = string.Equals(getParamSansNull("acte"), "update", StringComparison.OrdinalIgnoreCase)
                || string.Equals(getParamSansNull("acte"), "dupliquer", StringComparison.OrdinalIgnoreCase);
            foreach (ApjCore.Bean.Champ colonne in ListeColonneTable.getFromListe(getBase(), null))
            {
                string name = colonne.getNomColonne();
                bool isId = string.Equals(name, getBase().getAttributIDName(), StringComparison.OrdinalIgnoreCase);
                if (isId && !isUpdate) continue;
                PropertyInfo property = colonne.getNomClasse();
                if (property == null || !property.CanRead || !property.CanWrite) continue;
                Champ champ = CreateChamp(name, property.PropertyType);
                champ.setValeur(FormatValue(property.GetValue(getBase())));
                if (isId) champ.setAutre("readonly");
                champs.Add(champ);
            }
            formu = new Formulaire();
            formu.setListeChamp(champs.ToArray());
            formu.setObjet(getBase());
        }

        internal static Champ CreateChamp(string name, Type propertyType)
        {
            Type type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            Champ champ = new Champ(name);
            if (type == typeof(DateTime)) champ.setType("date");
            else if (type == typeof(double) || type == typeof(float) || type == typeof(decimal) || type == typeof(int) || type == typeof(long)) champ.setType("number");
            return champ;
        }

        internal static string FormatValue(object value)
        {
            if (value == null) return string.Empty;
            if (value is DateTime date) return date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
        }

        public void preparerDataFormu()
        {
            using (DbConnection connection = new UtilDB().GetConn()) formu.getAllData(connection);
        }
    }
}