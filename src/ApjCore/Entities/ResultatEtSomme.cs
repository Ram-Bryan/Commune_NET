using System;
using System.Reflection;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ResultatEtSomme.</summary>
    public class ResultatEtSomme
    {
        internal object[] resultat;
        private double[] sommeEtNombre;

        public ResultatEtSomme()
        {
        }

        public ResultatEtSomme(object[] r, double[] rn)
        {
            setResultat(r);
            setSommeEtNombre(rn);
        }

        public ResultatEtSomme(object[] r)
        {
            setResultat(r);
        }

        public object[] getResultat() { return resultat; }
        public double[] getSommeEtNombre() { return sommeEtNombre; }
        public void setResultat(object[] resultat) { this.resultat = resultat; }
        public void setSommeEtNombre(double[] sommeEtNombre) { this.sommeEtNombre = sommeEtNombre; }

        public void initialise(string[] colSomme)
        {
            resultat = new ClassMAPTable[0];
            if (colSomme == null)
            {
                sommeEtNombre = new double[1];
                sommeEtNombre[0] = 0.0;
            }
            else
            {
                sommeEtNombre = new double[colSomme.Length + 1];
                for (int i = 0; i < colSomme.Length; i++)
                {
                    sommeEtNombre[i] = 0.0;
                }
                sommeEtNombre[colSomme.Length] = 0.0;
            }
        }

        public void cacher(string nomChamp)
        {
            if (resultat == null || resultat.Length == 0)
            {
                return;
            }
            ClassMAPTable[] eq = (ClassMAPTable[])resultat;
            PropertyInfo attr = eq[0].getFieldByName(nomChamp);
            if (attr == null)
            {
                return;
            }
            for (int i = 0; i < eq.Length; i++)
            {
                CGenUtil.setValChamp(eq[i], attr, 0);
            }
            for (int j = 0; j < sommeEtNombre.Length; j++)
            {
                sommeEtNombre[j] = 0.0;
            }
        }

        public void cacherMontant()
        {
            cacher("montant");
        }
    }
}
