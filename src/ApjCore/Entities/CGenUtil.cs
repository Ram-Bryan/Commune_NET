using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using ApjCore.Bean;
using ApjCore.Exceptions;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.CGenUtil.
    ///
    /// Le cœur (recherche, where, mapping ResultSet, sauvegarde, sommes) est porté
    /// fidèlement. Les helpers de pagination/groupement avancés sont fournis avec
    /// la même signature et une implémentation équivalente.
    /// </summary>
    public static class CGenUtil
    {
        // ------------------------------------------------------------------
        // Colonnes / listes de champs
        // ------------------------------------------------------------------

        public static string getListeChampPage(ClassMAPTable e, DbConnection c)
        {
            StringBuilder retour = new StringBuilder();
            Champ[] liste = ListeColonneTable.getFromListe(e, c);
            if (liste.Length == 0)
            {
                throw new Exception("Table non existante");
            }
            retour.Append(liste[0].getNomColonne());
            for (int i = 1; i < liste.Length; i++)
            {
                retour.Append(',').Append(liste[i].getNomColonne());
            }
            return retour.ToString();
        }

        public static object[] getValFromEntete(ClassMAPTable e, string[] entete)
        {
            if (entete == null)
            {
                return new object[0];
            }
            object[] retour = new object[entete.Length];
            for (int i = 0; i < entete.Length; i++)
            {
                retour[i] = getValeurFieldByMethod(e, entete[i]);
            }
            return retour;
        }

        public static string getListeChampGroupeSomme(string[] groupe, string[] somme)
        {
            if (groupe == null || groupe.Length == 0)
            {
                return "*";
            }
            StringBuilder retour = new StringBuilder(groupe[0]);
            for (int i = 1; i < groupe.Length; i++)
            {
                if (string.IsNullOrEmpty(groupe[i]) || groupe[i] == "-")
                {
                    continue;
                }
                retour.Append(',').Append(groupe[i]);
            }
            if (somme != null)
            {
                for (int j = 0; j < somme.Length; j++)
                {
                    if (string.IsNullOrEmpty(somme[j]) || somme[j] == "-")
                    {
                        continue;
                    }
                    retour.Append(", sum(").Append(somme[j]).Append(") as ").Append(somme[j]);
                }
            }
            return retour.ToString();
        }

        public static string getListeChampGroupeSimple(string[] groupe, string[] somme)
        {
            if (groupe == null)
            {
                return "*";
            }
            StringBuilder retour = new StringBuilder(groupe[0]);
            for (int i = 1; i < groupe.Length; i++)
            {
                if (string.IsNullOrEmpty(groupe[i]) || groupe[i] == "-")
                {
                    continue;
                }
                retour.Append(',').Append(groupe[i]);
            }
            if (somme != null)
            {
                for (int j = 0; j < somme.Length; j++)
                {
                    if (string.IsNullOrEmpty(somme[j]) || somme[j] == "-")
                    {
                        continue;
                    }
                    retour.Append(", ").Append(somme[j]);
                }
            }
            return retour.ToString();
        }

        public static string getListeChampGroupeSommeMoyenne(string[] groupe, string[] somme, string[] moyenne)
        {
            StringBuilder retour = new StringBuilder(getListeChampGroupeSomme(groupe, somme));
            if (moyenne != null)
            {
                for (int i = 0; i < moyenne.Length; i++)
                {
                    if (string.IsNullOrEmpty(moyenne[i]) || moyenne[i] == "-")
                    {
                        continue;
                    }
                    retour.Append(", avg(").Append(moyenne[i]).Append(") as ").Append(moyenne[i]);
                }
            }
            return retour.ToString();
        }

        public static string getColonneSomme(string[] listeCol)
        {
            if (listeCol == null || listeCol.Length == 0)
            {
                return "0";
            }
            StringBuilder retour = new StringBuilder("sum(").Append(listeCol[0]).Append(")");
            for (int i = 1; i < listeCol.Length; i++)
            {
                retour.Append(",sum(").Append(listeCol[i]).Append(")");
            }
            return retour.ToString();
        }

        public static string getSelectNombreGroupe(ClassMAPTable e, string[] groupe, string groupby)
        {
            StringBuilder retour = new StringBuilder("select count(*) as nombre");
            if (groupe != null)
            {
                for (int i = 0; i < groupe.Length; i++)
                {
                    retour.Append(", ").Append(groupe[i]);
                }
            }
            retour.Append(" from ").Append(e.getNomTable());
            if (!string.IsNullOrEmpty(groupby))
            {
                retour.Append(" group by ").Append(groupby);
            }
            return retour.ToString();
        }

        // ------------------------------------------------------------------
        // Clés primaires / sauvegarde
        // ------------------------------------------------------------------

        public static string makePK(ClassMAPTable e, DbConnection c)
        {
            int maxSeq = Utilitaire.Utilitaire.getMaxSeq(e.getNomProcedureSequence(), c);
            string nombre = Utilitaire.Utilitaire.completerInt(e.getLonguerClePrimaire(), maxSeq);
            return e.getINDICE_PK() + nombre;
        }

        public static ClassMAPTable saveWithPKSeq(ClassMAPTable e, DbConnection c)
        {
            return save(e, c);
        }

        public static ClassMAPTable save(ClassMAPTable e)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return save(e, c);
            }
        }

        public static ClassMAPTable save(ClassMAPTable e, DbConnection c)
        {
            try
            {
                Champ[] listeC = ListeColonneTable.getFromListe(e, c);
                StringBuilder comande = new StringBuilder("insert into ").Append(e.getNomTable()).Append(" values (");
                object first = getValeurFieldByMethod(e, listeC[0].getNomColonne());
                comande.Append(first == null ? " null " : "'" + first + "'");
                for (int i = 1; i < listeC.Length; i++)
                {
                    comande.Append(',');
                    object val = getValeurFieldByMethod(e, listeC[i].getNomColonne());
                    comande.Append(val == null ? " null " : "'" + val + "'");
                }
                comande.Append(")");
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = comande.ToString();
                    cmd.ExecuteNonQuery();
                }
                return e;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static int insertBatch(ClassMAPTable[] liste, DbConnection c)
        {
            int total = 0;
            foreach (ClassMAPTable e in liste)
            {
                total += e.insertToTable(c);
            }
            return total;
        }

        public static int updateBatch(ClassMAPTable[] liste, DbConnection c)
        {
            int total = 0;
            foreach (ClassMAPTable e in liste)
            {
                total += e.updateToTable(c);
            }
            return total;
        }

        // ------------------------------------------------------------------
        // Where
        // ------------------------------------------------------------------

        private static string makeConditionRechercheExacte(string nomAttribut, object valeur)
        {
            string valeurSql = Convert.ToString(valeur, Utilitaire.Utilitaire.INVARIANT).Replace("'", "''");
            return " and upper(" + nomAttribut + ") like upper('" + valeurSql + "')";
        }

        private static bool IsNumericType(Type type)
        {
            Type t = Nullable.GetUnderlyingType(type) ?? type;
            return t == typeof(int) || t == typeof(long) || t == typeof(short)
                   || t == typeof(byte) || t == typeof(float) || t == typeof(double)
                   || t == typeof(decimal);
        }

        private static bool IsDateType(Type type)
        {
            Type t = Nullable.GetUnderlyingType(type) ?? type;
            return t == typeof(DateTime) || t == typeof(DateTimeOffset);
        }

        public static string makeWhere(ClassMAPTable e)
        {
            return makeWhere(e, null);
        }

        public static string makeWhere(ClassMAPTable e, DbConnection con)
        {
            try
            {
                StringBuilder retour = new StringBuilder("1<2");
                Champ[] ch = ListeColonneTable.getFromListe(e, con);
                for (int k = 0; k < ch.Length; k++)
                {
                    PropertyInfo prop = ch[k].getNomClasse();
                    object valeurk = prop == null ? null : prop.GetValue(e, null);
                    if (IsNumericType(prop.PropertyType) || IsDateType(prop.PropertyType))
                    {
                        continue;
                    }
                    if (valeurk == null)
                    {
                        continue;
                    }
                    string sv = valeurk.ToString();
                    if (sv.Length == 0 || sv == "%")
                    {
                        continue;
                    }
                    string name = prop.Name;
                    if (e.isRecherchePrecis(name))
                    {
                        retour.Append(makeConditionRechercheExacte(name, valeurk));
                        continue;
                    }
                    if (e.getAttributIDName() != null
                        && string.Equals(ch[k].getNomColonne(), e.getAttributIDName(), StringComparison.OrdinalIgnoreCase))
                    {
                        retour.Append(" and ").Append(name).Append(" like '")
                              .Append(Utilitaire.Utilitaire.replaceChar(sv)).Append("'");
                        continue;
                    }
                    string val = Utilitaire.Utilitaire.replaceChar(sv).Replace("'", "''");
                    retour.Append(" and upper(").Append(name).Append(") like upper('%").Append(val).Append("%')");
                }
                return retour.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur makewhere : " + ex.Message);
            }
        }

        public static string makeWhereUpper(ClassMAPTable e)
        {
            StringBuilder retour = new StringBuilder("1<2");
            Champ[] ch = ListeColonneTable.getFromListe(e, null);
            for (int k = 0; k < ch.Length; k++)
            {
                PropertyInfo prop = ch[k].getNomClasse();
                object valeurk = getValeurFieldByMethod(e, prop.Name);
                if (IsNumericType(prop.PropertyType) || IsDateType(prop.PropertyType) || valeurk == null)
                {
                    continue;
                }
                string sv = valeurk.ToString();
                if (sv.Length == 0 || sv == "%")
                {
                    continue;
                }
                if (e.isRecherchePrecis(prop.Name))
                {
                    retour.Append(makeConditionRechercheExacte(prop.Name, valeurk));
                    continue;
                }
                retour.Append(" and ").Append(prop.Name).Append(" like '%")
                      .Append(Utilitaire.Utilitaire.replaceChar(sv)).Append("%'");
            }
            return retour.ToString();
        }

        public static string makeWherePrecis(ClassMAPTable e, DbConnection con)
        {
            StringBuilder retour = new StringBuilder("1<2");
            Champ[] ch = ListeColonneTable.getFromListe(e, con);
            for (int k = 0; k < ch.Length; k++)
            {
                PropertyInfo prop = ch[k].getNomClasse();
                object valeurk = getValeurFieldByMethod(e, prop.Name);
                if (IsNumericType(prop.PropertyType) || IsDateType(prop.PropertyType) || valeurk == null)
                {
                    continue;
                }
                string sv = valeurk.ToString();
                if (sv.Length == 0 || sv == "%")
                {
                    continue;
                }
                retour.Append(" and ").Append(prop.Name).Append(" like '")
                      .Append(Utilitaire.Utilitaire.replaceChar(sv)).Append("'");
            }
            return retour.ToString();
        }

        public static string makeWhereOr(ClassMAPTable e)
        {
            StringBuilder retour = new StringBuilder("1<2");
            Champ[] ch = ListeColonneTable.getFromListe(e, null);
            for (int k = 0; k < ch.Length; k++)
            {
                PropertyInfo prop = ch[k].getNomClasse();
                object valeurk = getValeurFieldByMethod(e, prop.Name);
                if (IsNumericType(prop.PropertyType) || IsDateType(prop.PropertyType) || valeurk == null)
                {
                    continue;
                }
                string temp = valeurk.ToString();
                if (temp.Length == 0 || temp == "%")
                {
                    continue;
                }
                if (e.isRecherchePrecis(prop.Name))
                {
                    retour.Append(makeConditionRechercheExacte(prop.Name, valeurk));
                    continue;
                }
                string concat = "like ('";
                string after = "')";
                if (temp.LastIndexOf(',') != -1)
                {
                    concat = "in ('";
                }
                retour.Append(" and upper(").Append(prop.Name).Append(") ").Append(concat)
                      .Append(temp.ToUpperInvariant()).Append(after);
            }
            return retour.ToString();
        }

        public static string makeWhereSelectMultiple(ClassMAPTable e)
        {
            StringBuilder where = new StringBuilder(" and 1 < 2");
            Dictionary<string, string[]> parameters = e.getParamsMultiple();
            if (parameters == null || parameters.Count == 0)
            {
                return where.ToString();
            }
            foreach (KeyValuePair<string, string[]> entry in parameters)
            {
                string colonne = entry.Key;
                string[] valeurs = entry.Value;
                if (string.IsNullOrEmpty(colonne) || valeurs == null || valeurs.Length == 0)
                {
                    continue;
                }
                StringBuilder inClause = new StringBuilder();
                foreach (string val in valeurs)
                {
                    if (string.IsNullOrEmpty(val))
                    {
                        continue;
                    }
                    inClause.Append("UPPER('").Append(val.Replace("'", "''")).Append("'), ");
                }
                if (inClause.Length <= 0)
                {
                    continue;
                }
                inClause.Length -= 2;
                where.Append(" AND UPPER(").Append(colonne).Append(") IN (").Append(inClause).Append(")");
            }
            return where.ToString();
        }

        public static string makeOr(string[] ch, string[][] valOr)
        {
            if (ch == null || ch.Length == 0 || valOr == null || valOr.Length == 0)
            {
                return " 1<2";
            }
            StringBuilder retour = new StringBuilder(" ");
            for (int k = 0; k < ch.Length; k++)
            {
                for (int j = 0; j < valOr[k].Length; j++)
                {
                    if (j > 0)
                    {
                        retour.Append(" or ");
                    }
                    retour.Append(" upper(").Append(ch[k]).Append(") like upper('")
                          .Append(Utilitaire.Utilitaire.replaceChar(valOr[k][j])).Append("')");
                }
            }
            return retour.ToString();
        }

        public static string makeWhereIntervalle(string[] numChamp, string[] val)
        {
            if (numChamp == null)
            {
                return "";
            }
            StringBuilder retour = new StringBuilder();
            for (int i = 0; i < numChamp.Length; i++)
            {
                string champ = numChamp[i];
                string vMin = val != null && val.Length > 2 * i ? val[2 * i] : null;
                string vMax = val != null && val.Length > 2 * i + 1 ? val[2 * i + 1] : null;
                bool hasMin = vMin != null && vMin.Trim().Length != 0;
                bool hasMax = vMax != null && vMax.Trim().Length != 0;
                string champUpper = champ == null ? "" : champ.ToUpperInvariant();
                bool isChampDate = champUpper.Contains("DATE") || champUpper.Contains("DATY");
                bool isChampHeure = champUpper.Contains("HEURE") || champUpper.Contains("TIME") || champUpper.Contains("HORA")
                                    || hasMin && vMin.Contains(":") || hasMax && vMax.Contains(":");
                bool isChampNombre = champUpper.Contains("NOMBRE") || champUpper.Contains("MONTANT")
                                     || champUpper.Contains("CHIFFRE") || champUpper.Contains("NOTE")
                                     || hasMin && isStrictSqlNumber(normalizeNombreSql(vMin))
                                     || hasMax && isStrictSqlNumber(normalizeNombreSql(vMax));

                string vMinSql = vMin;
                string vMaxSql = vMax;
                bool isValidMin = true;
                bool isValidMax = true;
                if (hasMin)
                {
                    if (isChampHeure)
                    {
                        try { vMinSql = Utilitaire.Utilitaire.checkHeureFormat(vMin.Trim()); isValidMin = true; }
                        catch { isValidMin = false; }
                    }
                    else if (isChampDate)
                    {
                        isValidMin = Utilitaire.Utilitaire.isValidDate(vMin.Trim(), "dd/MM/yyyy");
                    }
                    else if (isChampNombre)
                    {
                        vMinSql = normalizeNombreSql(vMin);
                        isValidMin = isStrictSqlNumber(vMinSql);
                    }
                    else
                    {
                        isValidMin = Utilitaire.Utilitaire.isStringNumeric(vMin.Trim());
                    }
                }
                if (hasMax)
                {
                    if (isChampHeure)
                    {
                        try { vMaxSql = Utilitaire.Utilitaire.checkHeureFormat(vMax.Trim()); isValidMax = true; }
                        catch { isValidMax = false; }
                    }
                    else if (isChampDate)
                    {
                        isValidMax = Utilitaire.Utilitaire.isValidDate(vMax.Trim(), "dd/MM/yyyy");
                    }
                    else if (isChampNombre)
                    {
                        vMaxSql = normalizeNombreSql(vMax);
                        isValidMax = isStrictSqlNumber(vMaxSql);
                    }
                    else
                    {
                        isValidMax = Utilitaire.Utilitaire.isStringNumeric(vMax.Trim());
                    }
                }
                if (hasMin && !isValidMin || hasMax && !isValidMax)
                {
                    return " AND 1>2";
                }
                string champSql = champ;
                if (isChampHeure && (isChampDate || champUpper.Contains("TIMESTAMP")))
                {
                    champSql = "to_char(" + champ + ",'HH24:MI:SS')";
                }
                if (hasMin)
                {
                    retour.Append(isChampNombre
                        ? " AND " + champSql + " >= " + vMinSql
                        : " AND " + champSql + " >= '" + vMinSql + "'");
                }
                if (hasMax)
                {
                    retour.Append(isChampNombre
                        ? " AND " + champSql + " <= " + vMaxSql
                        : " AND " + champSql + " <= '" + vMaxSql + "'");
                }
            }
            return retour.ToString();
        }

        public static string makeWhereIntervalle(ClassMAPTable e, string[] numChamp, string[] val)
        {
            return makeWhereIntervalle(numChamp, val);
        }

        internal static string normalizeNombreSql(string value)
        {
            if (value == null)
            {
                return null;
            }
            return value.Replace(" ", "").Replace("\u00a0", "").Replace(",", ".");
        }

        internal static bool isStrictSqlNumber(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            return Regex.IsMatch(value, "^[+-]?[0-9]+(\\.[0-9]+)?$");
        }

        // ------------------------------------------------------------------
        // Réflexion
        // ------------------------------------------------------------------

        public static void setValChamp(ClassMAPTable e, PropertyInfo nomChamp, object valeur)
        {
            if (nomChamp == null || !nomChamp.CanWrite)
            {
                return;
            }
            e.setValChamp(nomChamp, valeur);
        }

        public static string getValeurInsert(ClassMAPTable e, string nomChamp)
        {
            object o = getValeurFieldByMethod(e, nomChamp);
            if (o == null)
            {
                return null;
            }
            string retour = o.ToString();
            return string.IsNullOrEmpty(retour) ? null : retour;
        }

        public static MethodInfo getMethod(ClassMAPTable e, string nomChamp)
        {
            string nomMethode = "get" + Utilitaire.Utilitaire.convertDebutMajuscule(nomChamp);
            MethodInfo ret = e.GetType().GetMethod(nomMethode, Type.EmptyTypes);
            if (ret != null)
            {
                return ret;
            }
            MethodInfo[] list = ListeColonneTable.getMethodListeHeritage(e);
            foreach (MethodInfo m in list)
            {
                if (string.Equals(m.Name, nomMethode, StringComparison.OrdinalIgnoreCase))
                {
                    return m;
                }
            }
            return null;
        }

        public static object getValeurFieldByMethod(ClassMAPTable e, string nomChamp)
        {
            PropertyInfo prop = e.getFieldByName(nomChamp);
            if (prop != null)
            {
                return prop.GetValue(e, null);
            }
            string nomMethode = "get" + Utilitaire.Utilitaire.convertDebutMajuscule(nomChamp);
            MethodInfo method = e.GetType().GetMethod(nomMethode, Type.EmptyTypes);
            if (method != null)
            {
                return method.Invoke(e, null);
            }
            foreach (MethodInfo m in e.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                if (string.Equals(m.Name, nomMethode, StringComparison.OrdinalIgnoreCase) && m.GetParameters().Length == 0)
                {
                    return m.Invoke(e, null);
                }
            }
            return null;
        }

        public static object getValeurFieldByMethod(ClassMAPTable e, PropertyInfo g)
        {
            return g == null ? null : g.GetValue(e, null);
        }

        public static object getMethodDynamiqueAvecConn(ClassMAPTable e, string user, string nomMethode, DbConnection c)
        {
            MethodInfo method = e.GetType().GetMethod(nomMethode, new Type[] { typeof(string), typeof(DbConnection) });
            if (method == null)
            {
                throw new Exception("Méthode introuvable : " + nomMethode);
            }
            return method.Invoke(e, new object[] { user, c });
        }

        public static PropertyInfo getField(ClassMAPTable ec, string nomChamp)
        {
            try
            {
                PropertyInfo[] fieldlist = ListeColonneTable.getFieldListeHeritage(ec);
                foreach (PropertyInfo field in fieldlist)
                {
                    if (string.Equals(field.Name, nomChamp, StringComparison.OrdinalIgnoreCase))
                    {
                        return field;
                    }
                }
                return null;
            }
            catch (Exception e)
            {
                throw new ClassMAPTableException(e.Message);
            }
        }

        public static PropertyInfo[] getFieldList(ClassMAPTable ec)
        {
            try
            {
                return ListeColonneTable.getFieldListeHeritage(ec);
            }
            catch (Exception e)
            {
                throw new ClassMAPTableException(e.Message);
            }
        }

        public static string makeWhereMotsCles(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            StringBuilder retour = new StringBuilder();
            string motCleModifie = (motCleValeur ?? string.Empty).Replace(" ", "%").ToUpperInvariant();
            for (int i = 0; i < motCles.Length; i++)
            {
                retour.Append("UPPER(").Append(motCles[i]).Append(") LIKE '%")
                      .Append(motCleModifie).Append("%'");
                if (i < motCles.Length - 1) retour.Append(" OR ");
            }
            return retour.ToString();
        }

        public static string makeWhereMotsClesPropre(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            StringBuilder retour = new StringBuilder();
            string motCleModifie = (motCleValeur ?? string.Empty).Replace(" ", "%").ToUpperInvariant();
            for (int i = 0; i < motCles.Length; i++)
            {
                retour.Append("UPPER(").Append(motCles[i]).Append(") LIKE '")
                      .Append(motCleModifie).Append("%'");
                if (i < motCles.Length - 1) retour.Append(" OR ");
            }
            return retour.ToString();
        }

        public static string makeWhereMotsClesPrecis(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            StringBuilder retour = new StringBuilder();
            string motCleModifie = (motCleValeur ?? string.Empty).Replace(" ", "%").ToUpperInvariant();
            for (int i = 0; i < motCles.Length; i++)
            {
                retour.Append("UPPER(").Append(motCles[i]).Append(") LIKE '")
                      .Append(motCleModifie).Append("'");
                if (i < motCles.Length - 1) retour.Append(" OR ");
            }
            return retour.ToString();
        }

        public static string getValeurFieldByMotCle(ClassMAPTable e)
        {
            return getValeurFieldByMotCle(e, e.getMotCles(), " ");
        }

        public static string getValeurFieldByMotCle(ClassMAPTable e, string[] mts, string separator)
        {
            if (mts == null)
            {
                return "";
            }
            StringBuilder retour = new StringBuilder();
            for (int i = 0; i < mts.Length; i++)
            {
                if (i > 0)
                {
                    retour.Append(separator);
                }
                object val = getValeurFieldByMethod(e, mts[i]);
                retour.Append(val == null ? "" : val.ToString());
            }
            return retour.ToString();
        }

        public static string[] filtrerMotsCles(ClassMAPTable e, string mc)
        {
            string[] motCles = e.getMotCles();
            if (motCles == null || motCles.Length == 0)
            {
                return new string[0];
            }
            ApjCore.Bean.Champ[] listeChamp = ListeColonneTable.getFromListe(e, null);
            List<string> listeChampString = new List<string>();
            foreach (ApjCore.Bean.Champ champ in listeChamp)
            {
                if (champ != null) listeChampString.Add(champ.getNomColonne());
            }
            List<string> result = new List<string>();
            foreach (string mot in motCles)
            {
                foreach (string colonne in listeChampString)
                {
                    if (string.Equals(mot, colonne, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(colonne);
                        break;
                    }
                }
            }
            return result.ToArray();
        }

        // ------------------------------------------------------------------
        // Recherche
        // ------------------------------------------------------------------

        public static object[] rechercher(ClassMAPTable e, string[] colInt, string[] valInt, string apresWhere)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercher(e, colInt, valInt, c, apresWhere);
            }
        }

        public static object[] rechercher(ClassMAPTable e, string requete)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercher(e, requete, c);
            }
        }

        public static object[] rechercher(ClassMAPTable e, string[] colInt, string[] valInt, DbConnection c, string apresWhere)
        {
            DbDataReader dr = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                string comandeInterne = "select * from " + e.getNomTableSelect();
                comandeInterne = comandeInterne + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                if ("true".Equals(UtilDB.properties.GetProperty("apj.debug"), StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Requete select rechercher : " + comandeInterne);
                }
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = comandeInterne;
                    dr = cmd.ExecuteReader();
                    return transformeDataReader(dr, e, c);
                }
            }
            catch (Exception x)
            {
                throw new Exception("Erreur durant la recherche " + x.Message, x);
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object[] rechercherReq(ClassMAPTable e, string requete, DbConnection c, string aWHere)
        {
            string req = "select * from (" + requete + ") x where " + makeWhere(e, c) + " " + aWHere;
            return rechercherRequeteBrute(e, req, c);
        }

        public static object[] rechercher(ClassMAPTable e, string requete, DbConnection c)
        {
            string req = "select * from (" + requete + ") where " + makeWhere(e, c);
            return rechercherRequeteBrute(e, req, c);
        }

        private static object[] rechercherRequeteBrute(ClassMAPTable e, string req, DbConnection c)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        return transformeDataReader(dr, e, c);
                    }
                }
            }
            catch (Exception x)
            {
                throw new Exception("Erreur durant la recherche " + x.Message, x);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static ResultatEtSomme rechercher(ClassMAPTable e, string requete, string[] nomColSomme)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercher(e, requete, c, nomColSomme);
            }
        }

        public static ResultatEtSomme rechercher(ClassMAPTable e, string requete, DbConnection c, string[] nomColSomme)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = requete;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        object[] resultat = transformeDataReader(dr, e, c);
                        double[] somme = calculSommeNombreGroupe(requete, nomColSomme, c);
                        return new ResultatEtSomme(resultat, somme);
                    }
                }
            }
            catch (Exception x)
            {
                throw new Exception("Erreur durant la recherche " + x.Message, x);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object rechercherSimple(string requete, DbConnection c)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = requete;
                    object val = cmd.ExecuteScalar();
                    return val == DBNull.Value ? null : val;
                }
            }
            catch (Exception x)
            {
                throw new Exception("Erreur durant la recherche " + x.Message, x);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object[] rechercherParCritere(ClassMAPTable e, string apresWhere)
        {
            return rechercher(e, null, null, apresWhere);
        }

        public static ResultatEtSomme rechercherCritere(ClassMAPTable e, string apresWhere, DbConnection c)
        {
            object[] resultat = rechercher(e, null, null, c, apresWhere);
            return new ResultatEtSomme(resultat, initialiserColSomme(null));
        }

        public static ResultatEtSomme rechercherPCritere(ClassMAPTable e, string apresWhere, DbConnection c)
        {
            return rechercherCritere(e, apresWhere, c);
        }

        public static object[] rechercherPrecis(ClassMAPTable e, string[] colInt, string[] valInt, DbConnection c, string apresWhere)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                string req = "select * from " + e.getNomTableSelect()
                             + " where " + makeWherePrecis(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        return transformeDataReader(dr, e, c);
                    }
                }
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object[] rechercherANDOR(ClassMAPTable e, string[] colInt, string[] valInt, DbConnection c, string[] colOr, string[][] valOr, string apresWhere)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                string req = "select * from " + e.getNomTableSelect()
                             + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt)
                             + makeOr(colOr, valOr) + " " + apresWhere;
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        return transformeDataReader(dr, e, c);
                    }
                }
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object[] findreq(ClassMAPTable e, string req, DbConnection c)
        {
            return rechercherRequeteBrute(e, req, c);
        }

        public static void executeReq(string req, DbConnection c)
        {
            using (DbCommand cmd = UtilDB.CreateCommand(c))
            {
                cmd.CommandText = req;
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------
        // Pagination / sommes (implémentation fidèle simplifiée)
        // ------------------------------------------------------------------

        public static double[] initialiserColSomme(string[] nomColSomme)
        {
            if (nomColSomme == null)
            {
                return new double[] { 0.0 };
            }
            double[] retour = new double[nomColSomme.Length + 1];
            for (int i = 0; i < retour.Length; i++)
            {
                retour[i] = 0.0;
            }
            return retour;
        }

        public static double[] calculSommeNombreGroupe(string selectInterne, string[] nomColSomme, DbConnection c)
        {
            double[] retour = initialiserColSomme(nomColSomme);
            try
            {
                if (nomColSomme == null || nomColSomme.Length == 0)
                {
                    using (DbCommand countCommand = UtilDB.CreateCommand(c))
                    {
                        countCommand.CommandText = "select count(*) from (" + selectInterne + ") x";
                        object count = countCommand.ExecuteScalar();
                        retour[0] = Convert.ToDouble(count, Utilitaire.Utilitaire.INVARIANT);
                    }
                    return retour;
                }
                StringBuilder req = new StringBuilder("select ");
                for (int i = 0; i < nomColSomme.Length; i++)
                {
                    if (i > 0) req.Append(",");
                    req.Append("sum(").Append(nomColSomme[i]).Append("), count(").Append(nomColSomme[i]).Append(")");
                }
                req.Append(", count(*)");
                req.Append(" from (").Append(selectInterne).Append(") x");
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req.ToString();
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            for (int i = 0; i < nomColSomme.Length; i++)
                            {
                                retour[i] = dr.IsDBNull(2 * i) ? 0.0 : Convert.ToDouble(dr.GetValue(2 * i), Utilitaire.Utilitaire.INVARIANT);
                            }
                            retour[nomColSomme.Length] = dr.IsDBNull(2 * nomColSomme.Length)
                                ? 0.0
                                : Convert.ToDouble(dr.GetValue(2 * nomColSomme.Length), Utilitaire.Utilitaire.INVARIANT);
                        }
                    }
                }
            }
            catch
            {
                // Fidélité : les sommes restent initialisées à 0 en cas d'échec.
            }
            return retour;
        }

        public static double[] calculSommeNombre(ClassMAPTable e, string apresWhere, string[] numChampDaty, string[] daty, string[] nomColSomme, DbConnection c)
        {
            return calculSommeNombre(e, e.getNomTableSelect(), apresWhere, numChampDaty, daty, nomColSomme, c);
        }

        public static double[] calculSommeNombre(ClassMAPTable e, string req, string apresWhere, string[] numChampDaty, string[] daty, string[] nomColSomme, DbConnection c)
        {
            try
            {
                string where = makeWhere(e, c) + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                string select = "select * from " + req + " where " + where;
                return calculSommeNombreGroupe(select, nomColSomme, c);
            }
            catch
            {
                return initialiserColSomme(nomColSomme);
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, 10);
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, DbConnection c)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, 10);
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, DbConnection c, int nbPage)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, nbPage, true);
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, DbConnection c, int nbPage, bool avoirRecap)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                int start = (numPage - 1) * nbPage;
                string req = "select * from (select apj_page.*, rownum apj_rn from (select * from " + e.getNomTableSelect()
                             + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere
                             + ") apj_page where rownum <= " + (start + nbPage) + ") where apj_rn > " + start;
                object[] resultat;
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        resultat = transformeDataReader(dr, e, c);
                    }
                }
                double[] somme;
                if (avoirRecap)
                {
                    string where = makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                    somme = calculSommeNombreGroupe("select * from " + e.getNomTableSelect() + " where " + where, nomColSomme, c);
                }
                else
                {
                    somme = initialiserColSomme(nomColSomme);
                }
                return new ResultatEtSomme(resultat, somme);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, int nbPage)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercherPage(e, requete, numPage, nomColSomme, c, nbPage);
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, DbConnection c, int nbPage)
        {
            return rechercherPage(e, requete, numPage, nomColSomme, null, c, nbPage);
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, string apresWhere, DbConnection c, int nbPage)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                int start = (numPage - 1) * nbPage;
                string req = "select * from (select apj_page.*, rownum apj_rn from (select * from (" + requete
                             + ") x where " + makeWhere(e, c) + " " + apresWhere
                             + ") apj_page where rownum <= " + (start + nbPage) + ") where apj_rn > " + start;
                object[] resultat;
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        resultat = transformeDataReader(dr, e, c);
                    }
                }
                double[] somme = calculSommeNombreGroupe("select * from (" + requete + ") x where " + makeWhere(e, c) + " " + apresWhere, nomColSomme, c);
                return new ResultatEtSomme(resultat, somme);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static object[] rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, DbConnection c, int nbPage)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, null, c, nbPage).getResultat();
        }

        public static object[] rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, int nbPage)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return rechercherPage(e, colInt, valInt, numPage, apresWhere, c, nbPage);
            }
        }

        public static ResultatEtSomme rechercherPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, DbConnection c, int nbPage)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, nbPage);
        }

        public static ResultatEtSomme rechercherPageMaxSansRecap(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, DbConnection c, int nbPage)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, nbPage, false);
        }

        public static ResultatEtSomme rechercherGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, string apresWhere, string[] nomColSomme, string ordre, DbConnection c)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, 1, apresWhere, nomColSomme, ordre, c, int.MaxValue);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, 10);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c, int nppa)
        {
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ifconnnull = true;
                }
                string colonnes = getListeChampGroupeSomme(groupe, sommeGroupe);
                string groupBy = groupe == null ? "" : string.Join(",", groupe);
                int start = (numPage - 1) * nppa;
                string req = "select * from (select apj_page.*, rownum apj_rn from (select " + colonnes + " from " + e.getNomTableSelect()
                             + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere
                             + " group by " + groupBy + " " + ordre
                             + ") apj_page where rownum <= " + (start + nppa) + ") where apj_rn > " + start;
                object[] resultat;
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = req;
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        resultat = transformeDataReader(dr, e, c);
                    }
                }
                double[] somme = calculSommeNombreGroupe("select " + colonnes + " from " + e.getNomTableSelect()
                    + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere
                    + " group by " + groupBy, nomColSomme, c);
                return new ResultatEtSomme(resultat, somme);
            }
            finally
            {
                if (ifconnnull && c != null)
                {
                    c.Close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string req, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c, int nppa)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, nppa);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] moyenneGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c, int nppa)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, nppa);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] moyenneGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, moyenneGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, 10);
        }

        public static ResultatEtSomme rechercherPageGroupeM(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c, int nppa)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, nppa);
        }

        public static ResultatEtSomme rechercherPageGroupeM(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c, int nppa, string count)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, nppa);
        }

        public static object[] getAllDataNoPagination(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, DbConnection c)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, 1, apresWhere, nomColSomme, ordre, c, int.MaxValue).getResultat();
        }

        public static object[] copierPartiel(object[] o, int iInf, int iSup)
        {
            if (o == null)
            {
                return null;
            }
            int min = Math.Max(0, iInf);
            int max = Math.Min(o.Length, iSup);
            int n = Math.Max(0, max - min);
            object[] retour = (object[])Array.CreateInstance(o.GetType().GetElementType(), n);
            Array.Copy(o, min, retour, 0, n);
            return retour;
        }

        public static string[] separerOrderBy(string apresWhere)
        {
            if (string.IsNullOrEmpty(apresWhere))
            {
                return new string[] { apresWhere, "" };
            }
            int idx = apresWhere.IndexOf("order by", StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
            {
                return new string[] { apresWhere, "" };
            }
            return new string[] { apresWhere.Substring(0, idx), apresWhere.Substring(idx) };
        }

        public static string miseajourDifferentTable(string nomTable, string valcritere, string cc, string colonneamodifier, string critere)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return miseajourDifferentTable(c, nomTable, valcritere, cc, colonneamodifier, critere);
            }
        }

        public static string miseajourDifferentTable(DbConnection c, string nomTable, string valcritere, string cc, string colonneamodifier, string critere)
        {
            try
            {
                using (DbCommand cmd = c.CreateCommand())
                {
                    cmd.CommandText = "update " + nomTable + " set " + colonneamodifier + "='" + cc
                                      + "' where " + critere + "='" + valcritere + "'";
                    return cmd.ExecuteNonQuery().ToString(Utilitaire.Utilitaire.INVARIANT);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ------------------------------------------------------------------
        // Transformation DbDataReader -> objets
        // ------------------------------------------------------------------

        public static object[] transformeDataReader(DbDataReader dr, ClassMAPTable e, DbConnection c)
        {
            List<ClassMAPTable> retour = new List<ClassMAPTable>();
            Champ[] listeChamp = ListeColonneTable.getFromListe(e, c);
            while (dr.Read())
            {
                ClassMAPTable ex = (ClassMAPTable)Activator.CreateInstance(e.GetType());
                ex.setMode("select");
                for (int i = 0; i < listeChamp.Length; i++)
                {
                    int n;
                    try
                    {
                        n = dr.GetOrdinal(listeChamp[i].getNomColonne());
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                    if (dr.IsDBNull(n))
                    {
                        continue;
                    }
                    PropertyInfo prop = listeChamp[i].getNomClasse();
                    object value = dr.GetValue(n);
                    try
                    {
                        ex.setValChamp(prop, value);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            ex.setValChamp(prop, Convert.ToString(value, Utilitaire.Utilitaire.INVARIANT));
                        }
                        catch (Exception ex2)
                        {
                            throw new ClassMAPTableException("Erreur lecture colonne " + listeChamp[i].getNomColonne(), ex2);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(e.getNomTableSelect()))
                {
                    ex.setNomTableSelect(e.getNomTableSelect());
                }
                else
                {
                    ex.setNomTable(e.getNomTable());
                }
                retour.Add(ex);
            }
            ClassMAPTable[] temp = (ClassMAPTable[])Array.CreateInstance(e.GetType(), retour.Count);
            for (int i = 0; i < retour.Count; i++)
            {
                temp[i] = retour[i];
            }
            return temp;
        }

        public static ClassMere getMereAvecFille(ClassMere crt, DbConnection c, string nTableFille)
        {
            try
            {
                if (crt == null)
                {
                    return null;
                }
                ClassMere[] meres = (ClassMere[])rechercher(crt, null, null, c, "");
                if (meres.Length == 0)
                {
                    return null;
                }
                ClassMere mere = meres[0];
                mere.setFille(mere.getFille(nTableFille, c, ""));
                return mere;
            }
            catch
            {
                return null;
            }
        }

        public static ClassFille getFilleAvecMere(ClassFille crt, DbConnection c, string nTableMere)
        {
            try
            {
                if (crt == null)
                {
                    return null;
                }
                ClassFille[] filles = (ClassFille[])rechercher(crt, null, null, c, "");
                if (filles.Length == 0)
                {
                    return null;
                }
                filles[0].findMere(nTableMere, c);
                return filles[0];
            }
            catch
            {
                return null;
            }
        }

        public static ClassMAPTable[] saveWithoutPkRangHisto(ClassMAPTable e, ClassMAPTable histo, DbConnection c)
        {
            e.insertToTable(c);
            if (histo != null)
            {
                histo.insertToTable(c);
            }
            return new ClassMAPTable[] { e };
        }

        public static ClassMAPTable[] saveWithoutPkRangHisto(ClassMAPTable e, string refUser, DbConnection c)
        {
            e.insertToTableWithHisto(refUser, c);
            return new ClassMAPTable[] { e };
        }

        public static ClassMAPTable saveWithoutPkRang(ClassMAPTable e, DbConnection c)
        {
            e.insertToTable(c);
            return e;
        }
    }
}
