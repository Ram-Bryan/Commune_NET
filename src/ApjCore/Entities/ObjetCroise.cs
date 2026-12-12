using System;
using System.Reflection;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ObjetCroise.</summary>
    public class ObjetCroise
    {
        internal double[][] croise;
        internal string nomCol;
        internal string nomLigne;
        internal string[] valCol;
        internal string[] valLigne;
        internal object[] aCroise;
        internal string nomTable;
        internal string nomCentre;
        internal double[] sommeColonne;
        internal double[] sommeLigne;
        internal double sommeTotal;

        public ObjetCroise(object[] obj, string nomCol, string nomLigne, string centre, string table)
        {
            setACroise(obj);
            setNomCol(nomCol);
            setNomLigne(nomLigne);
            if (string.Equals(nomCol, nomLigne, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Colonne et ligne identique");
            }
            setNomTable(table);
            setNomCentre(centre);
            setValColBdd();
            calculCroise();
            calculSommeColonne();
            setValColBdd();
            calculSommeLigne();
            calculSommeTotal();
        }

        public void calculSommeTotal()
        {
            for (int i = 0; i < sommeLigne.Length; i++)
            {
                sommeTotal += sommeLigne[i];
            }
        }

        public void calculSommeLigne()
        {
            sommeLigne = new double[valLigne.Length];
            for (int i = 0; i < valLigne.Length; i++)
            {
                sommeLigne[i] = 0.0;
                for (int k = 0; k < valCol.Length; k++)
                {
                    sommeLigne[i] += croise[i][k];
                }
            }
        }

        public void calculSommeColonne()
        {
            sommeColonne = new double[valCol.Length];
            for (int i = 0; i < valCol.Length; i++)
            {
                sommeColonne[i] = 0.0;
                for (int k = 0; k < valLigne.Length; k++)
                {
                    sommeColonne[i] += croise[k][i];
                }
            }
        }

        public void calculCroise()
        {
            croise = new double[valLigne.Length][];
            for (int i = 0; i < valLigne.Length; i++)
            {
                croise[i] = new double[valCol.Length];
                for (int j = 0; j < valCol.Length; j++)
                {
                    croise[i][j] = getSommeUnique(valLigne[i], valCol[j]);
                }
            }
        }

        public string getSortie()
        {
            string resultat = "";
            try
            {
                for (int i = 0; i < aCroise.Length; i++)
                {
                    resultat += Convert.ToString(invokeGetter(aCroise[i], nomCentre), Utilitaire.Utilitaire.INVARIANT);
                }
                return resultat;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return resultat;
            }
        }

        public double getSommeUnique(string valLi, string valCo)
        {
            double retour = 0.0;
            try
            {
                for (int i = 0; i < aCroise.Length; i++)
                {
                    string valColAi = Convert.ToString(invokeGetter(aCroise[i], nomCol), Utilitaire.Utilitaire.INVARIANT);
                    string valLigneAi = Convert.ToString(invokeGetter(aCroise[i], nomLigne), Utilitaire.Utilitaire.INVARIANT);
                    if (!string.Equals(valColAi, valCo, StringComparison.OrdinalIgnoreCase)
                        || !string.Equals(valLigneAi, valLi, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    object temp = invokeGetter(aCroise[i], nomCentre);
                    if (temp != null)
                    {
                        retour += Convert.ToDouble(temp, Utilitaire.Utilitaire.INVARIANT);
                    }
                }
                return retour;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 0.0;
            }
        }

        private static object invokeGetter(object obj, string champ)
        {
            string nomMethode = "get" + Utilitaire.Utilitaire.convertDebutMajuscule(champ);
            MethodInfo method = obj.GetType().GetMethod(nomMethode, Type.EmptyTypes);
            if (method == null)
            {
                PropertyInfo prop = obj.GetType().GetProperty(champ);
                return prop == null ? null : prop.GetValue(obj, null);
            }
            return method.Invoke(obj, null);
        }

        public void setValColBdd()
        {
            try
            {
                valCol = Utilitaire.Utilitaire.getvalCol(nomTable, nomCol);
                valLigne = Utilitaire.Utilitaire.getvalCol(nomTable, nomLigne);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }

        public object[] getACroise() { return aCroise; }
        public double[][] getCroise() { return croise; }
        public string getNomCol() { return nomCol; }
        public string getNomLigne() { return nomLigne; }
        public string[] getValCol() { return valCol; }
        public string[] getValLigne() { return valLigne; }

        public void setNomLigne(string nomLigne) { this.nomLigne = nomLigne; }
        public void setNomCol(string nomCol) { this.nomCol = nomCol; }
        public void setCroise(double[][] croise) { this.croise = croise; }
        public void setACroise(object[] aCroise) { this.aCroise = aCroise; }

        public string getNomTable() { return nomTable; }
        public void setNomTable(string nomTable) { this.nomTable = nomTable; }

        public string getNomCentre() { return nomCentre; }
        public void setNomCentre(string nomCentre) { this.nomCentre = nomCentre; }

        public double[] getSommeLigne() { return sommeLigne; }
        public double[] getSommeColonne() { return sommeColonne; }
        public double getSommeTotal() { return sommeTotal; }
    }
}
