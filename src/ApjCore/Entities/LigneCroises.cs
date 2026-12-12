using System;
using System.Collections.Generic;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.LigneCroises.</summary>
    public class LigneCroises
    {
        internal List<ValeurCroises> ligne = new List<ValeurCroises>();

        public List<ValeurCroises> getLigne() { return ligne; }
        public void setLigne(List<ValeurCroises> ligne) { this.ligne = ligne; }

        public void ajouter(ValeurCroises v)
        {
            getLigne().Add(v);
        }

        public LigneCroises(double c, string lien)
        {
            ligne.Add(new ValeurCroises(c, lien));
        }
    }
}
