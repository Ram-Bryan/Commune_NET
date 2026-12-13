using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Reflection;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ListeColonneTable.
    ///
    /// Adaptation .NET : les champs Java deviennent des propriétés. La liste des
    /// membres est calculée par réflexion sur la hiérarchie jusqu'à ClassMAPTable
    /// (exclu), exactement comme le fait Java.
    /// </summary>
    public static class ListeColonneTable
    {
        private static readonly Hashtable listeColPTable = Hashtable.Synchronized(new Hashtable());
        private static readonly Hashtable listeFieldHeritage = Hashtable.Synchronized(new Hashtable());
        private static readonly Hashtable listeFieldHeritageClassMAPTable = Hashtable.Synchronized(new Hashtable());
        private static readonly Hashtable listeMethodHeritage = Hashtable.Synchronized(new Hashtable());
        private static readonly Hashtable classeEtPackage = Hashtable.Synchronized(new Hashtable());

        public static Hashtable getClasseEtPackage()
        {
            return classeEtPackage;
        }

        public static void setClasseEtPackage(Hashtable value)
        {
            if (value == null)
            {
                return;
            }
            classeEtPackage.Clear();
            foreach (DictionaryEntry entry in value)
            {
                classeEtPackage[entry.Key] = entry.Value;
            }
        }

        public static MethodInfo[] getMethodListeHeritage(ClassMAPTable e)
        {
            string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
            if (listeMethodHeritage.ContainsKey(key))
            {
                return (MethodInfo[])listeMethodHeritage[key];
            }
            List<MethodInfo> methods = new List<MethodInfo>();
            Type type = e.GetType();
            while (type != null && type != typeof(ClassMAPTable))
            {
                methods.AddRange(type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
                type = type.BaseType;
            }
            MethodInfo[] result = methods.ToArray();
            listeMethodHeritage[key] = result;
            return result;
        }

        public static MethodInfo[] getMethodListeHeritageWithClassMAPTable(ClassMAPTable e)
        {
            List<MethodInfo> methods = new List<MethodInfo>(getMethodListeHeritage(e));
            methods.AddRange(typeof(ClassMAPTable).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
            return methods.ToArray();
        }

        public static PropertyInfo[] getFieldListeHeritage(ClassMAPTable e)
        {
            string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
            if (listeFieldHeritage.ContainsKey(key))
            {
                return (PropertyInfo[])listeFieldHeritage[key];
            }
            List<PropertyInfo> fields = new List<PropertyInfo>();
            Type type = e.GetType();
            while (type != null && type != typeof(ClassMAPTable))
            {
                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (property.GetIndexParameters().Length == 0)
                    {
                        fields.Add(property);
                    }
                }
                type = type.BaseType;
            }
            PropertyInfo[] result = fields.ToArray();
            if (e.GetType().Namespace != null)
            {
                classeEtPackage[e.getClassName()] = e.GetType().Namespace;
            }
            listeFieldHeritage[key] = result;
            return result;
        }

        public static PropertyInfo[] getFieldListeHeritageWithClassMAPTAble(ClassMAPTable e)
        {
            string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
            if (listeFieldHeritageClassMAPTable.ContainsKey(key))
            {
                return (PropertyInfo[])listeFieldHeritageClassMAPTable[key];
            }
            List<PropertyInfo> fields = new List<PropertyInfo>(getFieldListeHeritage(e));
            foreach (PropertyInfo property in typeof(ClassMAPTable).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters().Length == 0)
                {
                    fields.Add(property);
                }
            }
            PropertyInfo[] result = fields.ToArray();
            listeFieldHeritageClassMAPTable[key] = result;
            return result;
        }

        public static void ajouterAlaListe(ClassMAPTable e, DbConnection c)
        {
            bool estOuvert = false;
            try
            {
                string nomTable = e.getNomTableSelect();
                string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
                if (listeColPTable.ContainsKey(key))
                {
                    return;
                }
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    estOuvert = true;
                }
                List<Champ> colonnes = getChampFromTable(nomTable ?? e.getNomTable(), c);
                PropertyInfo[] fields = getFieldListeHeritageWithClassMAPTAble(e);
                List<Champ> intersect = new List<Champ>();
                foreach (Champ colonne in colonnes)
                {
                    foreach (PropertyInfo field in fields)
                    {
                        if (!colonne.getNomColonne().Equals(field.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        if (colonne.getNomColonne().Equals("NOMBREPARGROUPE", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        intersect.Add(new Champ(field, colonne.getPrecision()) { });
                        break;
                    }
                }
                if (intersect.Count > 0)
                {
                    listeColPTable[key] = intersect.ToArray();
                }
            }
            finally
            {
                if (estOuvert && c != null)
                {
                    c.Close();
                }
            }
        }

        public static PropertyInfo[] getChampBase(ClassMAPTable e, DbConnection c)
        {
            string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
            Champ[] colonnes;
            if (listeColPTable.ContainsKey(key))
            {
                colonnes = (Champ[])listeColPTable[key];
            }
            else
            {
                List<Champ> fromTable = getChampFromTable(e.getNomTable(), c);
                colonnes = fromTable.ToArray();
            }

            PropertyInfo[] fieldlist = getFieldListeHeritage(e);
            List<PropertyInfo> intersect = new List<PropertyInfo>();
            foreach (Champ colonne in colonnes)
            {
                foreach (PropertyInfo field in fieldlist)
                {
                    if (colonne.getNomColonne().Equals(field.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        intersect.Add(field);
                        break;
                    }
                }
            }
            return intersect.ToArray();
        }

        public static Champ[] getFromListe(ClassMAPTable e, DbConnection c)
        {
            ajouterAlaListe(e, c);
            string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
            return listeColPTable.ContainsKey(key) ? (Champ[])listeColPTable[key] : new Champ[0];
        }

        public static Champ getChamp(ClassMAPTable e, string col, DbConnection cnx)
        {
            try
            {
                Champ[] liste;
                string key = e.getNomTable() + e.getNomTableSelect() + e.getClassName();
                if (listeColPTable.ContainsKey(key))
                {
                    liste = (Champ[])listeColPTable[key];
                }
                else
                {
                    liste = getFromListe(e, cnx);
                }
                if (liste == null)
                {
                    return null;
                }
                foreach (Champ champ in liste)
                {
                    if (champ.getNomColonne().Equals(col, StringComparison.OrdinalIgnoreCase))
                    {
                        return champ;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return null;
            }
        }

        public static Champ getChamp(ClassMAPTable e, string col)
        {
            DbConnection cnx = null;
            try
            {
                cnx = new UtilDB().GetConn();
                return getChamp(e, col, cnx);
            }
            finally
            {
                if (cnx != null) cnx.Close();
            }
        }

        public static List<Champ> getChampFromTable(string nomT, DbConnection c)
        {
            List<Champ> retour = new List<Champ>();
            if (c == null)
            {
                return retour;
            }
            using (DbCommand command = UtilDB.CreateCommand(c))
            {
                command.CommandText = "SELECT * FROM " + nomT + " WHERE 1=0";
                using (DbDataReader reader = command.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo))
                {
                    ReadOnlyCollection<DbColumn> schema = reader.GetColumnSchema();
                    foreach (DbColumn column in schema)
                    {
                        string type = column.DataTypeName ?? (column.DataType != null ? column.DataType.Name : string.Empty);
                        int size = column.ColumnSize ?? 10;
                        int precision = column.NumericPrecision ?? 0;
                        retour.Add(new Champ(column.ColumnName, type, size, precision));
                    }
                }
            }
            // Fidélité Java : ajout systématique de la colonne technique.
            if (nomT != null)
            {
                retour.Add(new Champ("nombrepargroupe", "NUMBER", 10, 0));
            }
            return retour;
        }
    }
}
