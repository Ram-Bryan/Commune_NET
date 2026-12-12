using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Reflection;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.GenUtil : recherche générique par position de colonnes
    /// (style EJB/DAL Java) sur une table donnée.
    ///
    /// Adaptations .NET :
    ///  - PreparedStatement -> DbCommand + DbParameter ;
    ///  - ResultSet -> DbDataReader ;
    ///  - java.lang.reflect.Field -> PropertyInfo.
    ///
    /// La pagination reprend la syntaxe Oracle du framework Java (ROWNUM).
    /// </summary>
    public abstract class GenUtil
    {
        internal string nomTable;
        internal string nomCle;
        internal int nbTuple;
        internal List<object> vect;
        internal string msgErreur;
        internal int nbChampaMapper;
        internal Champ[] champ;
        private string nomClasse = "";

        public GenUtil()
        {
        }

        public GenUtil(string nomtable, string nomClasse)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            utiliserChampBase();
        }

        public GenUtil(string nomtable, string nomClasse, DbConnection c)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            utiliserChampBase(c);
        }

        public GenUtil(string nomtable, string nomClasse, int nbCM)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            setNbChampaMapper(nbCM);
            utiliserChampBase();
        }

        public GenUtil(string table)
        {
            Table t = new Table(table);
            nomTable = t.getNomTable();
            champ = t.getChamp();
        }

        public GenUtil(string table, DbConnection c)
        {
            Table t = new Table(table, c);
            nomTable = t.getNomTable();
            champ = t.getChamp(c);
        }

        public void utiliserChampBase()
        {
            Table t = new Table(getNomTable());
            champ = t.getChamp();
        }

        public void utiliserChampBase(DbConnection c)
        {
            Table t = new Table(getNomTable(), c);
            champ = t.getChamp(c);
        }

        public virtual object findByPk(ClassMAPTable c)
        {
            return null;
        }

        public virtual object[] findByPk(string[] pk, ClassMAPTable c)
        {
            return null;
        }

        public void modifNomTable(string n)
        {
            nomTable = n;
        }

        public void utiliserChampClasse()
        {
            getChampFromClass();
        }

        public void getChampFromClass()
        {
            try
            {
                Type f = Type.GetType(getNomClasse());
                if (f == null)
                {
                    foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        f = asm.GetType(getNomClasse());
                        if (f != null)
                        {
                            break;
                        }
                    }
                }
                ClassMAPTable cmp = (ClassMAPTable)Activator.CreateInstance(f);
                PropertyInfo[] props = cmp.getFieldList();
                int nb = getNbChampaMapper() == 0 ? props.Length : getNbChampaMapper();
                champ = new Champ[nb];
                for (int j = 0; j < nb; j++)
                {
                    champ[j] = new Champ(props[j]);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }

        public void setChamp(Champ[] cham) { champ = cham; }
        public Champ[] getChamp() { return champ; }

        public void setNomTable(string obj)
        {
            Table t = new Table(obj);
            modifNomTable(t.getNomTable());
            if (champ == null)
            {
                if (string.IsNullOrEmpty(getNomClasse()))
                {
                    champ = t.getChamp();
                }
                else
                {
                    getChampFromClass();
                }
            }
        }

        public void setNomTable(string obj, DbConnection c)
        {
            Table t = new Table(obj, c);
            nomTable = t.getNomTable();
            if (champ == null)
            {
                if (string.IsNullOrEmpty(getNomClasse()))
                {
                    champ = t.getChamp(c);
                }
                else
                {
                    getChampFromClass();
                }
            }
        }

        public void setNomCle(string cle) { nomCle = cle; }
        public string getNomTable() { return nomTable; }
        public string getNomCle() { return nomCle; }

        public void setNomClasse(string nomClasse) { this.nomClasse = nomClasse; }
        public string getNomClasse() { return nomClasse; }
        public int getNbChampaMapper() { return nbChampaMapper; }
        public void setNbChampaMapper(int nbChampaMapper) { this.nbChampaMapper = nbChampaMapper; }

        // ------------------------------------------------------------------
        // Recherche
        // ------------------------------------------------------------------

        public object[] rechercher(string reference)
        {
            return rechercher(1, reference);
        }

        public object[] rechercherAll()
        {
            return rechercher(1, "%");
        }

        public object[] rechercher(string nomColonne, string type, object valeur)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                string sql = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " like ?";
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = sql;
                    AddParameter(cmd, type, valeur, 1);
                    using (DbDataReader rs = cmd.ExecuteReader())
                    {
                        return resultatGen(rs);
                    }
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("RechercheExecution11 par Reference " + s.Message);
                return null;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercher(int numChamp, object valeur, DbConnection c)
        {
            string nomColonne = champ[numChamp - 1].getNomColonne();
            string type = champ[numChamp - 1].getTypeColonne();
            string param = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " like ?";
            using (DbCommand cmd = UtilDB.CreateCommand(c))
            {
                cmd.CommandText = param;
                AddParameter(cmd, type, valeur, 1);
                using (DbDataReader rs = cmd.ExecuteReader())
                {
                    return resultatGen(rs);
                }
            }
        }

        public object[] rechercher(int numChamp, object valeur)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercher(numChamp, valeur, c);
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("RechercheExecution2222 par Reference " + s.Message);
                return null;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercher(int numChamp, object valeur, object valeurSup)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                string nomColonne = champ[numChamp - 1].getNomColonne();
                string type = champ[numChamp - 1].getTypeColonne();
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " <= ? and " + nomColonne + " >= ?";
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = param;
                    AddParameter(cmd, type, valeurSupe(valeur, valeurSup, true), 1);
                    AddParameter(cmd, type, valeurSupe(valeur, valeurSup, false), 2);
                    using (DbDataReader rs = cmd.ExecuteReader())
                    {
                        return resultatGen(rs);
                    }
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("RechercheExecution333 par Reference " + s.Message);
                return null;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        private static object valeurSupe(object valeur, object valeurSup, bool sup)
        {
            object ret = sup ? valeurSup : valeur;
            if (ret != null && ret.ToString() == "")
            {
                return "%";
            }
            return ret;
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int numPage)
        {
            return rechercher(numChamp, valeur, apresWhere, null, null, numPage);
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, DbConnection c, int[] numChampDaty, string[] daty, int numPage)
        {
            try
            {
                int nbParPage = Parametre.getNbParPage();
                int indiceInf = nbParPage * (numPage - 1);
                string param = "select * from (select apj_page.*, rownum apj_rn from (select " + getListeChampPage() + " from " + getNomTable()
                               + " where " + makeWhere(numChamp, valeur)
                               + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere
                               + ") apj_page where rownum <= " + (indiceInf + nbParPage) + ") where apj_rn > " + indiceInf;
                using (DbCommand cmd = preparerStatement(param, numChamp, valeur, c))
                using (DbDataReader rs = cmd.ExecuteReader())
                {
                    return resultatGen(rs);
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Erreur dans Recherche multicritere " + s.Message);
                return null;
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, int numPage)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage);
            }
            catch (Exception s)
            {
                Console.Error.WriteLine(s.Message);
                return null;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, int numPage)
        {
            return rechercher(numChamp, valeur, "", numPage);
        }

        public object[] rechercher(int[] numChamp, object[] valeur)
        {
            return rechercher(numChamp, valeur, "");
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercher(numChamp, valeur, apresWhere, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercherVect(int[] numChamp, object[] valeur, string apresWhere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercherVect(numChamp, valeur, apresWhere, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercherVect(int[] numChamp, object[] valeur, string apresWhere, DbConnection c)
        {
            using (DbDataReader rs = rechercherResult(numChamp, valeur, apresWhere, c))
            {
                List<object> v = resultToVect(rs);
                return resultatGen(v);
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, DbConnection c)
        {
            string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp, valeur) + " " + apresWhere;
            using (DbCommand cmd = preparerStatement(param, numChamp, valeur, c))
            using (DbDataReader rs = cmd.ExecuteReader())
            {
                return resultatGen(rs);
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, DbConnection c)
        {
            return rechercher(numChamp, valeur, "", c);
        }

        public DbDataReader rechercherResult(int[] numChamp, object[] valeur, string apresWhere, DbConnection c)
        {
            string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp) + " " + apresWhere;
            DbCommand cmd = preparerStatement(param, numChamp, valeur, c);
            return cmd.ExecuteReader();
        }

        public int calculNombreLigne(int[] numChamp, object[] valeur, string apresWhere)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return calculNombreLigne(numChamp, valeur, apresWhere, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int calculNombreLigne(int[] numChamp, object[] valeur, string apresWhere, DbConnection c)
        {
            string param = "SELECT count(*) FROM " + getNomTable() + " WHERE " + makeWhere(numChamp) + " " + apresWhere;
            using (DbCommand cmd = preparerStatement(param, numChamp, valeur, c))
            using (DbDataReader rs = cmd.ExecuteReader())
            {
                rs.Read();
                return Convert.ToInt32(rs.GetValue(0), Utilitaire.Utilitaire.INVARIANT);
            }
        }

        public string getListeChampPage()
        {
            return getListeChampPageInterne();
        }

        private string getListeChampPageInterne()
        {
            if (champ == null || champ.Length == 0)
            {
                return "*";
            }
            string retour = champ[0].getNomColonne();
            for (int i = 1; i < champ.Length; i++)
            {
                retour += "," + champ[i].getNomColonne();
            }
            return retour;
        }

        public string makeWhere(int[] numChamp, object[] val)
        {
            string retour = "UPPER(" + champ[numChamp[0] - 1].getNomColonne() + ") like UPPER(?)";
            for (int i = 1; i < numChamp.Length; i++)
            {
                string mot = val[i] == null ? null : val[i].ToString();
                if (string.IsNullOrEmpty(mot) || mot == "%")
                {
                    continue;
                }
                retour += " AND UPPER(" + champ[numChamp[i] - 1].getNomColonne() + ") like UPPER(?)";
            }
            return retour;
        }

        public string makeWhereIntervalle(int[] numChamp, string[] val)
        {
            string retour = "";
            if (numChamp == null || val == null)
            {
                return "";
            }
            val = Utilitaire.Utilitaire.remplacerNullParBlanc(val, "");
            for (int i = 0; i < numChamp.Length; i++)
            {
                if (val[2 * i].CompareTo("") > 0 && val[2 * i + 1].CompareTo("") == 0)
                {
                    retour += " AND " + champ[numChamp[i] - 1].getNomColonne() + " >= '" + val[2 * i] + "'";
                }
                if (val[2 * i].CompareTo("") == 0 && val[2 * i + 1].CompareTo("") > 0)
                {
                    retour += " AND " + champ[numChamp[i] - 1].getNomColonne() + " <= '" + val[2 * i + 1] + "'";
                }
                if (val[2 * i].CompareTo("") > 0 && val[2 * i + 1].CompareTo("") > 0)
                {
                    retour += " AND " + champ[numChamp[i] - 1].getNomColonne() + " >= '" + val[2 * i] + "' AND "
                              + champ[numChamp[i] - 1].getNomColonne() + " <= '" + val[2 * i + 1] + "'";
                }
            }
            return retour;
        }

        public string makeWhere(int[] numChamp)
        {
            string retour = "UPPER(" + champ[numChamp[0] - 1].getNomColonne() + ") like UPPER(?)";
            for (int i = 1; i < numChamp.Length; i++)
            {
                retour += " AND UPPER(" + champ[numChamp[i] - 1].getNomColonne() + ") like UPPER(?)";
            }
            return retour;
        }

        public List<object> resultToVect(DbDataReader rs)
        {
            List<object> result = new List<object>();
            while (rs.Read())
            {
                int nbColonne = rs.FieldCount;
                for (int i = 0; i < nbColonne; i++)
                {
                    result.Add(rs.IsDBNull(i) ? null : rs.GetValue(i));
                }
            }
            return result;
        }

        public virtual object[] resultatGen(List<object> v)
        {
            return null;
        }

        public abstract object[] resultatLimit(int numBloc, DbDataReader rs);

        public object[] rechercher(int[] numChamp, object[] valeur, int[] numChampDaty, string[] daty)
        {
            return rechercher(numChamp, valeur, "", numChampDaty, daty);
        }

        public string getColonneSomme(string[] listeCol)
        {
            if (listeCol == null || listeCol.Length == 0)
            {
                return "0";
            }
            string retour = "sum(" + listeCol[0] + ")";
            for (int i = 1; i < listeCol.Length; i++)
            {
                retour += ",sum(" + listeCol[i] + ")";
            }
            return retour;
        }

        public double[] calculSommeNombre(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, string[] nomColSomme)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return calculSommeNombre(numChamp, valeur, apresWhere, c, numChampDaty, daty, nomColSomme);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public double[] calculSommeNombre(int[] numChamp, object[] valeur, string apresWhere, DbConnection c, int[] numChampDaty, string[] daty, string[] nomColSomme)
        {
            string param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM " + getNomTable()
                           + " WHERE " + makeWhere(numChamp, valeur)
                           + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
            using (DbCommand cmd = preparerStatement(param, numChamp, valeur, c))
            using (DbDataReader rs = cmd.ExecuteReader())
            {
                double[] retour = nomColSomme == null ? new double[2] : new double[nomColSomme.Length + 1];
                if (rs.Read())
                {
                    int i = 0;
                    for (i = 0; i < retour.Length; i++)
                    {
                        retour[i] = rs.IsDBNull(i) ? 0.0 : rs.GetDouble(i);
                    }
                }
                return retour;
            }
        }

        public DbCommand preparerStatement(string param, int[] numChamp, object[] valeur, DbConnection c)
        {
            DbCommand st = UtilDB.CreateCommand(c);
            st.CommandText = param;
            int k = 0;
            for (int j = 0; j < valeur.Length; j++)
            {
                string type = champ[numChamp[j] - 1].getTypeColonne();
                object v = valeur[j];
                string sv = v == null ? null : v.ToString();
                if (IsText(type))
                {
                    if (string.IsNullOrEmpty(sv) || sv == "%")
                    {
                        if (j == 0)
                        {
                            AddRawParameter(st, "%");
                            k++;
                        }
                    }
                    else
                    {
                        AddRawParameter(st, sv);
                        k++;
                    }
                }
                else if (IsInteger(type))
                {
                    if (string.IsNullOrEmpty(sv) || sv == "%")
                    {
                        if (j == 0)
                        {
                            AddRawParameter(st, "%");
                            k++;
                        }
                    }
                    else
                    {
                        AddRawParameter(st, Utilitaire.Utilitaire.stringToInt(sv));
                        k++;
                    }
                }
                else if (IsFloat(type))
                {
                    if (string.IsNullOrEmpty(sv) || sv == "%")
                    {
                        if (j == 0)
                        {
                            AddRawParameter(st, "%");
                            k++;
                        }
                    }
                    else
                    {
                        AddRawParameter(st, Utilitaire.Utilitaire.stringToDouble(sv));
                        k++;
                    }
                }
                else if (IsDate(type))
                {
                    if (string.IsNullOrEmpty(sv) || sv == "%")
                    {
                        if (j == 0)
                        {
                            AddRawParameter(st, "%");
                            k++;
                        }
                        continue;
                    }
                    DateTime? d = Utilitaire.Utilitaire.stringDate("dd/MM/yyyy", sv);
                    AddRawParameter(st, (object)d ?? DBNull.Value);
                    k++;
                }
            }
            return st;
        }

        private static bool IsText(string type)
        {
            return type != null && (type.Equals("Varchar2", StringComparison.OrdinalIgnoreCase)
                || type.Equals("char", StringComparison.OrdinalIgnoreCase)
                || type.Equals("character varying", StringComparison.OrdinalIgnoreCase)
                || type.Equals("varchar", StringComparison.OrdinalIgnoreCase)
                || type.Equals("text", StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsInteger(string type)
        {
            return type != null && (type.Equals("Number", StringComparison.OrdinalIgnoreCase)
                || type.Equals("Counter", StringComparison.OrdinalIgnoreCase)
                || type.Equals("integer", StringComparison.OrdinalIgnoreCase)
                || type.Equals("smallint", StringComparison.OrdinalIgnoreCase)
                || type.Equals("bigint", StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsFloat(string type)
        {
            return type != null && (type.Equals("Float", StringComparison.OrdinalIgnoreCase)
                || type.Equals("real", StringComparison.OrdinalIgnoreCase)
                || type.Equals("double precision", StringComparison.OrdinalIgnoreCase)
                || type.Equals("decimal", StringComparison.OrdinalIgnoreCase)
                || type.Equals("numeric", StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsDate(string type)
        {
            return type != null && (type.Equals("Date", StringComparison.OrdinalIgnoreCase));
        }

        private static void AddRawParameter(DbCommand cmd, object value)
        {
            DbParameter p = cmd.CreateParameter();
            p.Value = value;
            cmd.Parameters.Add(p);
        }

        private static void AddParameter(DbCommand cmd, string type, object valeur, int position)
        {
            object v = valeur;
            if (IsText(type))
            {
                if (v == null || v.ToString() == "")
                {
                    v = "%";
                }
                AddRawParameter(cmd, v.ToString());
            }
            else if (IsInteger(type))
            {
                int n = v == null ? 0 : Utilitaire.Utilitaire.stringToInt(v.ToString());
                AddRawParameter(cmd, n != 0 ? (object)n : "%");
            }
            else if (IsFloat(type))
            {
                AddRawParameter(cmd, v == null ? (object)"%" : Utilitaire.Utilitaire.stringToDouble(v.ToString()));
            }
            else if (IsDate(type))
            {
                DateTime? d = v == null ? null : Utilitaire.Utilitaire.stringDate("dd/MM/yyyy", v.ToString());
                AddRawParameter(cmd, (object)d ?? DBNull.Value);
            }
            else
            {
                AddRawParameter(cmd, v ?? DBNull.Value);
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, DbConnection c, int[] numChampDaty, string[] daty)
        {
            string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp, valeur)
                           + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
            using (DbCommand cmd = preparerStatement(param, numChamp, valeur, c))
            using (DbDataReader rs = cmd.ExecuteReader())
            {
                return resultatGen(rs);
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, DbConnection c)
        {
            return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty);
        }

        public ResultatEtSomme rechercherPage(int[] numChamp, object[] valeur, string apresWhere, DbConnection c, int[] numChampDaty, string[] daty, int numPage, string[] nomColSom)
        {
            object[] ret = rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage);
            double[] sommeNombre = calculSommeNombre(numChamp, valeur, apresWhere, c, numChampDaty, daty, nomColSom);
            return new ResultatEtSomme(ret, sommeNombre);
        }

        public ResultatEtSomme rechercherPage(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, int numPage, string[] nomColSom)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return rechercherPage(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage, nomColSom);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public virtual object[] resultatGen(DbDataReader rs)
        {
            List<ClassMAPTable> v = new List<ClassMAPTable>();
            ClassMAPTable modele = null;
            try
            {
                Type cls = Type.GetType(getNomClasse());
                if (cls == null)
                {
                    foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        cls = asm.GetType(getNomClasse());
                        if (cls != null)
                        {
                            break;
                        }
                    }
                }
                modele = (ClassMAPTable)Activator.CreateInstance(cls);
                PropertyInfo[] fields = modele.getFieldList();
                while (rs.Read())
                {
                    ClassMAPTable obj = (ClassMAPTable)Activator.CreateInstance(cls);
                    obj.setNomTable(getNomTable());
                    for (int i = 0; i < fields.Length; i++)
                    {
                        PropertyInfo fld = fields[i];
                        int ord;
                        try
                        {
                            ord = rs.GetOrdinal(fld.Name);
                        }
                        catch
                        {
                            continue;
                        }
                        if (rs.IsDBNull(ord))
                        {
                            continue;
                        }
                        try
                        {
                            obj.setValChamp(fld, rs.GetValue(ord));
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine(ex.Message);
                        }
                    }
                    v.Add(obj);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            Type resultType = modele == null ? typeof(ClassMAPTable) : modele.GetType();
            object[] aret = (object[])Array.CreateInstance(resultType, v.Count);
            for (int i = 0; i < v.Count; i++)
            {
                aret[i] = v[i];
            }
            return aret;
        }

        public object setValField(object obj, PropertyInfo f, object value)
        {
            try
            {
                string nomMethode = "set" + Utilitaire.Utilitaire.convertDebutMajuscule(f.Name);
                MethodInfo method = obj.GetType().GetMethod(nomMethode, new Type[] { f.PropertyType });
                if (method == null)
                {
                    if (f.CanWrite)
                    {
                        f.SetValue(obj, value, null);
                    }
                    return null;
                }
                return method.Invoke(obj, new object[] { value });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
