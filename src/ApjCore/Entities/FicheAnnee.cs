using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.FicheAnnee.</summary>
    public abstract class FicheAnnee : ClassUser
    {
        public int annee { get; set; }

        public int getAnnee() { return annee; }
        public void setAnnee(int annee) { this.annee = annee; }
    }
}
