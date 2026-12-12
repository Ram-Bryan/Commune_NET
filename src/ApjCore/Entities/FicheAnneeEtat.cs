using System;
using ApjCore.Constante;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.FicheAnneeEtat.</summary>
    public abstract class FicheAnneeEtat : ClassUser
    {
        public int etat { get; set; }
        public int annee { get; set; }

        protected FicheAnneeEtat()
        {
            etat = 1;
        }

        public int getAnnee() { return annee; }
        public void setAnnee(int annee) { this.annee = annee; }

        public int getEtat() { return etat; }
        public void setEtat(int etat) { this.etat = etat; }

        public string getEtatText(int value)
        {
            return chaineEtat(value);
        }

        public string chaineEtat(int value)
        {
            if (value == ConstanteEtat.getEtatCreer()) return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatValider()) return "<b style='color:green'>VIS&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatAnnuler()) return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatCloture()) return "<b style='color:orange'>CLOTUR&Eacute;(E)</b>";
            if (value == ConstanteEtat.getConstanteEtatFinaliser()) return "<b style='color:orange'>CR&Eacute;&Eacute;(E)</b>";
            return null;
        }
    }
}
