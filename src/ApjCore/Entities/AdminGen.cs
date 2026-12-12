using System;
using System.Collections;
using System.Collections.Generic;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage partiel de bean.AdminGen : recherche/tri en mémoire sur des listes
    /// d'objets ClassMAPTable. Le portage complet (affichage, pagination) viendra
    /// dans les couches supérieures.
    /// </summary>
    public static class AdminGen
    {
        public static ClassMAPTable[] find(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            if (liste == null || liste.Length == 0)
            {
                return null;
            }
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                int nbMitovy = 0;
                bool ko = false;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    object valeur = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeur == null)
                    {
                        continue;
                    }
                    if (IsNumber(valeur))
                    {
                        double valgauche = Convert.ToDouble(valeur, Utilitaire.Utilitaire.INVARIANT);
                        if (valgauche != Utilitaire.Utilitaire.stringToDouble(valET[iAtr]))
                        {
                            ko = true;
                            break;
                        }
                        nbMitovy++;
                        continue;
                    }
                    string compare = valET[iAtr] == null ? null : valET[iAtr];
                    if (valeur.ToString() != compare)
                    {
                        ko = true;
                        break;
                    }
                    nbMitovy++;
                }
                if (ko || nbMitovy != attributET.Length)
                {
                    continue;
                }
                temp.Add(liste[i]);
            }
            if (temp.Count == 0)
            {
                return null;
            }
            ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(liste[0].GetType(), temp.Count);
            temp.CopyTo(retour);
            return retour;
        }

        public static ClassMAPTable findById(ClassMAPTable[] liste, string id)
        {
            if (liste == null || liste.Length == 0)
            {
                return null;
            }
            string[] colEt = new string[] { liste[0].getAttributIDName() };
            ClassMAPTable[] retour = find(liste, colEt, new string[] { id });
            return retour == null ? null : retour[0];
        }

        public static ClassMAPTable[] find(ClassMAPTable[] liste, string[] attributET, string[] valET, string[] colInt, string[] valInt)
        {
            if (liste == null || liste.Length == 0)
            {
                return null;
            }
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                int nbMitovy = 0;
                bool ko = false;
                if (attributET != null)
                {
                    for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                    {
                        object valeur = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                        if (valeur == null)
                        {
                            if (valET[iAtr] != null)
                            {
                                ko = true;
                                break;
                            }
                            nbMitovy++;
                            continue;
                        }
                        if (valeur.ToString() != valET[iAtr])
                        {
                            ko = true;
                            break;
                        }
                        nbMitovy++;
                    }
                }
                int nbMitovyInterv = 0;
                if (!ko && valInt != null)
                {
                    for (int j = 0; j < colInt.Length; j++)
                    {
                        object valeur = CGenUtil.getValeurFieldByMethod(liste[i], colInt[j]);
                        if (valeur == null)
                        {
                            continue;
                        }
                        if (IsNumber(valeur))
                        {
                            double v = Convert.ToDouble(valeur, Utilitaire.Utilitaire.INVARIANT);
                            if (v < Utilitaire.Utilitaire.stringToDouble(valInt[2 * j])
                                || v > Utilitaire.Utilitaire.stringToDouble(valInt[2 * j + 1]))
                            {
                                ko = true;
                                break;
                            }
                            nbMitovyInterv++;
                        }
                        if (valeur is DateTime)
                        {
                            DateTime d = (DateTime)valeur;
                            DateTime? min = Utilitaire.Utilitaire.stringDate(valInt[2 * j]);
                            DateTime? max = Utilitaire.Utilitaire.stringDate(valInt[2 * j + 1]);
                            if ((min.HasValue && Utilitaire.Utilitaire.compareDaty(d, min.Value) < 0)
                                || (max.HasValue && Utilitaire.Utilitaire.compareDaty(d, max.Value) > 0))
                            {
                                ko = true;
                                break;
                            }
                            nbMitovyInterv++;
                        }
                    }
                }
                if (ko
                    || (attributET != null && nbMitovy != attributET.Length)
                    || (colInt != null && nbMitovyInterv != colInt.Length))
                {
                    continue;
                }
                temp.Add(liste[i]);
            }
            ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(liste[0].GetType(), temp.Count);
            temp.CopyTo(retour);
            return retour;
        }

        public static ClassMAPTable[] trier(ClassMAPTable[] liste, string[] attributs, string[] sens)
        {
            if (liste == null)
            {
                return null;
            }
            ClassMAPTable[] copie = new ClassMAPTable[liste.Length];
            Array.Copy(liste, copie, liste.Length);
            Array.Sort(copie, delegate (ClassMAPTable a, ClassMAPTable b)
            {
                for (int i = 0; i < attributs.Length; i++)
                {
                    int cmp = a.compareTo(b, attributs[i]);
                    if (cmp != 0)
                    {
                        bool desc = sens != null && i < sens.Length && "DESC".Equals(sens[i], StringComparison.OrdinalIgnoreCase);
                        return desc ? -cmp : cmp;
                    }
                }
                return 0;
            });
            return copie;
        }

        public static double calculSommeDouble(ClassMAPTable[] c, string nomCol)
        {
            double somme = 0.0;
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);
                    if (o is int || o is long || o is short || o is byte)
                    {
                        somme += Convert.ToDouble(o, Utilitaire.Utilitaire.INVARIANT);
                    }
                    else
                    {
                        somme += double.Parse(Convert.ToString(o, Utilitaire.Utilitaire.INVARIANT), Utilitaire.Utilitaire.INVARIANT);
                    }
                }
                return Math.Round(somme * 100.0) / 100.0;
            }
            catch (Exception)
            {
                return 0.0;
            }
        }

        private static bool IsNumber(object value)
        {
            return value is int || value is long || value is short || value is byte
                   || value is float || value is double || value is decimal;
        }
    }
}
