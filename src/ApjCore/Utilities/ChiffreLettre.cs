using System;
using System.Globalization;
using System.Text;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.ChiffreLettre (conversion nombre -> lettres, français).
    /// </summary>
    public static class ChiffreLettre
    {
        public static string convertIntToString(long intToString)
        {
            long valeur = intToString;
            StringBuilder result = new StringBuilder();
            if (valeur < 0L)
            {
                result.Append("-");
                valeur = -1L * valeur;
            }
            if (valeur > 1000000000L)
            {
                long valeurSupMilliard = valeur / 1000000000L;
                result.Append(" ").Append(convertIntToString(valeurSupMilliard)).Append(" milliard");
                valeur -= valeurSupMilliard * 1000000000L;
            }
            if (valeur < 1000000000L && valeur > 1000000L)
            {
                int valeurMillion = (int)valeur / 1000000;
                result.Append(" ").Append(convertIntToString(valeurMillion)).Append(" million(s)");
                valeur -= valeurMillion * 1000000L;
            }
            if (valeur < 1000000L && valeur > 1000L)
            {
                int valeurMille = (int)valeur / 1000;
                if (valeurMille > 1)
                {
                    result.Append(" ").Append(convertIntToString(valeurMille)).Append(" mille");
                }
                else
                {
                    result.Append(" mille");
                }
                valeur -= valeurMille * 1000L;
            }
            if (valeur < 1000L && valeur > 100L)
            {
                int valeurCent = (int)valeur / 100;
                if (valeurCent > 1)
                {
                    result.Append(" ").Append(convertIntToString(valeurCent)).Append(" cent");
                }
                else
                {
                    result.Append(" cent");
                }
                valeur -= valeurCent * 100L;
            }
            if (valeur == 100L)
            {
                result.Append(" cent ");
                valeur -= 100L;
            }
            if (valeur == 1000L)
            {
                result.Append(" mille ");
                valeur -= 1000L;
            }
            if (valeur == 1000000L)
            {
                result.Append(" un million ");
                valeur -= 1000000L;
            }
            if (valeur == 1000000000L)
            {
                result.Append(" un milliard ");
                valeur -= 1000000000L;
            }

            switch ((int)valeur)
            {
                case 0:
                    if (result.Length == 0 || result.ToString() == "-")
                    {
                        result.Clear();
                        result.Append("zero");
                    }
                    break;
                case 1: result.Append(" un"); break;
                case 2: result.Append(" deux"); break;
                case 3: result.Append(" trois"); break;
                case 4: result.Append(" quatre"); break;
                case 5: result.Append(" cinq"); break;
                case 6: result.Append(" six"); break;
                case 7: result.Append(" sept"); break;
                case 8: result.Append(" huit"); break;
                case 9: result.Append(" neuf"); break;
                case 10: result.Append(" dix"); break;
                case 11: result.Append(" onze"); break;
                case 12: result.Append(" douze"); break;
                case 13: result.Append(" treize"); break;
                case 14: result.Append(" quatorze"); break;
                case 15: result.Append(" quinze"); break;
                case 16: result.Append(" seize"); break;
                case 17: result.Append(" dix sept"); break;
                case 18: result.Append(" dix huit"); break;
                case 19: result.Append(" dix neuf"); break;
                case 20: result.Append(" vingt"); break;
                case 30: result.Append(" trente"); break;
                case 40: result.Append(" quarante"); break;
                case 50: result.Append(" cinquante"); break;
                case 60: result.Append(" soixante"); break;
                case 70: result.Append(" soixante dix"); break;
                case 80: result.Append(" quatre vingts"); break;
                case 81: result.Append(" quatre vingts un"); break;
                case 90: result.Append(" quatre vingts-dix"); break;
                case 91: result.Append(" quatre vingts onze"); break;
                default:
                    int valeurDizaine = (int)(valeur / 10L) * 10;
                    int valeurUnite = (int)(valeur % 10L);
                    if ((valeur > 16L && valeur < 20L) || (valeur > 70L && valeur < 80L) || (valeur > 90L && valeur < 100L))
                    {
                        valeurDizaine -= 10;
                        valeurUnite += 10;
                    }
                    if (valeurDizaine == 0)
                    {
                        result.Append(" ").Append(convertIntToString(valeurUnite));
                    }
                    else if (valeurUnite == 0)
                    {
                        result.Append(" ");
                    }
                    else if (valeurUnite == 1)
                    {
                        result.Append(" ").Append(convertIntToString(valeurDizaine)).Append(" et ").Append(convertIntToString(valeurUnite));
                    }
                    else
                    {
                        result.Append(" ").Append(convertIntToString(valeurDizaine)).Append("-").Append(convertIntToString(valeurUnite));
                    }
                    break;
            }
            return result.ToString().Trim();
        }

        public static string convertRealToString(double intToString)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            long apres = (long)(100.0 * arr);
            if (apres == 0L)
            {
                return convertIntToString(valeurAvantVirgule);
            }
            if (apres >= 10L)
            {
                return convertIntToString(valeurAvantVirgule) + " , " + convertIntToString(apres);
            }
            return convertIntToString(valeurAvantVirgule) + ", zero " + convertIntToString(apres);
        }

        public static string[] convertRealToStringSepare(double intToString)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            string[] result = new string[2];
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            long apres = (long)(100.0 * arr);
            if (apres == 0L)
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = string.Empty;
            }
            else if (apres >= 10L)
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = convertIntToString(apres);
            }
            else
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = "zero " + convertIntToString(apres);
            }
            return result;
        }

        public static string convertRealToStringDevise(double intToString, string devise)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            long apres = (long)(100.0 * arr);
            if (apres == 0L)
            {
                return convertIntToString(valeurAvantVirgule) + "  " + devise + "  ";
            }
            if (apres >= 10L)
            {
                return convertIntToString(valeurAvantVirgule) + "  " + devise + "  " + convertIntToString(apres);
            }
            return convertIntToString(valeurAvantVirgule) + "  " + devise + "  zero " + convertIntToString(apres);
        }
    }
}
