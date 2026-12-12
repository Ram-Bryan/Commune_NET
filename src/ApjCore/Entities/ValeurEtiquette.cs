using System;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ValeurEtiquette.</summary>
    public class ValeurEtiquette
    {
        internal string valeur;
        internal string lien;
        internal string type = "valeur";
        internal string align = "right";

        public string getAlign() { return align; }
        public void setAlign(string align) { this.align = align; }

        public string getType() { return type; }
        public void setType(string type) { this.type = type; }

        public string getValeur() { return valeur; }
        public void setValeur(string valeur) { this.valeur = valeur; }

        public string getLien() { return lien; }
        public void setLien(string lien) { this.lien = lien; }

        public ValeurEtiquette(string val, string lie)
        {
            setValeur(formatter(val));
            setLien(lie);
            setType("entete");
            setAlign("left");
        }

        public ValeurEtiquette(double val, string lie)
        {
            setValeur(Utilitaire.Utilitaire.formaterAr(val));
            setLien(lie);
        }

        public ValeurEtiquette(ValeurCroises v)
        {
            if (v != null)
            {
                if (v.getListeVal() != null && v.getListeVal().Length > 0)
                {
                    string retour = "";
                    for (int i = 0; i < v.getListeVal().Length; i++)
                    {
                        retour = retour + Utilitaire.Utilitaire.formaterAr(v.getListeVal()[i]);
                        if (i >= v.getListeVal().Length - 1)
                        {
                            continue;
                        }
                        retour = retour + "<BR>";
                    }
                    setValeur(retour);
                }
                else
                {
                    setValeur(Utilitaire.Utilitaire.formaterAr(v.getValeur()));
                }
                setLien(v.getLien());
            }
        }

        public static string formatter(string val)
        {
            try
            {
                bool dat = Utilitaire.Utilitaire.isValidDate(val, "yyyy-MM-dd");
                bool dat2 = Utilitaire.Utilitaire.isValidDate(val, "yy-MM-dd");
                if (dat || dat2)
                {
                    return Utilitaire.Utilitaire.formatterDaty(val);
                }
                return val;
            }
            catch
            {
                return val;
            }
        }
    }
}
