using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ApjCore.Bean;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.Utilitaire (Java 8).
    ///
    /// Ce fichier couvre les méthodes du socle P0. Les méthodes d'affichage,
    /// d'upload CDN ou de reporting seront portées dans les packages dédiés.
    /// Le comportement Java est conservé au maximum (notamment les retours 0 /
    /// chaîne vide en cas d'erreur de conversion, et le format jj/MM/aaaa).
    /// </summary>
    public static class Utilitaire
    {
        public const string DATE_PATTERN = "dd/MM/yyyy";
        public static readonly CultureInfo FRENCH = CultureInfo.GetCultureInfo("fr-FR");
        public static readonly CultureInfo INVARIANT = CultureInfo.InvariantCulture;

        // ------------------------------------------------------------------
        // Dates / heures
        // ------------------------------------------------------------------

        public static string HeureCouranteHMSSansSeparateur()
        {
            DateTime now = DateTime.Now;
            return completerInt(2, now.Hour) + completerInt(2, now.Minute) + completerInt(2, now.Second);
        }

        public static string heureCouranteHMSSansSeparateur()
        {
            return HeureCouranteHMSSansSeparateur();
        }

        public static string heureCourante()
        {
            return DateTime.Now.ToString("HH:mm:ss", INVARIANT);
        }

        public static string heureCouranteHMS()
        {
            return heureCourante();
        }

        public static string heureCouranteHM()
        {
            DateTime now = DateTime.Now;
            return completerInt(2, now.Hour) + ":" + completerInt(2, now.Minute);
        }

        public static string getCurrentHeure()
        {
            return DateTime.Now.ToString("HH:mm:ss", INVARIANT);
        }

        public static string dateDuJour()
        {
            DateTime now = DateTime.Now;
            return completerInt(2, now.Day) + "/" + completerInt(2, now.Month) + "/" + completerInt(4, now.Year);
        }

        public static DateTime? dateDuJourSql()
        {
            return DateTime.Today;
        }

        public static string getAnneeEnCours()
        {
            return getAnnee(dateDuJour());
        }

        public static int getAneeEnCours()
        {
            return DateTime.Now.Year;
        }

        public static int getMoisEnCours()
        {
            // Fidélité Java : Calendar.get(Calendar.MONTH) est 0-based.
            return DateTime.Now.Month - 1;
        }

        public static int getMoisEnCoursReel()
        {
            return DateTime.Now.Month;
        }

        public static string getMoisEnCoursReelString()
        {
            return completerInt(2, DateTime.Now.Month);
        }

        public static string getRangMoisLettre(int rangMois)
        {
            string[] r = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
            return r[rangMois - 1];
        }

        public static int valeurCharEnChiffre(string caract)
        {
            string[] r = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", " ", "-", "\"" };
            for (int i = 0; i < r.Length; i++)
            {
                if (r[i].Equals(caract, StringComparison.OrdinalIgnoreCase))
                {
                    return i + 1;
                }
            }
            return 30;
        }

        public static string secondesToTime(int msecondes)
        {
            int secondes = msecondes % 60;
            msecondes /= 60;
            int minutes = msecondes % 60;
            int heures = msecondes / 60;
            return heures + ":" + minutes + ":" + secondes;
        }

        public static int timeToMillisecondes(string time)
        {
            int secondes = 0;
            int minutesMS = 0;
            int heuresMS = 0;
            if (time != null)
            {
                string[] splt = time.Split(':');
                if (splt.Length > 2)
                {
                    secondes = stringToInt(splt[2]);
                    minutesMS = stringToInt(splt[1]) * 60;
                    heuresMS = stringToInt(splt[0]) * 3600;
                }
                else if (splt.Length == 2)
                {
                    minutesMS = stringToInt(splt[1]) * 60;
                    heuresMS = stringToInt(splt[0]) * 3600;
                }
            }
            return secondes + minutesMS + heuresMS;
        }

        public static int diffDeuxheures(string heuredebut, int seconde)
        {
            string[] debut = split(heuredebut, ":");
            int hmsd = stringToInt(debut[0]) * 3600;
            int mmsd = stringToInt(debut[1]) * 60;
            return hmsd + mmsd + seconde;
        }

        public static int diffDeuxheures(string heuredebut, string heurefin)
        {
            return timeToMillisecondes(heurefin) - timeToMillisecondes(heuredebut);
        }

        public static int diffDeuxheures(string[] heured, string[] heuref)
        {
            return timeToMillisecondes(heuref[0]) - timeToMillisecondes(heured[0]);
        }

        public static string sommeHeures(string[] heure)
        {
            int sommeh = 0;
            int sommemn = 0;
            for (int i = 0; i < heure.Length; i++)
            {
                string[] g = split(heure[i], ":");
                sommeh += stringToInt(g[0]);
                sommemn += stringToInt(g[1]);
            }
            int x = sommemn / 60;
            if (x > 0)
            {
                sommeh += x;
                sommemn %= 60;
            }
            string hours = sommeh < 10 ? "0" + sommeh : "" + sommeh;
            string mn = sommemn < 10 ? "0" + sommemn : "" + sommemn;
            return hours + ":" + mn;
        }

        public static double dechiffrer(string caractere)
        {
            double var_total = 0.0;
            string temp = caractere.Trim();
            int var_long = temp.Length;
            for (int i = 0; i < var_long; i++)
            {
                string var_car_act = temp.Substring(i, 1);
                int var_val_act = valeurCharEnChiffre(var_car_act);
                int var_coeff = var_long - i;
                var_total += var_coeff * var_val_act;
            }
            return var_total * var_long;
        }

        public static string getLastDayOfDate(string daty)
        {
            DateTime? dt = stringDate(daty);
            return dt.HasValue ? getLastDayOfDate(dt.Value) : string.Empty;
        }

        public static string getLastDayOfDate(DateTime daty)
        {
            int last = DateTime.DaysInMonth(daty.Year, daty.Month);
            return completerInt(2, last) + "/" + completerInt(2, daty.Month) + "/" + completerInt(4, daty.Year);
        }

        public static DateTime? getLastDayOfDateSQL(DateTime? daty)
        {
            if (!daty.HasValue)
            {
                return null;
            }
            DateTime d = daty.Value;
            return new DateTime(d.Year, d.Month, DateTime.DaysInMonth(d.Year, d.Month));
        }

        public static int getTrimestre(DateTime d)
        {
            int month = d.Month;
            int reste = month % 3;
            if (reste != 0)
            {
                return month / 3 + 1;
            }
            return month / 3;
        }

        public static string getDateFinAPartirTrimestre(int trimestre, int annee)
        {
            int mois = trimestre * 3;
            if (mois == 12) return "31/" + mois + "/" + annee;
            if (mois == 9) return "30/" + mois + "/" + annee;
            if (mois == 6) return "30/" + mois + "/" + annee;
            if (mois == 3) return "31/" + mois + "/" + annee;
            return string.Empty;
        }

        public static DateTime? getLastDateInTrimestre(DateTime? d)
        {
            if (!d.HasValue)
            {
                return null;
            }
            DateTime value = d.Value;
            int annee = value.Year;
            DateTime q1Start = new DateTime(annee, 1, 1);
            DateTime q1End = new DateTime(annee, 3, 31);
            DateTime q2Start = new DateTime(annee, 4, 1);
            DateTime q2End = new DateTime(annee, 6, 30);
            DateTime q3Start = new DateTime(annee, 7, 1);
            DateTime q3End = new DateTime(annee, 9, 30);
            DateTime q4Start = new DateTime(annee, 10, 1);
            DateTime q4End = new DateTime(annee, 12, 31);

            if (value > q1Start && value < q1End) return q1End;
            if (value > q2Start && value < q2End) return q2End;
            if (value > q3Start && value < q3End) return q3End;
            if (value > q4Start && value < q4End) return q4End;
            return value;
        }

        public static string getTrimestreAnnee(DateTime d, string separateur)
        {
            return getTrimestre(d) + separateur + d.Year;
        }

        public static string getLastDateInTrimestre(string trimAnnee, string separateur)
        {
            if (string.IsNullOrEmpty(trimAnnee))
            {
                return string.Empty;
            }
            string[] parts = split(trimAnnee, separateur);
            if (parts.Length < 2)
            {
                return string.Empty;
            }
            int trimestre = stringToInt(parts[0]);
            int annee = stringToInt(parts[1]);
            return getDateFinAPartirTrimestre(trimestre, annee);
        }

        public static string moisEtAnneeToDate2(int month, int year, string minOuMax)
        {
            // Fidélité Java : Calendar.set(year, month, 1) => month 0-based.
            int realMonth = Math.Min(12, Math.Max(1, month + 1));
            int day = 1;
            if ("max".Equals(minOuMax, StringComparison.OrdinalIgnoreCase))
            {
                day = DateTime.DaysInMonth(year, realMonth);
            }
            return completerInt(2, day) + "/" + completerInt(2, realMonth) + "/" + completerInt(4, year);
        }

        public static int getLastJourInMonth(int year, int month, int day)
        {
            // Fidélité Java : month est 0-based dans l'appel.
            int realMonth = Math.Min(12, Math.Max(1, month + 1));
            return DateTime.DaysInMonth(year, realMonth);
        }

        public static int getLastJourInMonth(DateTime d)
        {
            return DateTime.DaysInMonth(d.Year, d.Month);
        }

        public static int dayOfDate(DateTime daty)
        {
            // Java Calendar : Dimanche = 1 ... Samedi = 7.
            return (int)daty.DayOfWeek + 1;
        }

        public static string getJourDate(DateTime daty)
        {
            switch (daty.DayOfWeek)
            {
                case DayOfWeek.Sunday: return "Dimanche";
                case DayOfWeek.Monday: return "Lundi";
                case DayOfWeek.Tuesday: return "Mardi";
                case DayOfWeek.Wednesday: return "Mercredi";
                case DayOfWeek.Thursday: return "Jeudi";
                case DayOfWeek.Friday: return "Vendredi";
                case DayOfWeek.Saturday: return "Samedi";
                default: return null;
            }
        }

        public static string decimalToHexa(double number)
        {
            int puissance = 1;
            string petit_hexa = string.Empty;
            while (number / Math.Pow(16.0, puissance) >= 16.0)
            {
                puissance++;
            }
            double nombre_dec1 = number;
            do
            {
                double temp = nombre_dec1 / Math.Pow(16.0, puissance);
                string val_prov = ((long)temp).ToString(INVARIANT);
                nombre_dec1 = number % Math.Pow(16.0, puissance);
                if (val_prov == "10") val_prov = "A";
                else if (val_prov == "11") val_prov = "B";
                else if (val_prov == "12") val_prov = "C";
                else if (val_prov == "13") val_prov = "D";
                else if (val_prov == "14") val_prov = "E";
                else if (val_prov == "15") val_prov = "F";
                petit_hexa += val_prov;
            } while (--puissance >= 0);
            return petit_hexa;
        }

        public static bool isStringNumeric(string str)
        {
            if (str == null || str.Length == 0)
            {
                return false;
            }
            bool isDecimalSeparatorFound = false;
            char localeDecimalSeparator = FRENCH.NumberFormat.NumberDecimalSeparator[0];
            string body = str.Length > 1 ? str.Substring(1) : string.Empty;
            foreach (char c in body)
            {
                if (char.IsDigit(c)) continue;
                if (c == localeDecimalSeparator && !isDecimalSeparatorFound && c != ' ')
                {
                    isDecimalSeparatorFound = true;
                    continue;
                }
                return false;
            }
            return true;
        }

        public static string convertDatyFormtoRealDatyFormat(string daty)
        {
            if (string.IsNullOrEmpty(daty) || daty.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }
            string[] tableau = split(daty, "-");
            if (tableau.Length == 3)
            {
                return tableau[2] + "/" + tableau[1] + "/" + tableau[0];
            }
            return string.Empty;
        }

        public static string[] ajouterTableauString(string[] s1, string[] s2)
        {
            string[] retour = new string[s1.Length + s2.Length];
            int i = 0;
            for (; i < s1.Length; i++)
            {
                retour[i] = s1[i];
            }
            for (int j = 0; j < s2.Length; j++)
            {
                retour[i + j] = s2[j];
            }
            return retour;
        }

        public static string[] concatener(string[] t1, string[] t2)
        {
            int taille = t1.Length + t2.Length;
            string[] retour = new string[taille];
            for (int i = 0; i < t1.Length; i++)
            {
                retour[i] = t1[i];
            }
            for (int j = t1.Length; j < taille; j++)
            {
                retour[j] = t2[j - t1.Length];
            }
            return retour;
        }

        public static string getGenre(string sexe)
        {
            if (sexe == null) return null;
            if (sexe.Equals("M", StringComparison.OrdinalIgnoreCase)) return "Masculin";
            if (sexe.Equals("F", StringComparison.OrdinalIgnoreCase)) return "Feminin";
            return null;
        }

        public static string champNull(string nul)
        {
            if (nul == null || nul.Equals("null", StringComparison.OrdinalIgnoreCase) || nul.Length == 0)
            {
                return string.Empty;
            }
            return nul;
        }

        public static string champNullToTiret(string nul)
        {
            string value = champNull(nul);
            return value.Length == 0 ? "-" : value;
        }

        public static string enleverNonChiffre(string s)
        {
            const string listevalide = "-0123456789.";
            StringBuilder ch = new StringBuilder();
            if (s == null) return string.Empty;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (listevalide.IndexOf(c) >= 0)
                {
                    ch.Append(c);
                }
            }
            return ch.ToString();
        }

        public static string enleverEspace(string s)
        {
            StringBuilder resultat = new StringBuilder();
            if (s == null) return string.Empty;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (char.IsWhiteSpace(c) || char.IsSeparator(c)) continue;
                resultat.Append(c);
            }
            return resultat.ToString();
        }

        public static string replaceChar(string s)
        {
            return s.Replace('*', '%').Replace(',', '%');
        }

        public static string replaceChar(string text, string toReplace, string substitute)
        {
            return text.Replace(toReplace, substitute);
        }

        public static string getDebutAnnee(string annee)
        {
            return "01/01/" + annee;
        }

        public static string getFinAnnee(string annee)
        {
            return "31/12/" + annee;
        }

        public static string[] getDebutFinAnnee()
        {
            string annee = getAnneeEnCours();
            return new string[] { getDebutAnnee(annee), getFinAnnee(annee) };
        }

        public static string[] split(string mot, string sep)
        {
            if (mot == null) return new string[0];
            char[] separators = sep.ToCharArray();
            List<string> result = new List<string>();
            int start = 0;
            for (int i = 0; i < mot.Length; i++)
            {
                if (Array.IndexOf(separators, mot[i]) >= 0)
                {
                    if (i > start)
                    {
                        result.Add(mot.Substring(start, i - start));
                    }
                    start = i + 1;
                }
            }
            if (start < mot.Length)
            {
                result.Add(mot.Substring(start));
            }
            return result.ToArray();
        }

        public static string[] split(string lettre, char sep)
        {
            return split(lettre, sep.ToString());
        }

        public static string[] split(string lettre, char[] sep)
        {
            return split(lettre, new string(sep));
        }

        public static string[] splitMultiple(string lettre)
        {
            return split(lettre, "/;-,");
        }

        public static string getAnnee(string daty)
        {
            string[] parts = split(daty, "/");
            return parts.Length > 2 ? parts[2] : string.Empty;
        }

        public static string getAnnee(string daty, string separateur)
        {
            string[] parts = split(daty, separateur);
            return parts.Length > 0 ? parts[parts.Length - 1] : string.Empty;
        }

        public static int getAnnee(DateTime daty)
        {
            return daty.Year;
        }

        public static int getMois(DateTime daty)
        {
            return daty.Month;
        }

        public static string getMois(string daty)
        {
            string[] parts = split(daty, "/");
            return parts.Length > 1 ? completerInt(2, parts[1]) : string.Empty;
        }

        public static string getJour(string daty)
        {
            string[] parts = split(daty, "/");
            return parts.Length > 0 ? completerInt(2, parts[0]) : string.Empty;
        }

        public static int diffJourDaty(DateTime dMaxe, DateTime dMine)
        {
            if (dMaxe.Date == dMine.Date) return 0;
            double millis = (dMaxe.Date - dMine.Date).TotalMilliseconds;
            return 1 + (int)(millis / 86400000.0);
        }

        public static int diffJourDaty2(DateTime dMaxe, DateTime dMine)
        {
            if (dMaxe.Date == dMine.Date) return 1;
            return 1 + (int)((dMaxe.Date - dMine.Date).TotalMilliseconds / 86400000.0);
        }

        public static int diffMoisDaty(DateTime dMaxe, DateTime dMine)
        {
            DateTime max = dMaxe;
            DateTime min = dMine;
            if (max < min)
            {
                DateTime temp = max;
                max = min;
                min = temp;
            }
            int diffAnnee = max.Year - min.Year;
            int result;
            if (max.Month < min.Month)
            {
                diffAnnee--;
                result = 12 - (min.Month - max.Month);
            }
            else
            {
                result = max.Month - min.Month;
            }
            return result + diffAnnee * 12;
        }

        public static int diffJourDaty(string dMax, string dMin)
        {
            DateTime? max = stringDate(dMax);
            DateTime? min = stringDate(dMin);
            if (!max.HasValue || !min.HasValue) return 0;
            return diffJourDaty(max.Value, min.Value);
        }

        public static int diffMoisDaty(string dMax, string dMin)
        {
            DateTime? max = stringDate(dMax);
            DateTime? min = stringDate(dMin);
            if (!max.HasValue || !min.HasValue) return 0;
            return diffMoisDaty(max.Value, min.Value);
        }

        public static int compareDaty(DateTime supe, DateTime infe)
        {
            DateTime sup = supe.Date;
            DateTime inf = infe.Date;
            if (sup > inf) return 1;
            if (sup < inf) return -1;
            return 0;
        }

        public static string replaceVirgule(string s)
        {
            return s == null ? null : s.Replace(',', '.');
        }

        public static string supprimerEspace(string s)
        {
            return s == null ? null : s.Trim();
        }

        public static string enleverEspaceDoubleBase(string montantBase)
        {
            if (montantBase == null) return string.Empty;
            StringBuilder montant = new StringBuilder();
            foreach (char c in montantBase)
            {
                if (c == '\u00a0') continue;
                montant.Append(c);
            }
            return montant.ToString();
        }

        public static string[] splitPeriode(string periode)
        {
            if (periode == null) return new string[0];
            return split(periode, "/-");
        }

        // ------------------------------------------------------------------
        // Conversions numériques (fidèles au Java : 0 en cas d'erreur)
        // ------------------------------------------------------------------

        public static int stringToInt(string s)
        {
            if (s == null) return 0;
            try
            {
                return (int)double.Parse(s, NumberStyles.Any, INVARIANT);
            }
            catch
            {
                return 0;
            }
        }

        public static string cryptWord(string word)
        {
            int level = Random.Shared.Next(0, 11);
            int direction = Random.Shared.Next(0, 2);
            if (level == 0) level = -5;
            return cryptWord(word, level, direction);
        }

        public static string cryptWord(string word, int level, int direction)
        {
            return cryptWord(word, level, direction == 0);
        }

        public static string cryptWord(string word, int level, bool ascending)
        {
            if (word == null) return null;

            char[] result = new char[word.Length];
            for (int index = 0; index < word.Length; index++)
            {
                int value = (int)char.GetNumericValue(word[index]);
                if (ascending)
                {
                    result[index] = value < 36 - level
                        ? forDigit(value + level)
                        : word[index];
                }
                else
                {
                    result[index] = value > level - 1
                        ? forDigit(value - level)
                        : word[index];
                }
            }
            return new string(result);
        }

        private static char forDigit(int value)
        {
            if (value >= 0 && value <= 9) return (char)('0' + value);
            if (value >= 10 && value < 36) return (char)('a' + value - 10);
            return '\0';
        }

        public static int[] stringToInt(string[] value)
        {
            int[] result = new int[value.Length];
            for (int i = 0; i < value.Length; i++)
            {
                result[i] = stringToInt(value[i]);
            }
            return result;
        }

        public static double stringToDouble(string s)
        {
            try
            {
                string ns = replaceVirgule(s);
                string nso = enleverNonChiffre(ns);
                return double.Parse(nso, NumberStyles.Any, INVARIANT);
            }
            catch
            {
                return 0.0;
            }
        }

        public static float stringToFloat(string s)
        {
            try
            {
                return float.Parse(s, NumberStyles.Any, INVARIANT);
            }
            catch
            {
                return 0.0f;
            }
        }

        public static long stringToLong(string s)
        {
            try
            {
                return long.Parse(s, NumberStyles.Any, INVARIANT);
            }
            catch
            {
                return 0L;
            }
        }

        public static int doubleToInt(string value)
        {
            try
            {
                return (int)(double.Parse(value, NumberStyles.Any, INVARIANT) + 0.5);
            }
            catch
            {
                return 0;
            }
        }

        public static string convertDebutMajuscule(string autre)
        {
            if (string.IsNullOrEmpty(autre)) return autre;
            char[] c = autre.ToCharArray();
            c[0] = char.ToUpper(c[0], INVARIANT);
            return new string(c);
        }

        public static string completerInt(int longuerChaine, int nombre)
        {
            StringBuilder zero = new StringBuilder();
            string value = nombre.ToString(INVARIANT);
            for (int i = 0; i < longuerChaine - value.Length; i++)
            {
                zero.Append('0');
            }
            return zero + value;
        }

        public static string completerInt(int longuerChaine, string nombre2)
        {
            return completerInt(longuerChaine, stringToInt(nombre2));
        }

        public static string completerIntFin(int longuerChaine, int nombre)
        {
            string value = nombre.ToString(INVARIANT);
            StringBuilder zero = new StringBuilder();
            for (int i = 0; i < longuerChaine - value.Length; i++)
            {
                zero.Append('0');
            }
            return value + zero;
        }

        public static string completerIntFin(int longuerChaine, string nombre2)
        {
            return completerIntFin(longuerChaine, stringToInt(nombre2));
        }

        public static string annulerZero(int nombre)
        {
            string value = nombre.ToString(INVARIANT);
            return value.TrimStart('0').Length == 0 ? "0" : value.TrimStart('0');
        }

        public static string formaterAr(string montant)
        {
            if (montant != null && montant.Contains("E"))
            {
                return formaterAr(double.Parse(montant, NumberStyles.Any, INVARIANT));
            }
            return formaterAr(stringToDouble(montant));
        }

        public static string formaterAr(double montant, int minimumFractionDigit)
        {
            if (montant == 0.0) return "0";
            try
            {
                string result = montant.ToString("N" + minimumFractionDigit, FRENCH);
                return result.Replace('\u202f', ' ').Replace('\u00a0', ' ');
            }
            catch
            {
                return null;
            }
        }

        public static string formaterAr(double montant)
        {
            if (montant == 0.0) return "0";
            try
            {
                string result = montant.ToString("N10", FRENCH).TrimEnd('0').TrimEnd(FRENCH.NumberFormat.NumberDecimalSeparator[0]);
                return result.Replace('\u202f', ' ').Replace('\u00a0', ' ');
            }
            catch
            {
                return null;
            }
        }

        public static string formaterAr(long montant)
        {
            return formaterAr(montant.ToString(INVARIANT));
        }

        public static string formaterSansVirgule(double montant)
        {
            if (montant == 0.0) return "0";
            return montant.ToString("N0", FRENCH).Replace('\u202f', ' ').Replace('\u00a0', ' ');
        }

        public static string doubleWithoutExponential(double val)
        {
            string vals = val.ToString("0.00", INVARIANT);
            string[] temp = vals.Split(',');
            if (temp.Length > 1 && temp[1] == "00")
            {
                vals = temp[0];
            }
            else if (temp.Length > 1 && temp[1].EndsWith("0"))
            {
                vals = temp[0] + "," + temp[1].Substring(0, 1);
            }
            return replaceChar(vals, ",", ".".ToString());
        }

        public static string doubleWithoutExponential(double val, int decimals)
        {
            return val.ToString("F" + decimals, INVARIANT);
        }

        public static string enleverExponentielleDouble(double montant)
        {
            return montant.ToString("0", INVARIANT);
        }

        public static double arrondir(double a, int apr)
        {
            try
            {
                return Math.Round(a, apr, MidpointRounding.AwayFromZero);
            }
            catch
            {
                return 1.0;
            }
        }

        public static string arrondirValeur(string valeur)
        {
            if (valeur == null || valeur.Length == 0 || valeur.Equals("-", StringComparison.OrdinalIgnoreCase))
            {
                return valeur;
            }
            if (valeur.Contains("<BR>"))
            {
                string[] parties = Regex.Split(valeur, "<BR>");
                string resultat = string.Empty;
                for (int i = 0; i < parties.Length; i++)
                {
                    if (i > 0) resultat += "<BR>";
                    resultat += arrondirValeurSimple(parties[i]);
                }
                return resultat;
            }
            return arrondirValeurSimple(valeur);
        }

        private static string arrondirValeurSimple(string valeur)
        {
            if (valeur == null || valeur.Length == 0 || valeur.Equals("-", StringComparison.OrdinalIgnoreCase))
            {
                return valeur;
            }
            double valeurDouble = stringToDouble(valeur);
            string valeurNettoyee = replaceVirgule(enleverEspaceDoubleBase(valeur.Trim()));
            string valeurNettoyee2 = Regex.Replace(valeurNettoyee, "\\s+", string.Empty);
            if (valeurDouble == 0.0)
            {
                double test;
                if (double.TryParse(valeurNettoyee2, NumberStyles.Any, INVARIANT, out test) && test == 0.0)
                {
                    return formaterAr(0.0);
                }
                if (!double.TryParse(valeurNettoyee2, NumberStyles.Any, INVARIANT, out test))
                {
                    return valeur;
                }
            }
            long valeurArrondie = (long)Math.Round(valeurDouble, MidpointRounding.AwayFromZero);
            return formaterAr((double)valeurArrondie);
        }

        public static double truncateDouble(double number, int numDigits)
        {
            string arg = number.ToString(INVARIANT);
            int idx = arg.IndexOf('.');
            if (idx != -1 && arg.Length > idx + numDigits)
            {
                arg = arg.Substring(0, idx + numDigits + 1);
                return double.Parse(arg, INVARIANT);
            }
            return number;
        }

        public static double arrondiInf(double k)
        {
            return Math.Floor(k);
        }

        public static int arrondiSupEntier(double k)
        {
            return (int)Math.Ceiling(k);
        }

        public static string separateurMillier(string valeur)
        {
            return separateurMillier(' ', valeur);
        }

        public static string separateurMillier(char separateur, string valeur)
        {
            if (string.IsNullOrEmpty(valeur)) return valeur;
            double number;
            if (!double.TryParse(valeur.Replace(',', '.'), NumberStyles.Any, INVARIANT, out number))
            {
                return valeur;
            }
            string result = number.ToString("N0", INVARIANT).Replace(',', separateur);
            return result;
        }

        public static string separerEnMillier(string nombre)
        {
            return separateurMillier(' ', nombre);
        }

        // ------------------------------------------------------------------
        // Conversions dates <-> chaînes
        // ------------------------------------------------------------------

        public static DateTime? string_date(string patterne, string daty)
        {
            if (string.IsNullOrEmpty(daty)) return null;
            try
            {
                string annee = getAnnee(daty);
                int anneecours = getAneeEnCours();
                int siecl = anneecours / 100;
                if (annee.Length == 2)
                {
                    annee = siecl + annee;
                }
                string normalized = getJour(daty) + "/" + getMois(daty) + "/" + annee;
                DateTime parsed;
                if (DateTime.TryParseExact(normalized, "dd/MM/yyyy", INVARIANT, DateTimeStyles.None, out parsed))
                {
                    return parsed;
                }
                if (DateTime.TryParseExact(normalized, patterne, INVARIANT, DateTimeStyles.None, out parsed))
                {
                    return parsed;
                }
                return dateDuJourSql();
            }
            catch
            {
                return dateDuJourSql();
            }
        }

        public static DateTime? stringToDate(string pattern, string daty)
        {
            try
            {
                DateTime parsed;
                if (DateTime.TryParseExact(daty, pattern, INVARIANT, DateTimeStyles.None, out parsed))
                {
                    return parsed;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public static DateTime? stringDate(string daty)
        {
            if (string.IsNullOrEmpty(daty)) return null;
            DateTime parsed;
            if (DateTime.TryParseExact(daty, "dd/MM/yyyy", INVARIANT, DateTimeStyles.None, out parsed))
            {
                return parsed;
            }
            // Tolérance supplémentaire : formats fréquents en base / JSON.
            if (DateTime.TryParse(daty, INVARIANT, DateTimeStyles.None, out parsed))
            {
                return parsed;
            }
            Console.WriteLine("Error stringDate : unparseable date " + daty);
            return null;
        }

        public static DateTime? stringDate(string daty, string format)
        {
            try
            {
                DateTime parsed;
                return DateTime.TryParseExact(daty, format, INVARIANT, DateTimeStyles.None, out parsed) ? parsed : (DateTime?)null;
            }
            catch
            {
                return null;
            }
        }

        public static DateTime? stringToSqlDate(string pattern, string daty)
        {
            return stringDate(daty, pattern);
        }

        /// <summary>Portage de Utilitaire.transformer(Date, String).</summary>
        public static DateTime transformer(DateTime? d, string time)
        {
            if (d == null)
            {
                throw new Exception("Date null");
            }
            string dateTimeString = d.Value.ToString("yyyy-MM-dd", INVARIANT) + " " + time;
            DateTime dt;
            if (!DateTime.TryParseExact(dateTimeString, "yyyy-MM-dd HH:mm", INVARIANT, DateTimeStyles.None, out dt))
            {
                throw new Exception("Unparseable date: " + dateTimeString);
            }
            return dt;
        }

        /// <summary>Portage de Utilitaire.differenceEnMinutes(Date, String, Date, String).</summary>
        public static double differenceEnMinutes(DateTime? d1, string time1, DateTime? d2, string time2)
        {
            DateTime ts1 = transformer(d1, time1);
            DateTime ts2 = transformer(d2, time2);
            long diff = (ts2 - ts1).Ticks; // Java : millisecondes
            // Java effectue une division entière long/long : on conserve ce comportement.
            return (double)(diff / TimeSpan.TicksPerMinute);
        }

        public static string formatterDaty(string daty)
        {
            if (daty == null || daty.Equals("null", StringComparison.OrdinalIgnoreCase) || daty.Length == 0)
            {
                return string.Empty;
            }
            string[] parts = daty.Replace("T", " ").Split(' ');
            string dateOrigin = parts[0];
            if (dateOrigin.Length < 10)
            {
                return string.Empty;
            }
            string valiny = dateOrigin.Substring(8, 2) + "/" + dateOrigin.Substring(5, 2) + "/" + dateOrigin.Substring(0, 4);
            if (parts.Length > 1)
            {
                string dateSupll = parts[1];
                if (!string.IsNullOrEmpty(dateSupll) && dateSupll.Length >= 8)
                {
                    valiny = valiny + " " + dateSupll.Substring(0, 2) + ":" + dateSupll.Substring(3, 2) + ":" + dateSupll.Substring(6, 2);
                }
            }
            return valiny;
        }

        public static string formatterDaty(DateTime? daty)
        {
            if (!daty.HasValue) return string.Empty;
            DateTime d = daty.Value;
            return completerInt(2, d.Day) + "/" + completerInt(2, d.Month) + "/" + completerInt(4, d.Year);
        }

        public static string formatterDatySql(DateTime? daty)
        {
            if (!daty.HasValue) return string.Empty;
            return daty.Value.ToString("yyyy-MM-dd", INVARIANT);
        }

        public static string formatterDatyPerso(DateTime date, string pattern, CultureInfo locale)
        {
            return date.ToString(pattern, locale ?? INVARIANT);
        }

        public static string datetostring(DateTime? d)
        {
            return formatterDaty(d);
        }

        public static string format(DateTime? date)
        {
            return formatterDaty(date);
        }

        public static string dateCheck(string date1)
        {
            return string.IsNullOrEmpty(date1) || date1.Trim().Length == 0 ? dateDuJour() : date1;
        }

        public static string getDateSansSeparateur(string daty)
        {
            return getJour(daty) + getMois(daty) + getAnnee(daty);
        }

        public static string getDateEnLettre(string daty)
        {
            string jour = getJour(daty);
            jour = ChiffreLettre.convertIntToString(stringToInt(jour)).ToUpperInvariant();
            string mois = nbToMois(stringToInt(getMois(daty))).ToUpperInvariant();
            string annee = getAnnee(daty);
            return jour + " " + mois + " " + annee;
        }

        public static string dateEnFrancais(DateTime? date)
        {
            if (!date.HasValue) return string.Empty;
            return date.Value.ToString("dddd d MMMM yyyy", FRENCH);
        }

        public static int calculeAge(DateTime naissance)
        {
            int age = getAneeEnCours() - naissance.Year;
            DateTime temp = new DateTime(getAneeEnCours(), naissance.Month, Math.Min(naissance.Day, DateTime.DaysInMonth(getAneeEnCours(), naissance.Month)));
            if (DateTime.Today < temp)
            {
                age--;
            }
            return age;
        }

        public static int calculeAge(string date)
        {
            DateTime? d = stringDate(date);
            return d.HasValue ? calculeAge(d.Value) : 0;
        }

        public static int calculeAge(DateTime naissance, DateTime parrapport)
        {
            int age = parrapport.Year - naissance.Year;
            if (parrapport < new DateTime(parrapport.Year, naissance.Month, Math.Min(naissance.Day, DateTime.DaysInMonth(parrapport.Year, naissance.Month))))
            {
                age--;
            }
            return age;
        }

        public static int calculeAgeDate(DateTime naissance, DateTime dateRepere)
        {
            return calculeAge(naissance, dateRepere);
        }

        public static string nbToMois(int nombre)
        {
            switch (nombre)
            {
                case 1: return "janvier";
                case 2: return "fevrier";
                case 3: return "mars";
                case 4: return "avril";
                case 5: return "mai";
                case 6: return "juin";
                case 7: return "juillet";
                case 8: return "ao&ucirc;t";
                case 9: return "septembre";
                case 10: return "octobre";
                case 11: return "novembre";
                case 12: return "decembre";
                default: return null;
            }
        }

        public static DateTime? ajoutJourDate(DateTime? aDate, int nbDay)
        {
            if (!aDate.HasValue) return null;
            return aDate.Value.Date.AddDays(nbDay);
        }

        public static DateTime? ajoutMoisDate(DateTime? aDate, int nbMois)
        {
            if (!aDate.HasValue) return null;
            return addMonth(aDate.Value, nbMois);
        }

        public static DateTime? ajoutJourDate(string daty, int jour)
        {
            DateTime? d = stringDate(daty);
            return ajoutJourDate(d, jour);
        }

        public static string ajoutJourDateString(DateTime? aDatee, int nbDay)
        {
            if (!aDatee.HasValue) return null;
            DateTime d = aDatee.Value.Date.AddDays(nbDay);
            return completerInt(2, d.Day) + "/" + completerInt(2, d.Month) + "/" + completerInt(4, d.Year);
        }

        public static string ajoutMoisDateString(DateTime? aDatee, int nbMois)
        {
            if (!aDatee.HasValue) return null;
            DateTime d = addMonth(aDatee.Value, nbMois);
            return completerInt(2, d.Day) + "/" + completerInt(2, d.Month) + "/" + completerInt(4, d.Year);
        }

        public static DateTime? ajoutHeureDate(DateTime? date, int nbheures)
        {
            return date.HasValue ? date.Value.AddHours(nbheures) : (DateTime?)null;
        }

        public static string ajouterDate(string date, int second)
        {
            DateTime? d = stringDate(date);
            if (!d.HasValue) return null;
            return formatterDaty(d.Value.AddSeconds(second));
        }

        public static DateTime? ajouterDate(DateTime? date, int second)
        {
            return date.HasValue ? date.Value.AddSeconds(second) : (DateTime?)null;
        }

        public static bool testFinDuMois(DateTime aDatee)
        {
            return aDatee.Day == DateTime.DaysInMonth(aDatee.Year, aDatee.Month);
        }

        public static DateTime addDay(DateTime date, int amount)
        {
            return date.AddDays(amount);
        }

        public static DateTime addMonth(DateTime date, int amount)
        {
            return date.AddMonths(amount);
        }

        public static DateTime addWeek(DateTime date, int amount)
        {
            return date.AddDays(amount * 7);
        }

        public static DateTime addType(DateTime date, string type, int amount)
        {
            switch ((type ?? string.Empty).ToLowerInvariant())
            {
                case "day": return addDay(date, amount);
                case "month": return addMonth(date, amount);
                case "week": return addWeek(date, amount);
                case "year": return date.AddYears(amount);
                default: return date.AddDays(amount);
            }
        }

        public static DateTime getDebutMois()
        {
            DateTime now = DateTime.Today;
            return new DateTime(now.Year, now.Month, 1);
        }

        public static string getDebutMoisString()
        {
            return formatterDaty(getDebutMois());
        }

        public static DateTime getFinMois()
        {
            DateTime now = DateTime.Today;
            return new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
        }

        public static string getFinMoisString()
        {
            return formatterDaty(getFinMois());
        }

        public static DateTime? lastDayOfMonth(DateTime? daty)
        {
            if (!daty.HasValue) return null;
            return new DateTime(daty.Value.Year, daty.Value.Month, DateTime.DaysInMonth(daty.Value.Year, daty.Value.Month));
        }

        public static DateTime? getDebutDuMoisByMoisAnnee(int mois, int annee)
        {
            if (mois < 1 || mois > 12) return null;
            return new DateTime(annee, mois, 1);
        }

        public static DateTime? getFinDuMoisByMoisAnnee(int mois, int annee)
        {
            if (mois < 1 || mois > 12) return null;
            return new DateTime(annee, mois, DateTime.DaysInMonth(annee, mois));
        }

        public static DateTime? getFinDuMoisByMoisAnnee(string mois, string annee)
        {
            return getFinDuMoisByMoisAnnee(stringToInt(mois), stringToInt(annee));
        }

        public static int getNombreJourMois(string mois, string an)
        {
            int m = stringToInt(mois);
            int y = stringToInt(an);
            return m >= 1 && m <= 12 ? DateTime.DaysInMonth(y, m) : 0;
        }

        public static int getNombreJourMois(string daty)
        {
            return getNombreJourMois(getMois(daty), getAnnee(daty));
        }

        public static string[] getBorneDatyMoisAnnee(string mois, string an)
        {
            return new string[]
            {
                "01/" + completerInt(2, stringToInt(mois)) + "/" + an,
                completerInt(2, getNombreJourMois(mois, an)) + "/" + completerInt(2, stringToInt(mois)) + "/" + an
            };
        }

        public static int getTrimestreByMois(int mois)
        {
            return (mois + 2) / 3;
        }

        public static DateTime? dateMax(DateTime? d1, DateTime? d2)
        {
            if (!d1.HasValue) return d2;
            if (!d2.HasValue) return d1;
            return d1.Value >= d2.Value ? d1 : d2;
        }

        public static DateTime? dateMin(DateTime? d1, DateTime? d2)
        {
            if (!d1.HasValue) return d2;
            if (!d2.HasValue) return d1;
            return d1.Value <= d2.Value ? d1 : d2;
        }

        public static string dateMax(string d1, string d2)
        {
            DateTime? a = stringDate(d1);
            DateTime? b = stringDate(d2);
            return formatterDaty(dateMax(a, b));
        }

        public static string dateMin(string d1, string d2)
        {
            DateTime? a = stringDate(d1);
            DateTime? b = stringDate(d2);
            return formatterDaty(dateMin(a, b));
        }

        public static bool testMemeMois(DateTime d1, DateTime d2)
        {
            return d1.Year == d2.Year && d1.Month == d2.Month;
        }

        public static bool isValidDate(string input, string format)
        {
            DateTime parsed;
            return DateTime.TryParseExact(input, format, INVARIANT, DateTimeStyles.None, out parsed);
        }

        public static DateTime? getDateAvant(DateTime? d, int ajout)
        {
            return d.HasValue ? d.Value.AddDays(-ajout) : (DateTime?)null;
        }

        public static DateTime? lastDayOfMonth(DateTime daty)
        {
            return new DateTime(daty.Year, daty.Month, DateTime.DaysInMonth(daty.Year, daty.Month));
        }

        public static DateTime[] convertIntervaleToListDate(DateTime dmin, DateTime dmax)
        {
            List<DateTime> dates = new List<DateTime>();
            for (DateTime d = dmin.Date; d <= dmax.Date; d = d.AddDays(1))
            {
                dates.Add(d);
            }
            return dates.ToArray();
        }

        public static int getDiffYears(DateTime first, DateTime last)
        {
            int years = last.Year - first.Year;
            if (last < first.AddYears(years)) years--;
            return years;
        }

        public static int getDiffMoisPrecis(DateTime dateMax, DateTime dateMin) 
        {
            int months = (dateMax.Year - dateMin.Year) * 12 + dateMax.Month - dateMin.Month;
            if (dateMax.Day < dateMin.Day) months--;
            return months;
        }

        public static int getWeekOfMonthFromDate(DateTime date)
        {
            DateTime first = new DateTime(date.Year, date.Month, 1);
            int firstDay = dayOfDate(first); // 1 = dimanche
            int offset = firstDay == 1 ? 0 : 7 - (firstDay - 1);
            return ((date.Day + offset - 1) / 7) + 1;
        }

        public static string getPeriode(DateTime daty)
        {
            return daty.Year + "-" + completerInt(2, daty.Month);
        }

        public static int getMoisPeriode(string periode)
        {
            string[] parts = split(periode, "/-");
            return parts.Length > 1 ? stringToInt(parts[1]) : 0;
        }

        public static string getAnneePeriode(string periode)
        {
            string[] parts = split(periode, "/-");
            return parts.Length > 0 ? parts[0] : string.Empty;
        }

        public static string[] getMoisPeriode2(string periode)
        {
            string[] parts = split(periode, "/-");
            return parts.Length > 1 ? new string[] { parts[0], parts[1] } : new string[0];
        }

        public static int ajoutMoisPeriode(int periode, int diff)
        {
            int annee = periode / 100;
            int mois = periode % 100;
            DateTime d = new DateTime(annee, mois, 1).AddMonths(diff);
            return d.Year * 100 + d.Month;
        }

        public static string ajoutMoisPeriode(string periode, int diff)
        {
            string[] parts = split(periode, "/-");
            if (parts.Length < 2) return periode;
            DateTime d = new DateTime(stringToInt(parts[0]), stringToInt(parts[1]), 1).AddMonths(diff);
            return d.Year + "-" + completerInt(2, d.Month);
        }

        public static string getParametreAnnee()
        {
            return getAnneeEnCours();
        }

        public static int getMillenismeAnnee(string annee)
        {
            return stringToInt(annee) / 1000 * 1000;
        }

        // ------------------------------------------------------------------
        // Heures
        // ------------------------------------------------------------------

        public static string testHeureValide(string heure)
        {
            if (heure.Contains(":")) return transformeHeure(heure);
            if (heure.Contains("H"))
            {
                string replace = heure.Replace('H', ':');
                if (replace.Contains("M")) replace = replace.Replace("M", string.Empty);
                return transformeHeure(replace);
            }
            if (heure.Contains("h"))
            {
                string replace = heure.Replace('h', ':');
                if (replace.Contains("m")) replace = replace.Replace("m", string.Empty);
                return transformeHeure(replace);
            }
            throw new Exception("Heure non valide.");
        }

        public static bool testHeureValideBool(string heure)
        {
            try
            {
                testHeureValide(heure);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string testHeureValide2(string heure)
        {
            return testHeureValide(heure);
        }

        public static string transformeHeure(string heure)
        {
            string[] str = heure.Split(':');
            if (str == null || str.Length < 2)
            {
                throw new Exception("Heure non valide.");
            }
            int hr;
            int min;
            if (!int.TryParse(str[0], out hr) || !int.TryParse(str[1], out min))
            {
                throw new Exception("Heure non valide.");
            }
            if (hr >= 24 || hr < 0 || min < 0 || min >= 60)
            {
                throw new Exception("Heure non valide.");
            }
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i].Length < 2) str[i] = "0" + str[i];
            }
            return str[0] + ":" + str[1];
        }

        public static string checkHeureFormat(string heure)
        {
            string heureValide = heure;
            if (!string.IsNullOrEmpty(heure) && heure.Trim().Length > 0)
            {
                string[] timeSplit = heure.Split(':');
                if (timeSplit.Length < 2)
                {
                    throw new Exception("Heure non valide.");
                }
                if (timeSplit.Length > 2)
                {
                    // validation déjà assurée par transformeHeure
                }
                else
                {
                    if (!heure.EndsWith(":")) heureValide += ":";
                    heureValide += "00";
                }
                transformeHeure(heureValide);
            }
            return heureValide;
        }

        public static int comparerHeure(string heureDebut, string heureFin)
        {
            testHeureValide(heureDebut);
            testHeureValide(heureFin);
            string[] HMDebut = heureDebut.Split(':');
            string[] HMFin = heureFin.Split(':');
            int h1 = stringToInt(HMDebut[0]) * 3600 + 60 * stringToInt(HMDebut[1]);
            int h2 = stringToInt(HMFin[0]) * 3600 + 60 * stringToInt(HMFin[1]);
            if (HMDebut.Length > 2) h1 += stringToInt(HMDebut[2]);
            if (HMFin.Length > 2) h2 += stringToInt(HMFin[2]);
            if (h1 < h2) return 1;
            if (h2 < h1) return -1;
            return 0;
        }

        public static bool validerHeureMinute(string timeString)
        {
            if (timeString == null || timeString.Length != 5) return false;
            if (!timeString.Substring(2, 1).Equals(":")) return false;
            int hour = stringToInt(timeString.Substring(0, 2));
            int minute = stringToInt(timeString.Substring(3, 2));
            return hour >= 0 && hour < 24 && minute >= 0 && minute < 60;
        }

        public static string getHeureLettre(string heure)
        {
            string[] heuresplit = heure.Split(':');
            string h = stringToInt(heuresplit[0]).ToString(INVARIANT);
            if (heuresplit[0] == "00" || heuresplit[0] == "01")
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(stringToInt(heuresplit[0])).ToUpperInvariant() + "E HEURE ";
            }
            else if (heuresplit[0] == "21")
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(stringToInt(heuresplit[0])).ToUpperInvariant() + "E HEURES ";
            }
            else
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(stringToInt(heuresplit[0])).ToUpperInvariant() + " HEURES ";
            }
            if (heuresplit.Length < 2 || heuresplit[1] == "00")
            {
                heuresplit = new string[] { heuresplit[0], string.Empty };
            }
            else if (heuresplit[1] == "01")
            {
                heuresplit[1] = "ET " + ChiffreLettre.convertIntToString(stringToInt(heuresplit[1])).ToUpperInvariant() + "E MINUTE";
            }
            else
            {
                heuresplit[1] = "ET " + ChiffreLettre.convertIntToString(stringToInt(heuresplit[1])).ToUpperInvariant() + " MINUTES";
            }
            return heuresplit[0] + heuresplit[1];
        }

        public static bool estTelephoneValide(string phone)
        {
            if (phone == null) return false;
            string[] telephones = phone.Split(';');
            foreach (string s in telephones)
            {
                if (!(s.StartsWith("0") && estNumerique(s.Trim()) && s.Length >= 9))
                {
                    return false;
                }
            }
            return true;
        }

        public static string strCheck(string str)
        {
            return str == null ? string.Empty : str.Trim();
        }

        // ------------------------------------------------------------------
        // Chaînes / tableaux / divers
        // ------------------------------------------------------------------

        public static string tabToString(string[] s, string quote, string virgule)
        {
            if (s == null || s.Length == 0) return string.Empty;
            StringBuilder result = new StringBuilder();
            result.Append(quote).Append(s[0]).Append(quote);
            for (int i = 1; i < s.Length; i++)
            {
                result.Append(virgule).Append(quote).Append(s[i]).Append(quote);
            }
            return result.ToString();
        }

        public static string tabToString(ClassMAPTable[] s, string attr, string quote, string virg)
        {
            if (s == null) return string.Empty;
            string[] values = new string[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                values[i] = s[i].getValInsert(attr);
            }
            return tabToString(values, quote, virg);
        }

        public static string stringToTab(string[] s, string quote, string virgule)
        {
            return tabToString(s, quote, virgule);
        }

        public static string[] stringToTab(string text, string separateur)
        {
            if (text == null) return new string[0];
            return split(text.Trim(), separateur[0]);
        }

        public static bool estIlDedans(string test, string[] c)
        {
            if (c == null) return false;
            foreach (string s in c)
            {
                if (s != null && s.Equals(test, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public static bool estIlDedans(char[] liste, char car)
        {
            foreach (char c in liste)
            {
                if (c == car) return true;
            }
            return false;
        }

        public static int getRang(char[] liste, char c)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                if (liste[i] == c) return i;
            }
            return -1;
        }

        public static int compterCar(string lettre, char c)
        {
            int count = 0;
            if (lettre == null) return 0;
            foreach (char x in lettre)
            {
                if (x == c) count++;
            }
            return count;
        }

        public static string getDebutmot(string mot)
        {
            return getDebutmot(mot, 1);
        }

        public static string getDebutmot(string mot, int nombre)
        {
            if (string.IsNullOrEmpty(mot)) return mot;
            return mot.Length <= nombre ? mot : mot.Substring(0, nombre);
        }

        public static string getDebutMots(string mot)
        {
            if (string.IsNullOrEmpty(mot)) return mot;
            string[] words = mot.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = getDebutmot(words[i]);
            }
            return string.Join(" ", words);
        }

        public static string remplaceMot(string valeur, string mot1, string mot2)
        {
            return valeur == null ? null : valeur.Replace(mot1, mot2);
        }

        public static string remplacerNull(string valNull)
        {
            return valNull == null ? string.Empty : valNull;
        }

        public static string[] remplacerNullParBlanc(string[] val, string remplacant)
        {
            if (val == null) return null;
            for (int i = 0; i < val.Length; i++)
            {
                if (val[i] == null) val[i] = remplacant;
            }
            return val;
        }

        public static string remplacerUnderscore(string mot)
        {
            return mot == null ? null : mot.Replace('_', ' ');
        }

        public static string[] enleverNulouVide(string[] array)
        {
            if (array == null) return null;
            List<string> result = new List<string>();
            foreach (string s in array)
            {
                if (!string.IsNullOrEmpty(s)) result.Add(s);
            }
            return result.ToArray();
        }

        public static bool possedeDoublon(string[] input)
        {
            if (input == null) return false;
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string s in input)
            {
                if (!seen.Add(s)) return true;
            }
            return false;
        }

        public static bool estNumerique(string lettreChiffre)
        {
            if (string.IsNullOrEmpty(lettreChiffre)) return false;
            foreach (char c in lettreChiffre)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        public static bool isNumeric(string strNum)
        {
            if (strNum == null) return false;
            double d;
            return double.TryParse(strNum, NumberStyles.Any, INVARIANT, out d);
        }

        public static bool isNumber(string requested)
        {
            return isNumeric(requested);
        }

        public static bool isDouble(string arg)
        {
            return isNumeric(arg);
        }

        public static bool checkNumber(string requested)
        {
            return isNumeric(requested);
        }

        public static string verifNumerique(string s)
        {
            return estNumerique(s) ? s : "0";
        }

        public static string escapeSQLString(string s)
        {
            return s == null ? null : s.Replace("'", "''");
        }

        public static string escapeHtml(string value)
        {
            return value == null ? null : value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        public static string escapeXml(string s)
        {
            return escapeHtml(s);
        }

        public static string cleanXmlValue(string s)
        {
            return s == null ? string.Empty : Regex.Replace(s, "[\\x00-\\x08\\x0B\\x0C\\x0E-\\x1F]", string.Empty);
        }

        public static string cleanCsv(string s)
        {
            return s == null ? string.Empty : s.Replace("\"", "\"\"");
        }

        public static string getExtensionFichier(string nomfichier)
        {
            if (string.IsNullOrEmpty(nomfichier)) return string.Empty;
            int index = nomfichier.LastIndexOf('.');
            return index >= 0 ? nomfichier.Substring(index + 1) : string.Empty;
        }

        public static string[] getMailcc()
        {
            return getMailcc(null);
        }

        public static string[] getMailcc(DbConnection c)
        {
            string value = UtilDB.properties.GetProperty("apj.mail.cc", string.Empty);
            return string.IsNullOrEmpty(value) ? new string[0] : split(value, ";,");
        }

        public static string convertJour8hEnJourHeureMinute(double jour)
        {
            double totalHours = jour * 8.0;
            int hours = (int)Math.Floor(totalHours);
            int minutes = (int)Math.Round((totalHours - hours) * 60);
            return hours + "h" + completerInt(2, minutes);
        }

        public static double convertirM3enLitre(string q)
        {
            return stringToDouble(q) * 1000.0;
        }

        public static double modifPack(double quantiteparpack, double quantite)
        {
            if (quantiteparpack == 0) return 0;
            return Math.Ceiling(quantite / quantiteparpack);
        }

        public static double extraireChiffres(string str)
        {
            string numeric = enleverNonChiffre(str);
            return stringToDouble(numeric);
        }

        public static double parseNombreFrancais(string valeur)
        {
            if (valeur == null) return 0.0;
            string cleaned = valeur.Replace(" ", string.Empty).Replace(".", string.Empty).Replace(',', '.');
            double result;
            return double.TryParse(cleaned, NumberStyles.Any, INVARIANT, out result) ? result : 0.0;
        }

        public static double getMaxListeDouble(double[] liste)
        {
            if (liste == null || liste.Length == 0) return 0.0;
            double max = liste[0];
            for (int i = 1; i < liste.Length; i++)
            {
                if (liste[i] > max) max = liste[i];
            }
            return max;
        }

        public static double calculSomme(string[] val)
        {
            double sum = 0.0;
            foreach (string s in val)
            {
                sum += stringToDouble(s);
            }
            return sum;
        }

        public static double calculSomme(double[] val)
        {
            double sum = 0.0;
            foreach (double d in val)
            {
                sum += d;
            }
            return sum;
        }

        public static string getValPourcentage(string valeur)
        {
            return valeur == null ? null : valeur.Replace("%", string.Empty);
        }

        public static string remplacePourcentage(string valeur)
        {
            return valeur == null ? null : valeur.Replace("%", string.Empty) + "%";
        }

        public static string incrementLettre(char[] lettreInit)
        {
            if (lettreInit == null || lettreInit.Length == 0) return string.Empty;
            char[] copy = (char[])lettreInit.Clone();
            int i = copy.Length - 1;
            while (i >= 0)
            {
                if (copy[i] < 'Z')
                {
                    copy[i]++;
                    break;
                }
                copy[i] = 'A';
                i--;
            }
            return new string(copy);
        }

        public static string incrementLastNumber(string id)
        {
            if (string.IsNullOrEmpty(id)) return id;
            int i = id.Length - 1;
            while (i >= 0 && char.IsDigit(id[i])) i--;
            string prefix = id.Substring(0, i + 1);
            string number = id.Substring(i + 1);
            if (number.Length == 0) return id;
            long n = long.Parse(number, INVARIANT) + 1;
            return prefix + n.ToString(INVARIANT).PadLeft(number.Length, '0');
        }

        public static string TraitementMots(string mots)
        {
            return mots == null ? null : mots.Trim();
        }

        public static string TraitementMotsVerticale(string mots)
        {
            return mots == null ? null : string.Join("\n", mots.Split(' '));
        }

        public static string getAWhereIn(string[] val, string column)
        {
            if (val == null || val.Length == 0) return " " + column + " in (null) ";
            return " " + column + " in (" + tabToString(val, "'", ",") + ") ";
        }

        public static string getAWhereIn(ClassMAPTable[] val, string column, string attributDansVal)
        {
            if (val == null || val.Length == 0) return " " + column + " in (null) ";
            string[] values = new string[val.Length];
            for (int i = 0; i < val.Length; i++)
            {
                values[i] = val[i].getValInsert(attributDansVal);
            }
            return getAWhereIn(values, column);
        }

        public static string[] getvalCol(string nomTable, string col)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand cs = c.CreateCommand())
                {
                    cs.CommandText = "select distinct(" + col + ") from " + nomTable;
                    using (DbDataReader rs = cs.ExecuteReader())
                    {
                        List<string> v = new List<string>();
                        while (rs.Read())
                        {
                            v.Add(rs.IsDBNull(0) ? null : rs.GetString(0));
                        }
                        return v.ToArray();
                    }
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return null;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string getRequest(string temp)
        {
            return temp;
        }

        public static string getValeurNonNull(string temp)
        {
            return temp ?? string.Empty;
        }

        public static string splitClassName(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return arg;
            int index = arg.LastIndexOf('.');
            return index >= 0 ? arg.Substring(index + 1) : arg;
        }

        public static string replaceDateApresWhere(ClassMAPTable arg)
        {
            return string.Empty;
        }

        // ------------------------------------------------------------------
        // Accès base (séquences, max, comptages route)
        // ------------------------------------------------------------------

        public static int getMaxSeq(string nomProcedure, DbConnection c)
        {
            if (c == null)
            {
                throw new ArgumentNullException(nameof(c));
            }
            string driver = UtilDB.properties.GetProperty("apj.connection.driver");
            string query;
            if (driver == null || driver.Contains("oracle"))
            {
                query = "select " + nomProcedure + " from dual";
            }
            else if (driver.Contains("postgresql"))
            {
                query = "select " + nomProcedure + "()";
            }
            else
            {
                query = "select " + nomProcedure + "()";
            }

            using (DbCommand command = UtilDB.CreateCommand(c))
            {
                command.CommandText = query;
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
            }
        }

        public static int getMaxSeq(string nomProcedure)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return getMaxSeq(nomProcedure, c);
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int getMaxSeqDirecte(string ns, DbConnection c)
        {
            using (DbCommand command = c.CreateCommand())
            {
                command.CommandText = "select " + ns + ".nextval";
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
            }
        }

        public static int getMaxNum(string nomTable, string nomColonne, string where)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return getMaxNum(nomTable, nomColonne, where, c);
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int getMaxNum(string nomTable, string nomColonne, string where, DbConnection c)
        {
            using (DbCommand command = c.CreateCommand())
            {
                command.CommandText = "select max(" + nomColonne + ") from " + nomTable + " where " + where;
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
            }
        }

        public static int getMaxNum(string nomTable, string nomColonne)
        {
            return getMaxNum(nomTable, nomColonne, "1=1");
        }

        public static string getMaxColonne(string nomTable, string nomColonne, string nomCritere, string attributCritere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "select max(" + nomColonne + ") from " + nomTable + " where " + nomCritere + "='" + attributCritere + "'";
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? string.Empty : Convert.ToString(result, INVARIANT);
                }
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string getMaxColonneMultiCritere(string nomTable, string nomColonne, string whereCritereContact)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "select max(" + nomColonne + ") from " + nomTable + " where " + whereCritereContact;
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? string.Empty : Convert.ToString(result, INVARIANT);
                }
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int getSommeColonneMultiCritere(string nomTable, string nomColonne, string whereCritereContact)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "select sum(" + nomColonne + ") from " + nomTable + " where " + whereCritereContact;
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
                }
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int getNbTuple(string nomTable)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "select count(*) from " + nomTable;
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
                }
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int getNbEliminatoire(string nomTable, string critere, string apwhere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "select count(*) from " + nomTable + " where " + critere + " " + (apwhere ?? string.Empty);
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result, INVARIANT);
                }
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string updateColonne(string nomTable, string nomColonne, string critere, string val, string valCritere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand command = c.CreateCommand())
                {
                    command.CommandText = "update " + nomTable + " set " + nomColonne + "='" + val + "' where " + critere + "='" + valCritere + "'";
                    return command.ExecuteNonQuery().ToString(INVARIANT);
                }
            }
            catch
            {
                return "0";
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string makePK(int longPK, string indPk, string nomProcedureSequence)
        {
            int maxSeq = getMaxSeq(nomProcedureSequence);
            return indPk + completerInt(longPK, maxSeq);
        }

        public static int getMaxColonneFactFin(string daty)
        {
            return 0;
        }

        public static int getNumeroPage(int indice, int n)
        {
            return n == 0 ? 0 : indice / n + 1;
        }

        public static int genererNouveauNumero(int indice, int n)
        {
            return indice + n;
        }

        public static int calculNbPage(double tailleObjet)
        {
            return calculNbPage(tailleObjet, 10);
        }

        public static int calculNbPage(double tailleObjet, int nbParPage)
        {
            if (nbParPage == 0) return 0;
            return (int)Math.Ceiling(tailleObjet / nbParPage);
        }

        public static int calculNbPage(object[] list)
        {
            return list == null ? 0 : calculNbPage(list.Length);
        }

        public static int calculInitial(int i, int pageSize)
        {
            return pageSize == 0 ? 0 : (i - 1) * pageSize;
        }

        public static int[] getBornePage(int page, object[] list)
        {
            int pageSize = 10;
            int start = calculInitial(page, pageSize);
            int end = Math.Min(start + pageSize, list == null ? 0 : list.Length);
            return new int[] { start, end };
        }

        public static int[] getBornePage(string page, object[] list)
        {
            return getBornePage(stringToInt(page), list);
        }
    }
}
