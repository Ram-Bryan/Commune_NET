using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ValeurCroises.</summary>
    public class ValeurCroises
    {
        internal double valeur;
        internal string lien;
        internal double[] listeVal;

        public ValeurCroises(double val, string lie)
        {
            setValeur(val);
            setLien(lie);
        }

        public ValeurCroises(double[] val, string lie)
        {
            setListeVal(val);
            if (val != null && val.Length >= 1)
            {
                setValeur(val[0]);
            }
            setLien(lie);
        }

        public double[] getListeVal() { return listeVal; }
        public void setListeVal(double[] listeVal) { this.listeVal = listeVal; }

        public double getValeur() { return valeur; }
        public void setValeur(double valeur) { this.valeur = valeur; }

        public string getLien() { return lien; }
        public void setLien(string lien) { this.lien = lien; }
    }
}
