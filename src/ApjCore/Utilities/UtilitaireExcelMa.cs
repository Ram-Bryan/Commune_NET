using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.UtilitaireExcelMa.</summary>
    public static class UtilitaireExcelMa
    {
        public static string[] caractereSpeciaux = new string[] { "\u00c2\u00b0", "^", "\u00c2\u00a8" };

        public static string[] getAllStringBetween(string s, string start, string end)
        {
            try
            {
                List<string> ret = new List<string>();
                string pattern1 = start;
                string pattern2 = end;
                string text = s.Trim();
                Console.WriteLine("avant____" + text);
                text = text.Replace("\n", "").Trim();
                text = text.Replace("\t", "").Trim();
                Regex p = new Regex(Regex.Escape(pattern1) + "(.*?)" + Regex.Escape(pattern2));
                foreach (Match m in p.Matches(text))
                {
                    ret.Add(m.Groups[1].Value);
                }
                string[] ret1 = new string[ret.Count];
                for (int i = 0; i < ret.Count; i++)
                {
                    Console.WriteLine("ret.get(i) = " + ret[i]);
                    ret1[i] = ret[i];
                }
                return ret1;
            }
            catch (Exception exc)
            {
                Console.Error.WriteLine(exc.Message);
                return null;
            }
        }

        public static string convertirEnTete(string html, string aChercher)
        {
            html = html.Substring(html.IndexOf("<" + aChercher, StringComparison.Ordinal) + 1);
            string ret = html.Substring(html.IndexOf(">", StringComparison.Ordinal) + 1);
            ret = "<" + aChercher + ">" + ret.Substring(0, ret.IndexOf("</" + aChercher + ">", StringComparison.Ordinal)) + "</" + aChercher + ">";
            return ret;
        }

        public static List<string> getAllStringBetweenToArray(string s, string start, string end)
        {
            List<string> ret = new List<string>();
            string pattern1 = start;
            string pattern2 = end;
            string text = s.Replace("\t", "").Replace("\n", "");
            Regex p = new Regex(Regex.Escape(pattern1) + "(.*?)" + Regex.Escape(pattern2));
            foreach (Match m in p.Matches(text))
            {
                ret.Add(m.Groups[1].Value);
            }
            return ret;
        }

        public static List<List<string>> convertHTMLTableIntoArrayList(string html)
        {
            try
            {
                if (html == null) return null;
                if (html.Length == 0) return null;
                html = convertirEnTete(html, "table");
                List<string> ret = new List<string>();
                List<List<string>> retFinal = new List<List<string>>();
                string headerStr;
                if (html.Contains("thead"))
                {
                    headerStr = convertirEnTete(html, "thead");
                    if (!headerStr.Contains("tr")) return retFinal;
                    headerStr = convertirEnTete(headerStr, "tr");
                }
                else
                {
                    headerStr = "<tr>" + html.Substring(html.IndexOf("<tr", StringComparison.Ordinal), html.IndexOf("</tr>", StringComparison.Ordinal) - html.IndexOf("<tr", StringComparison.Ordinal)) + "</tr>";
                }
                if (headerStr.Length > 0)
                {
                    ret.Add(headerStr);
                }
                if (!html.Contains("tbody"))
                {
                    if (html.IndexOf("tr", StringComparison.Ordinal) == html.LastIndexOf("tr", StringComparison.Ordinal))
                    {
                        return convertTRToArray(ret);
                    }
                }
                if (html.Contains("tbody"))
                {
                    if (html.Contains("thead"))
                    {
                        html = html.Substring(html.IndexOf("</thead>", StringComparison.Ordinal) + 8);
                    }
                    string tbody = convertirEnTete(html, "tbody");
                    while (tbody.IndexOf("tr", StringComparison.Ordinal) != -1)
                    {
                        string tmp = convertirEnTete(tbody, "tr");
                        ret.Add(tmp);
                        tbody = tbody.Substring(tbody.IndexOf("</tr>", StringComparison.Ordinal) + 4);
                    }
                    return convertTRToArray(ret);
                }
                string tbody2 = convertirEnTete(html, "tbody");
                tbody2 = html.Substring(html.IndexOf("</tr>", StringComparison.Ordinal) + 3);
                while (tbody2.IndexOf("tr", StringComparison.Ordinal) != -1)
                {
                    ret.Add(convertirEnTete(tbody2, "tr"));
                    tbody2 = tbody2.Substring(0, tbody2.IndexOf("</tr>", StringComparison.Ordinal));
                }
                return convertTRToArray(ret);
            }
            catch (Exception exc)
            {
                Console.Error.WriteLine(exc.Message);
                return null;
            }
        }

        public static List<List<string>> convertTRToArray(List<string> tr)
        {
            try
            {
                List<List<string>> retFinal = new List<List<string>>();
                for (int i = 0; i < tr.Count; i++)
                {
                    string tmp = convertirEnTete(tr[i], "tr");
                    List<string> ret = new List<string>();
                    if (tmp.Contains("<th"))
                    {
                        while (tmp.IndexOf("th", StringComparison.Ordinal) != -1)
                        {
                            string tmp2 = convertirEnTete(tmp, "th");
                            foreach (string caractere in caractereSpeciaux)
                            {
                                if (caractere.Length <= 1) continue;
                                tmp2 = Utilitaire.replaceChar(tmp2, caractere[1].ToString(), " ");
                            }
                            object valeur = getAllStringBetween(tmp2, "<th>", "</th>")[0];
                            if (((string)valeur).Length > 0)
                            {
                                string[] temp = getAllStringBetween((string)valeur, ">", "</");
                                if (temp != null && temp.Length > 0)
                                {
                                    valeur = temp[0];
                                }
                            }
                            ret.Add(((string)valeur).Replace("&nbsp;", " "));
                            tmp = tmp.Substring(tmp.IndexOf("</th>", StringComparison.Ordinal) + 5);
                        }
                    }
                    else
                    {
                        while (tmp.IndexOf("<td", StringComparison.Ordinal) != -1)
                        {
                            string tmp2 = convertirEnTete(tmp, "td");
                            foreach (string caractere in caractereSpeciaux)
                            {
                                if (caractere.Length <= 1) continue;
                                tmp2 = Utilitaire.replaceChar(tmp2, caractere[1].ToString(), " ");
                            }
                            tmp2 = tmp2.Replace("\n", "").Replace("\t", "");
                            if (!tmp2.EndsWith("</td>", StringComparison.Ordinal))
                            {
                                tmp2 = tmp2 + "</td>";
                            }
                            Console.WriteLine("tmp2 " + tmp2);
                            string valeur = getAllStringBetween(tmp2, "<td>", "</td>")[0];
                            if (valeur.Length > 0)
                            {
                                string[] temp = getAllStringBetween(valeur, ">", "</");
                                if (temp != null && temp.Length > 0)
                                {
                                    valeur = temp[0];
                                }
                            }
                            ret.Add(valeur.Replace("&nbsp;", " "));
                            tmp = tmp.Substring(tmp.IndexOf("</td>", StringComparison.Ordinal) + 5);
                        }
                    }
                    retFinal.Add(ret);
                }
                return retFinal;
            }
            catch (Exception exc)
            {
                Console.Error.WriteLine(exc.Message);
                return null;
            }
        }
    }
}
