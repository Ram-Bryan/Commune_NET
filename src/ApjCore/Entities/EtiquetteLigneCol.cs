using System.Collections.Generic;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.EtiquetteLigneCol.</summary>
    public class EtiquetteLigneCol
    {
        internal List<ValeurEtiquette> ligne = new List<ValeurEtiquette>();

        public List<ValeurEtiquette> getLigne() { return ligne; }
        public void setLigne(List<ValeurEtiquette> ligne) { this.ligne = ligne; }

        public EtiquetteLigneCol()
        {
        }

        public EtiquetteLigneCol(ValeurEtiquette v)
        {
            getLigne().Add(v);
        }

        public void ajouter(ClassMAPTable c)
        {
        }

        public bool comparer(EtiquetteLigneCol autre)
        {
            int i = 0;
            foreach (ValeurEtiquette valLigne in ligne)
            {
                ValeurEtiquette valAutre = autre.getLigne()[i];
                if (!string.Equals(valAutre.getValeur(), valLigne.getValeur(), System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                i++;
            }
            return true;
        }
    }
}
