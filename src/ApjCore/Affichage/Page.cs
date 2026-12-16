using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using ApjCore.Abstractions;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Affichage
{
    public class Page
    {
        protected Formulaire formu;
        private ClassMAPTable baseObjet;
        private IDictionary<string, string> req;
        private string lien;
        private string apres;
        private string titre;
        private IUserEjb utilisateur;

        public Page() { }
        public Page(ClassMAPTable objet, IDictionary<string, string> request) { baseObjet = objet; req = request; }
        public Formulaire getFormu() { return formu; }
        public void setFormu(Formulaire value) { formu = value; }
        public ClassMAPTable getBase() { return baseObjet; }
        public void setBase(ClassMAPTable value) { baseObjet = value; }
        public IDictionary<string, string> getReq() { return req; }
        public void setReq(IDictionary<string, string> value) { req = value; }
        public string getLien() { return lien; }
        public void setLien(string value) { lien = value; }
        public string getApres() { return apres; }
        public void setApres(string value) { apres = value; }
        public string getTitre() { return titre; }
        public void setTitre(string value) { titre = value; }
        public IUserEjb getUtilisateur() { return utilisateur; }
        public void setUtilisateur(IUserEjb value) { utilisateur = value; }

        public string getParamSansNull(string name)
        {
            if (req == null || !req.TryGetValue(name, out string value) || value == null || value.Equals("null", StringComparison.OrdinalIgnoreCase)) return null;
            return value;
        }

        public virtual ClassMAPTable getObjectAvecValeur()
        {
            if (baseObjet == null) throw new InvalidOperationException("Objet de base non défini.");
            foreach (PropertyInfo property in ListeColonneTable.getFieldListeHeritage(baseObjet))
            {
                if (!property.CanWrite) continue;
                string value = getParamSansNull(property.Name);
                if (value == null) continue;
                object parsed = ConvertValue(value, property.PropertyType);
                CGenUtil.setValChamp(baseObjet, property, parsed);
            }
            return baseObjet;
        }

        protected static object ConvertValue(string value, Type targetType)
        {
            Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (type == typeof(string)) return value;
            if (type == typeof(DateTime))
            {
                if (string.IsNullOrWhiteSpace(value)) return targetType == type ? DateTime.MinValue : null;
                if (DateTime.TryParseExact(value, new[] { "dd/MM/yyyy", "yyyy-MM-dd", "dd/MM/yyyy HH:mm:ss" }, CultureInfo.GetCultureInfo("fr-FR"), DateTimeStyles.None, out DateTime date)) return date;
                return DateTime.Parse(value, CultureInfo.GetCultureInfo("fr-FR"));
            }
            if (string.IsNullOrWhiteSpace(value))
                return Nullable.GetUnderlyingType(targetType) != null
                    ? null
                    : (type.IsValueType ? Activator.CreateInstance(type) : null);
            if (type == typeof(double)) return ApjCore.Utilitaire.Utilitaire.stringToDouble(value);
            if (type == typeof(float)) return ApjCore.Utilitaire.Utilitaire.stringToFloat(value);
            if (type == typeof(int)) return ApjCore.Utilitaire.Utilitaire.stringToInt(value);
            if (type == typeof(long)) return long.Parse(value, CultureInfo.InvariantCulture);
            if (type == typeof(bool)) return value == "1" || bool.Parse(value);
            return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }
    }
}