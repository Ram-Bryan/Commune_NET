using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using ApjCore.Abstractions;
using ApjCore.Constante;
using ApjCore.Exceptions;
using ApjCore.Historique;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassMAPTable.
    ///
    /// C'est la classe racine du framework Java. Elle fournit :
    ///  - la réflexion sur les colonnes/propriétés ;
    ///  - la génération des clés primaires (séquences) ;
    ///  - les opérations CRUD SQL (INSERT / UPDATE / DELETE) ;
    ///  - le mapping des types Java vers SQL.
    ///
    /// Adaptations .NET :
    ///  - java.lang.reflect.Field -> System.Reflection.PropertyInfo ;
    ///  - java.sql.Connection -> System.Data.Common.DbConnection ;
    ///  - java.sql.Statement -> System.Data.Common.DbCommand ;
    ///  - java.sql.ResultSet -> System.Data.Common.DbDataReader.
    /// </summary>
    public abstract class ClassMAPTable
    {
        // Constantes de type (identiques au bytecode Java).
        internal const int TYPE_CLASS_MAP_BOOLEAN = 0;
        internal const int TYPE_CLASS_MAP_BYTE = 1;
        internal const int TYPE_CLASS_MAP_SHORT = 2;
        internal const int TYPE_CLASS_MAP_INT = 3;
        internal const int TYPE_CLASS_MAP_LONG = 4;
        internal const int TYPE_CLASS_MAP_FLOAT = 5;
        internal const int TYPE_CLASS_MAP_DOUBLE = 6;
        internal const int TYPE_CLASS_MAP_STRING = 10;
        internal const int TYPE_CLASS_MAP_WBYTE = 11;
        internal const int TYPE_CLASS_MAP_WSHORT = 12;
        internal const int TYPE_CLASS_MAP_WINT = 13;
        internal const int TYPE_CLASS_MAP_WLONG = 14;
        internal const int TYPE_CLASS_MAP_WFLOAT = 15;
        internal const int TYPE_CLASS_MAP_WDOUBLE = 16;
        internal const int TYPE_CLASS_MAP_DATE = 21;
        internal const int TYPE_CLASS_MAP_TIME = 22;
        internal const int TYPE_CLASS_MAP_BLOB = 31;
        internal const int TYPE_CLASS_MAP_CLOB = 32;
        internal const int TYPE_CLASS_MAP_INTEGER = 33;
        internal const int TYPE_CLASS_MAP_TIMESTAMP = 35;

        internal string nomChampDatyDuplique;
        internal string nomChampTotalPrev;
        internal string sensPrev;
        internal bool estIndexable;
        internal string attrMere;
        internal string classMere;
        internal IUserEjb userEJB;
        internal IUserEjbBean userEJBBean;
        internal DateTime? dateHistoriqueValeur;
        internal string idHistoriqueValeur;
        internal int nombreApresVirgule;
        internal string requete;
        internal string actionValidation;
        internal string motsClesss;
        internal Dictionary<string, string[]> paramsMultiple;
        internal HashSet<string> attributsRecherchePrecis;
        internal string messageNotif;
        internal string notifAWhere;
        internal string fichierUploadInsert;
        internal string fichierUploadInsertData;
        internal string fichierUploadInsertName;
        internal string nomTableHistoriqueValeur;

        internal string nomTable;
        internal ArrayList champ;
        internal int nombreChamp;
        internal Type cls;
        internal string INDICE_PK = "EX";
        internal string nomProcedureSequence = "GetSeqExecutions";
        internal int longuerClePrimaire = 6;
        internal string nomTableSelect;
        private string mode = "modif";
        private string columnlibelle;
        private bool groupee;
        private int nombrepargroupe;
        internal string nomSequenceDirecte;
        internal bool estHistorise;
        internal string memo = string.Empty;
        internal string histoSync = string.Empty;
        private readonly HashSet<string> attributsRecherche = new HashSet<string>();

        protected ClassMAPTable()
        {
            setNombreChamp();
        }

        // ------------------------------------------------------------------
        // Propriétés / configuration
        // ------------------------------------------------------------------

        public bool getIsMirroring()
        {
            return false;
        }

        public string getFichierUploadInsertData() { return fichierUploadInsertData; }
        public void setFichierUploadInsertData(string value) { fichierUploadInsertData = value; }
        public string getFichierUploadInsertName() { return fichierUploadInsertName; }
        public void setFichierUploadInsertName(string value) { fichierUploadInsertName = value; }
        public string getFichierUploadInsert() { return fichierUploadInsert; }
        public void setFichierUploadInsert(string value) { fichierUploadInsert = value; }

        public string getGroupeTable()
        {
            string retour = (string)ListeColonneTable.getClasseEtPackage()[getClassName()];
            if (string.IsNullOrEmpty(retour) && GetType().Namespace != null)
            {
                return GetType().Namespace;
            }
            return retour;
        }

        public bool estDansleGroupeTable(string groupeTable)
        {
            string gp = getGroupeTable();
            return gp != null && gp.IndexOf(groupeTable, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public IUserEjb getUserEJB() { return userEJB; }
        public void setUserEJB(IUserEjb value) { userEJB = value; }
        public string getMessageNotif() { return messageNotif; }
        public void setMessageNotif(string value) { messageNotif = value; }
        public string getNotifAWhere() { return notifAWhere; }
        public void setNotifAWhere(string value) { notifAWhere = value; }
        public Dictionary<string, string[]> getParamsMultiple() { return paramsMultiple; }
        public void setParamsMultiple(Dictionary<string, string[]> value) { paramsMultiple = value; }

        public void addAttributRecherchePrecis(string nomAttribut)
        {
            string nomNormalise = normaliserNomAttributRecherchePrecis(nomAttribut);
            if (nomNormalise == null) return;
            attributsRecherche.Add(nomNormalise);
        }

        public bool isRecherchePrecis(string nomAttribut)
        {
            string nomNormalise = normaliserNomAttributRecherchePrecis(nomAttribut);
            return nomNormalise != null && attributsRecherche.Contains(nomNormalise);
        }

        public HashSet<string> getAttributsRecherchePrecis() { return attributsRecherche; }

        private string normaliserNomAttributRecherchePrecis(string nomAttribut)
        {
            if (nomAttribut == null) return null;
            string nomNormalise = nomAttribut.Trim().ToLowerInvariant();
            return nomNormalise.Length == 0 ? null : nomNormalise;
        }

        public string getMotsClesss() { return motsClesss; }
        public void setMotsClesss(string value) { motsClesss = value; }
        public string getActionValidation() { return actionValidation; }
        public void setActionValidation(string action) { actionValidation = action; }
        public string getRequete() { return requete; }
        public void setRequete(string value) { requete = value; }
        public int getNombreApresVirgule() { return nombreApresVirgule; }
        public void setNombreApresVirgule(int value) { nombreApresVirgule = value; }
        public bool isEstIndexable() { return estIndexable; }
        public bool isGroupee() { return groupee; }
        public bool isEstHistorise() { return estHistorise; }
        public string getIdHistoriqueValeur() { return idHistoriqueValeur; }
        public void setHistoSync(string value) { histoSync = value ?? string.Empty; }
        public string getHistoSync() { return histoSync; }
        public void setIdHistoriqueValeur(string value) { idHistoriqueValeur = value; }
        public IUserEjbBean getUserEJBBean() { return userEJBBean; }
        public void setUserEJBBean(IUserEjbBean value) { userEJBBean = value; }
        public string getNomChampTotalPrev() { return nomChampTotalPrev; }
        public virtual bool getEstIndexable() { return estIndexable; }
        public void setEstIndexable(bool value) { estIndexable = value; }
        public DateTime? getDateHistoriqueValeur() { return dateHistoriqueValeur; }
        public void setDateHistoriqueValeur(DateTime? value) { dateHistoriqueValeur = value; }
        public void setNomChampTotalPrev(string value) { nomChampTotalPrev = value; }
        public string getSensPrev() { return sensPrev; }
        public void setSensPrev(string value) { sensPrev = value; }
        public string getNomChampDatyDuplique() { return nomChampDatyDuplique; }
        public void setNomChampDatyDuplique(string value) { nomChampDatyDuplique = value; }

        public virtual bool isSynchro()
        {
            return false;
        }

        public virtual string getNomTableHistoriqueValeur() { return nomTableHistoriqueValeur; }
        public void setNomTableHistoriqueValeur(string value) { nomTableHistoriqueValeur = value; }

        public string getMode() { return mode; }
        public void setMode(string value) { mode = value; }
        public string getNomTableSelect() { return string.IsNullOrEmpty(nomTableSelect) ? getNomTable() : nomTableSelect; }
        public void setNomTableSelect(string value) { nomTableSelect = value; }
        public string getNomProcedureSequence() { return nomProcedureSequence; }
        public void setNomProcedureSequence(string seq) { nomProcedureSequence = seq; }
        public int getLonguerClePrimaire() { return longuerClePrimaire; }
        public string getINDICE_PK() { return INDICE_PK; }
        public void setINDICE_PK(string value) { INDICE_PK = value; }
        public string getColumnlibelle() { return columnlibelle; }
        public void setColumnlibelle(string value) { columnlibelle = value; }
        public ArrayList getChamp() { return champ; }
        public void setChamp(ArrayList value) { champ = value; }
        public string getMemo() { return memo; }
        public void setMemo(string value) { memo = value; }
        public bool getEstHistorise() { return estHistorise; }
        public void setEstHistorise(bool value) { estHistorise = value; }
        public string getNomSequenceDirecte() { return nomSequenceDirecte; }
        public void setNomSequenceDirecte(string value) { nomSequenceDirecte = value; }
        public void setNomSequenceDirecte(string value, string indicePK)
        {
            nomSequenceDirecte = value;
            INDICE_PK = indicePK;
        }
        public int getNombrepargroupe() { return nombrepargroupe; }
        public void setNombrepargroupe(int value) { nombrepargroupe = value; }
        public Type getCls() { return cls; }
        public void setCls(Type value) { cls = value; }
        public bool getGroupee() { return groupee; }
        public void setGroupee(bool value) { groupee = value; }
        public string getAttrMere() { return attrMere; }
        public void setAttrMere(string value) { attrMere = value; }
        public string getClassMere() { return classMere; }
        public void setClassMere(string value) { classMere = value; }

        // ------------------------------------------------------------------
        // Réflexion / colonnes
        // ------------------------------------------------------------------

        public virtual string getNomTable()
        {
            if (nomTable == null)
            {
                if (nomTableSelect == null)
                {
                    return getClassName();
                }
                return nomTableSelect.Trim();
            }
            return nomTable.Trim();
        }

        public virtual void setNomTable(string table)
        {
            if (!string.IsNullOrEmpty(table))
            {
                nomTable = table;
            }
        }

        public abstract string getTuppleID();
        public abstract string getAttributIDName();

        public string getClassName()
        {
            return GetType().FullName;
        }

        public virtual string getValColLibelle()
        {
            return columnlibelle;
        }

        public void setValColLibelle(string columnlib)
        {
            columnlibelle = columnlib;
        }

        public PropertyInfo[] getFieldList()
        {
            return ListeColonneTable.getFieldListeHeritage(this);
        }

        public void setNombreChamp()
        {
            nombreChamp = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length;
        }

        public void setNombreChamp(int nouveau)
        {
            nombreChamp = nouveau;
        }

        public void setFieldList()
        {
            try
            {
                cls = GetType();
                PropertyInfo[] fieldlist = cls.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                champ = new ArrayList();
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    champ.Add(fieldlist[i]);
                }
                nombreChamp = fieldlist.Length;
            }
            catch
            {
                // empty catch fidèle au Java
            }
        }

        public void setFieldList(PropertyInfo property)
        {
            if (champ == null) champ = new ArrayList();
            champ.Add(property);
            nombreChamp++;
        }

        protected int getTypeMAPField(PropertyInfo fld)
        {
            Type type = Nullable.GetUnderlyingType(fld.PropertyType) ?? fld.PropertyType;
            if (type == typeof(bool)) return TYPE_CLASS_MAP_BOOLEAN;
            if (type == typeof(byte)) return TYPE_CLASS_MAP_BYTE;
            if (type == typeof(short)) return TYPE_CLASS_MAP_SHORT;
            if (type == typeof(int)) return TYPE_CLASS_MAP_INT;
            if (type == typeof(long)) return TYPE_CLASS_MAP_LONG;
            if (type == typeof(float)) return TYPE_CLASS_MAP_FLOAT;
            if (type == typeof(double)) return TYPE_CLASS_MAP_DOUBLE;
            if (type == typeof(decimal)) return TYPE_CLASS_MAP_DOUBLE;
            if (type == typeof(string) || type == typeof(char)) return TYPE_CLASS_MAP_STRING;
            if (type == typeof(DateTime)) return TYPE_CLASS_MAP_DATE;
            if (type == typeof(TimeSpan)) return TYPE_CLASS_MAP_TIME;
            if (type == typeof(byte[])) return TYPE_CLASS_MAP_BLOB;
            if (type == typeof(Stream)) return TYPE_CLASS_MAP_BLOB;
            return -1;
        }

        public int getNombreChamp() { return nombreChamp; }

        public void preparePk(string indicePK, string fonct)
        {
            setIndicePk(indicePK);
            setNomProcedureSequence(fonct);
        }

        public void setIndicePk(string indice)
        {
            INDICE_PK = indice;
        }

        public void setLonguerClePrimaire(int longueur)
        {
            if (longueur > 0) longuerClePrimaire = longueur;
        }

        // ------------------------------------------------------------------
        // Clés primaires
        // ------------------------------------------------------------------

        public virtual string makePK(DbConnection c)
        {
            int maxSeq = Utilitaire.Utilitaire.getMaxSeq(nomProcedureSequence, c);
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            if (isSynchro())
            {
                return INDICE_PK + nombre + Utilitaire.Utilitaire.heureCouranteHMSSansSeparateur();
            }
            return INDICE_PK + nombre;
        }

        public virtual void construirePK(DbConnection c)
        {
            setTuppleId(makePK(c));
        }

        public virtual void controler(DbConnection c) { }
        public virtual void controlerCloture(DbConnection c) { }
        public virtual void controlerUpdate(DbConnection c) { }
        public virtual void controlerDelete(DbConnection c) { }
        public virtual void controlerBatch(DbCommand st) { }
        public virtual void controlerUpdateBatch(DbCommand st) { }
        public virtual void controlerClotureBatch(DbCommand st) { }

        public void setTuppleId(string val)
        {
            setValChamp(getAttributIDName(), val);
        }

        public string makePK()
        {
            int maxSeq = Utilitaire.Utilitaire.getMaxSeq(nomProcedureSequence);
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            if (isSynchro())
            {
                return INDICE_PK + nombre + Utilitaire.Utilitaire.heureCouranteHMSSansSeparateur();
            }
            return INDICE_PK + nombre;
        }

        public string makePK(string indicePK, string fonct)
        {
            preparePk(indicePK, fonct);
            return makePK();
        }

        public string makePKCFin(string daty)
        {
            int maxSeq = getMaxColonneFactFin(daty) + 1;
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            return INDICE_PK + nombre;
        }

        public string makePKCFinEntite(string daty, string entite)
        {
            int maxSeq = getMaxColonneFactFinEntite(daty, entite) + 1;
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            return INDICE_PK + nombre;
        }

        public string makePKCFinEntite(string daty, string entite, DbConnection c)
        {
            int maxSeq = getMaxColonneFactFinEntite(daty, entite, c) + 1;
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            return INDICE_PK + nombre;
        }

        public string makePKCFinEntiteProforma(string daty, string entite)
        {
            int maxSeq = getMaxColonneFactFinEntiteProforma(daty, entite) + 1;
            string nombre = Utilitaire.Utilitaire.completerInt(longuerClePrimaire, maxSeq);
            return INDICE_PK + nombre;
        }

        // ------------------------------------------------------------------
        // Accès aux valeurs par réflexion
        // ------------------------------------------------------------------

        public void setValChamp(string nomChamp, object valeur)
        {
            PropertyInfo f = getFieldByName(nomChamp);
            if (f == null)
            {
                throw new ClassMAPTableException("Champ introuvable : " + nomChamp + " dans " + getClassName());
            }
            setValChamp(f, valeur);
        }

        public void setValChamp(PropertyInfo f, object valeur)
        {
            if (f == null || !f.CanWrite)
            {
                return;
            }
            f.SetValue(this, convertValue(f.PropertyType, valeur), null);
        }

        private static object convertValue(Type targetType, object valeur)
        {
            Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (valeur == null)
            {
                return targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null
                    ? Activator.CreateInstance(targetType)
                    : null;
            }
            if (targetType.IsAssignableFrom(valeur.GetType()))
            {
                return valeur;
            }
            string text = valeur as string;
            if (type == typeof(string))
            {
                if (text == null) text = valeur.ToString();
                if (string.Equals(text, "null", StringComparison.OrdinalIgnoreCase) || text.Trim().Length == 0)
                {
                    return null;
                }
                return text;
            }
            if (type == typeof(int)) return Utilitaire.Utilitaire.stringToInt(text ?? valeur.ToString());
            if (type == typeof(long)) return Utilitaire.Utilitaire.stringToLong(text ?? valeur.ToString());
            if (type == typeof(double)) return Utilitaire.Utilitaire.stringToDouble(text ?? valeur.ToString());
            if (type == typeof(float)) return Utilitaire.Utilitaire.stringToFloat(text ?? valeur.ToString());
            if (type == typeof(decimal)) return (decimal)Utilitaire.Utilitaire.stringToDouble(text ?? valeur.ToString());
            if (type == typeof(bool)) return bool.Parse(text ?? valeur.ToString());
            if (type == typeof(DateTime))
            {
                DateTime? d = text != null ? Utilitaire.Utilitaire.stringDate(text) : (valeur is DateTime ? (DateTime)valeur : (DateTime?)null);
                return d ?? (object)null;
            }
            if (type == typeof(TimeSpan) && valeur is DateTime)
            {
                return ((DateTime)valeur).TimeOfDay;
            }
            try
            {
                return Convert.ChangeType(valeur, type, CultureInfo.InvariantCulture);
            }
            catch
            {
                return valeur;
            }
        }

        public virtual PropertyInfo getFieldByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Type type = GetType();
            while (type != null)
            {
                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                        || property.Name.Equals("get" + Utilitaire.Utilitaire.convertDebutMajuscule(name), StringComparison.OrdinalIgnoreCase))
                    {
                        return property;
                    }
                }
                type = type.BaseType;
            }
            return null;
        }

        public object getValField(PropertyInfo f)
        {
            return f == null ? null : f.GetValue(this, null);
        }

        public string getValInsert(string nomCol)
        {
            PropertyInfo f = getFieldByName(nomCol);
            object value = getValField(f);
            if (value == null) return null;
            if (value is DateTime) return Utilitaire.Utilitaire.formatterDaty((DateTime)value);
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        public object getValeur(int numColonne)
        {
            PropertyInfo[] fields = getFieldList();
            return numColonne >= 0 && numColonne < fields.Length ? getValField(fields[numColonne]) : null;
        }

        public object getValeur(string nomChamp)
        {
            return getValField(getFieldByName(nomChamp));
        }

        public int compareTo(ClassMAPTable c, string nomChamp)
        {
            object a = getValeur(nomChamp);
            object b = c.getValeur(nomChamp);
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;
            if (a is IComparable && a.GetType() == b.GetType())
            {
                return ((IComparable)a).CompareTo(b);
            }
            return string.Compare(Convert.ToString(a, CultureInfo.InvariantCulture), Convert.ToString(b, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);
        }

        public void genererPKInterne()
        {
            string nomMethode = "set" + Utilitaire.Utilitaire.convertDebutMajuscule(getAttributIDName());
            PropertyInfo property = getFieldByName(getAttributIDName());
            if (property != null)
            {
                setValChamp(property, makePK());
            }
        }

        // ------------------------------------------------------------------
        // Génération SQL
        // ------------------------------------------------------------------

        public string getListeChampAInserer(DbConnection c)
        {
            Champ[] listeC = ListeColonneTable.getFromListe(this, c);
            StringBuilder retour = new StringBuilder("(");
            for (int i = 0; i < listeC.Length; i++)
            {
                retour.Append(listeC[i].getNomColonne());
                retour.Append(i < listeC.Length - 1 ? "," : ")");
            }
            if (listeC.Length == 0) retour.Append(")");
            return retour.ToString();
        }

        public string getComandeInsert(DbConnection c)
        {
            Champ[] listeC = ListeColonneTable.getFromListe(this, c);
            if (listeC.Length == 0) return string.Empty;
            StringBuilder comande = new StringBuilder();
            comande.Append("insert into ").Append(getNomTable()).Append(' ').Append(getListeChampAInserer(c)).Append(" values (");
            for (int i = 0; i < listeC.Length; i++)
            {
                if (i > 0) comande.Append(',');
                object value = getValeur(listeC[i].getNomColonne());
                if (value == null)
                {
                    comande.Append(" null ");
                    continue;
                }
                string valeurInsert = value.ToString();
                if (value is DateTime)
                {
                    valeurInsert = "'" + Utilitaire.Utilitaire.formatterDatySql((DateTime)value) + "'";
                }
                else if (listeC[i].getTypeColonne() != null && listeC[i].getTypeColonne().Contains("char"))
                {
                    valeurInsert = "'" + valeurInsert.Replace("'", "''") + "'";
                }
                comande.Append(valeurInsert);
            }
            comande.Append(" )");
            return comande.ToString();
        }

        public string getComandeUpdate(DbConnection cDb)
        {
            StringBuilder retour = new StringBuilder();
            retour.Append("update ").Append(getNomTable()).Append(" set ");
            PropertyInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
            for (int i = 0; i < fieldlist.Length; i++)
            {
                PropertyInfo fld = fieldlist[i];
                retour.Append(fld.Name).Append(" = ").Append(sqlLiteral(getValField(fld)));
                if (i + 1 < fieldlist.Length) retour.Append(", ");
            }
            retour.Append(" where ").Append(getAttributIDName()).Append("='").Append(getTuppleID()).Append("'");
            return retour.ToString();
        }

        private static string sqlLiteral(object value)
        {
            if (value == null) return "''";
            if (value is DateTime) return "'" + Utilitaire.Utilitaire.formatterDatySql((DateTime)value) + "'";
            if (value is bool) return "'" + value.ToString().ToLowerInvariant() + "'";
            if (value is int || value is long || value is short || value is byte || value is float || value is double || value is decimal)
            {
                return Convert.ToString(value, CultureInfo.InvariantCulture);
            }
            return "'" + Utilitaire.Utilitaire.champNull(Convert.ToString(value, CultureInfo.InvariantCulture)).Replace("'", "`") + "'";
        }

        // ------------------------------------------------------------------
        // CRUD
        // ------------------------------------------------------------------

        public int deleteToTableWithHisto(string refUser, DbConnection con)
        {
            string temps = refUser;
            if (refUser != null && refUser.Contains("/"))
            {
                refUser = Utilitaire.Utilitaire.split(refUser, "/")[0];
            }
            controlerDelete(con);
            MapHistorique histo = new MapHistorique(getNomTable(), "Suppression par " + temps, refUser, getTuppleID());
            histo.setObjet(getClassName());
            int r = deleteToTable(con);
            if (r >= 1)
            {
                histo.insertToTable(con);
            }
            return r;
        }

        public int deleteToTableWithHisto(string refUser)
        {
            DbConnection con = null;
            try
            {
                con = new UtilDB().GetConn();
                int r = deleteToTableWithHisto(refUser, con);
                return r;
            }
            finally
            {
                if (con != null) con.Close();
            }
        }

        public int deleteToTable(DbConnection cDb)
        {
            string tableName = getNomTable();
            string sqlQry = "DELETE FROM " + tableName + " WHERE " + getAttributIDName() + " = '" + getTuppleID() + "'";
            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sqlQry;
                int retoure = stmt.ExecuteNonQuery();
                saveSynchronisation(isSynchro(), cDb, retoure, "DELETE", sqlQry);
                return retoure;
            }
        }

        public int deleteToTable(string where, DbConnection cDb)
        {
            string sqlQry = "DELETE FROM " + getNomTable() + " WHERE " + where;
            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sqlQry;
                return stmt.ExecuteNonQuery();
            }
        }

        public int deleteToTableGroupe(DbConnection cDb)
        {
            string sqlQry = "DELETE FROM " + getNomTable() + " WHERE " + CGenUtil.makeWhere(this);
            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sqlQry;
                return stmt.ExecuteNonQuery();
            }
        }

        public int deleteToTable()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return deleteToTable(c);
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

        public int deleteToTable(ClassMAPTable histo)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                histo.insertToTable(c);
                int r = deleteToTable(c);
                return r;
            }
            catch (Exception e)
            {
                throw new ErreurDAO("ERREUR deleteToTable " + e.Message, e);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int updateToTable(DbConnection cDb)
        {
            PropertyInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
            if (fieldlist.Length == 0)
            {
                throw new Exception("Aucune colonne à mettre à jour pour " + getNomTable());
            }
            StringBuilder sql = new StringBuilder("UPDATE ");
            sql.Append(getNomTable()).Append(" SET ");
            for (int i = 0; i < fieldlist.Length; i++)
            {
                sql.Append(fieldlist[i].Name).Append(" = ?");
                if (i + 1 < fieldlist.Length) sql.Append(", ");
            }
            sql.Append(" WHERE ").Append(getAttributIDName()).Append(" = ?");

            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sql.ToString();
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    addParameter(stmt, fieldlist[i], getValField(fieldlist[i]));
                }
                addParameter(stmt, getAttributIDName(), getTuppleID());
                int retour = stmt.ExecuteNonQuery();
                if (retour == 0)
                {
                    throw new Exception("Erreur modification dans la table");
                }
                saveSynchronisation(isSynchro(), cDb, retour, "UPDATE", sql.ToString());
                return retour;
            }
        }

        public int updateToTable(string apresSet, DbConnection cDb)
        {
            string sqlQry = "UPDATE " + getNomTable() + " SET " + apresSet;
            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sqlQry;
                int retour = stmt.ExecuteNonQuery();
                if (retour == 0)
                {
                    throw new Exception("Erreur modification dans la table");
                }
                saveSynchronisation(isSynchro(), cDb, retour, "UPDATE", sqlQry);
                return retour;
            }
        }

        public int updateToTableMultiple(string col, string valCol, string[] id, DbConnection c)
        {
            string apresSet = col + "='" + valCol + "'";
            string aWhere = Utilitaire.Utilitaire.tabToString(id, "'", ",");
            return updateToTable(apresSet + " where id in(" + aWhere + ")", c);
        }

        public int updateToTableMultiple(string col, string valCol, string[] id, string apresWhere, DbConnection c)
        {
            string apresSet = col + "='" + valCol + "'";
            string aWhere = Utilitaire.Utilitaire.tabToString(id, "'", ",");
            if (apresWhere == null) apresWhere = string.Empty;
            return updateToTable(apresSet + " where id in(" + aWhere + ") " + apresWhere, c);
        }

        public int updateToTableMultiple(string col, DateTime? date, string[] id, DbConnection c)
        {
            string apresSet = col + "=TO_TIMESTAMP('" + date + "','YYYY-MM-DD HH24:MI:SS:FF')";
            string aWhere = Utilitaire.Utilitaire.tabToString(id, "'", ",");
            return updateToTable(apresSet + " where id in(" + aWhere + ")", c);
        }

        public int updateToTableMultiple(string col, DateTime? date, string[] id, string apresWhere, DbConnection c)
        {
            string apresSet = col + "=TO_TIMESTAMP('" + date + "','YYYY-MM-DD HH24:MI:SS:FF')";
            string aWhere = Utilitaire.Utilitaire.tabToString(id, "'", ",");
            if (apresWhere == null) apresWhere = string.Empty;
            return updateToTable(apresSet + " where id in(" + aWhere + ") " + apresWhere, c);
        }

        public int updateToTable(string nomAttributValeur, string valeur, string nomAttributFiltre, string[] valeurFiltre, DbConnection cDb)
        {
            string apresSet = nomAttributValeur + "='" + valeur + "' where " + nomAttributFiltre + " in (" +
                              Utilitaire.Utilitaire.tabToString(valeurFiltre, "'", ",") + ")";
            return updateToTable(apresSet, cDb);
        }

        public int updateToTableDirecte(string req, DbConnection c)
        {
            using (DbCommand command = UtilDB.CreateCommand(c))
            {
                command.CommandText = req;
                return command.ExecuteNonQuery();
            }
        }

        public int executeWithRequete(string requete, DbConnection cDb)
        {
            using (DbCommand command = UtilDB.CreateCommand(cDb))
            {
                command.CommandText = requete;
                return command.ExecuteNonQuery();
            }
        }

        public int upDateToTable()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return updateToTable(c);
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

        public int insertToTable(DbConnection cDb)
        {
            if (string.IsNullOrEmpty(getTuppleID()) || getTuppleID().Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                construirePK(cDb);
            }

            if (this is ClassUser)
            {
                ClassUser user = (ClassUser)this;
                if (string.IsNullOrEmpty(user.getIduser()))
                {
                    user.setIduser("0");
                }
            }

            PropertyInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
            if (fieldlist.Length == 0)
            {
                throw new Exception("Aucune colonne à insérer pour " + getNomTable());
            }

            StringBuilder sql = new StringBuilder("INSERT INTO ");
            sql.Append(getNomTable()).Append(" ( ");
            for (int i = 0; i < fieldlist.Length; i++)
            {
                sql.Append(fieldlist[i].Name);
                if (i + 1 < fieldlist.Length) sql.Append(", ");
            }
            sql.Append(" ) VALUES ( ");
            for (int i = 0; i < fieldlist.Length; i++)
            {
                sql.Append('?');
                if (i + 1 < fieldlist.Length) sql.Append(", ");
            }
            sql.Append(" ) ");

            using (DbCommand stmt = UtilDB.CreateCommand(cDb))
            {
                stmt.CommandText = sql.ToString();
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    addParameter(stmt, fieldlist[i], getValField(fieldlist[i]));
                }
                string tableCourante = getNomTable();
                bool debugActe = string.Equals(tableCourante, "acte", StringComparison.OrdinalIgnoreCase);
                bool debugActePersonne = string.Equals(tableCourante, "acte_personne", StringComparison.OrdinalIgnoreCase);
                if (debugActe || debugActePersonne)
                {
                    string prefixeLog = debugActe ? "[ACTE-INSERT]" : "[ACTE-PERSONNE-INSERT]";
                    Console.Error.WriteLine(prefixeLog + " SQL: " + stmt.CommandText);
                    for (int i = 0; i < fieldlist.Length; i++)
                    {
                        DbParameter parameter = (DbParameter)stmt.Parameters[i];
                        object value = parameter.Value;
                        bool isNull = value == null || value == DBNull.Value;
                        string detail = debugActe && string.Equals(fieldlist[i].Name, "idtypeacte", StringComparison.OrdinalIgnoreCase)
                            ? (isNull ? "NULL" : Convert.ToString(value, CultureInfo.InvariantCulture))
                            : (isNull ? "NULL" : "<present>");
                        Console.Error.WriteLine($"{prefixeLog} {parameter.ParameterName} {fieldlist[i].Name}={detail}");
                    }
                }
                int retour = stmt.ExecuteNonQuery();
                if (retour == 0)
                {
                    throw new Exception("Erreur insertion dans la table ");
                }
                saveSynchronisation(isSynchro(), cDb, retour, "INSERT", sql.ToString());
                return retour;
            }
        }

        public int insertToTable(ClassMAPTable histo, DbConnection c)
        {
            int i = insertToTable(c);
            return histo.insertToTable(c);
        }

        public int insertToTable(ClassMAPTable histo)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return insertToTable(histo, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int insertToTable()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return insertToTable(c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int insertToTableWithId(DbConnection cDb)
        {
            return insertToTable(cDb);
        }

        public int insertToTableWithHisto(string refUser, DbConnection c)
        {
            MapHistorique histo = new MapHistorique(getNomTable(), "Insertion par " + refUser, refUser, getTuppleID());
            histo.setObjet(getClassName());
            return insertToTable(histo, c);
        }

        public int insertToTableWithHisto(string refUser)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return insertToTableWithHisto(refUser, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int updateToTableWithHisto(string refUser, DbConnection c)
        {
            string temps = refUser;
            if (refUser != null && refUser.Contains("/"))
            {
                refUser = Utilitaire.Utilitaire.split(refUser, "/")[0];
            }
            MapHistorique histo = new MapHistorique(getNomTable(), "Modification par " + temps, refUser, getTuppleID());
            histo.setObjet(getClassName());
            int r = updateToTable(c);
            if (r >= 1)
            {
                histo.insertToTable(c);
            }
            return r;
        }

        public int updateToTableWithHisto(string refUser)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return updateToTableWithHisto(refUser, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public int updateToTableWithHisto(ClassMAPTable histo, DbConnection c)
        {
            int r = updateToTable(c);
            if (r >= 1) histo.insertToTable(c);
            return r;
        }

        public int updateToTableWithHisto(ClassMAPTable histo)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return updateToTableWithHisto(histo, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public void saveSynchronisation(bool isMirroring, DbConnection c, int retour, string action, string requette)
        {
            // Le mécanisme REQUETE_A_ENVOYER est conservé à l'identique uniquement si activé.
            if (!isMirroring || retour != 1) return;
            string tableName = getNomTable();
            if (tableName.Equals("REQUETE_A_ENVOYER", StringComparison.Ordinal) ||
                tableName.Equals("HISTORIQUE", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                using (DbCommand cmd = UtilDB.CreateCommand(c))
                {
                    cmd.CommandText = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES ('RQ'||getSeqRequeteAEnvoyer,?,?,?,?,?,null)";
                    addRawParameter(cmd, "INSERT");
                    addRawParameter(cmd, tableName);
                    addRawParameter(cmd, requette);
                    addRawParameter(cmd, DateTime.Today);
                    addRawParameter(cmd, Utilitaire.Utilitaire.heureCourante());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Log.Warn("saveSynchronisation : " + ex.Message, ex);
            }
        }

        private static void addRawParameter(DbCommand cmd, object value)
        {
            DbParameter p = cmd.CreateParameter();
            p.ParameterName = "p" + cmd.Parameters.Count;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }

        private static void addParameter(DbCommand cmd, PropertyInfo property, object value)
        {
            DbParameter p = cmd.CreateParameter();
            p.ParameterName = "p" + cmd.Parameters.Count;
            Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            if (type == typeof(string)) p.DbType = DbType.String;
            else if (type == typeof(int)) p.DbType = DbType.Int32;
            else if (type == typeof(long)) p.DbType = DbType.Int64;
            else if (type == typeof(short)) p.DbType = DbType.Int16;
            else if (type == typeof(byte)) p.DbType = DbType.Byte;
            else if (type == typeof(bool)) p.DbType = DbType.Boolean;
            else if (type == typeof(double)) p.DbType = DbType.Double;
            else if (type == typeof(float)) p.DbType = DbType.Single;
            else if (type == typeof(decimal)) p.DbType = DbType.Decimal;
            else if (type == typeof(DateTime)) p.DbType = DbType.DateTime;
            else if (type == typeof(TimeSpan)) p.DbType = DbType.Time;
            else if (type == typeof(byte[])) p.DbType = DbType.Binary;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }

        private static void addParameter(DbCommand cmd, string name, object value)
        {
            DbParameter p = cmd.CreateParameter();
            p.ParameterName = "p" + cmd.Parameters.Count;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }

        // ------------------------------------------------------------------
        // Lecture / mapping ResultSet
        // ------------------------------------------------------------------

        public void getInfoFromCursor(DbDataReader rs)
        {
            PropertyInfo[] fields = getFieldList();
            for (int i = 0; i < fields.Length && i < rs.FieldCount; i++)
            {
                try
                {
                    object value = rs.IsDBNull(i) ? null : rs.GetValue(i);
                    setValChamp(fields[i], value);
                }
                catch (Exception ex)
                {
                    throw new ClassMAPTableException("Erreur lecture colonne " + fields[i].Name, ex);
                }
            }
        }

        public ClassMAPTable getById(string id, string nTable, DbConnection c)
        {
            ClassMAPTable instance = (ClassMAPTable)Activator.CreateInstance(GetType());
            instance.setNomTable(nTable);
            instance.setTuppleId(id);
            ClassMAPTable[] result = (ClassMAPTable[])CGenUtil.rechercher(instance, null, null, c, string.Empty);
            return result.Length > 0 ? result[0] : null;
        }

        public ClassMAPTable getFK(string attributName, ClassMAPTable classeFK, string nT, DbConnection c)
        {
            classeFK.setNomTable(nT);
            classeFK.setValChamp(classeFK.getAttributIDName(), getValeur(attributName));
            ClassMAPTable[] result = (ClassMAPTable[])CGenUtil.rechercher(classeFK, null, null, c, string.Empty);
            return result.Length > 0 ? result[0] : null;
        }

        public ClassMAPTable[] getAll(DbConnection c)
        {
            return (ClassMAPTable[])CGenUtil.rechercher(this, null, null, c, string.Empty);
        }

        // ------------------------------------------------------------------
        // Divers (CSV / JSON / duplication)
        // ------------------------------------------------------------------

        public ClassMAPTable dupliquerSansBase()
        {
            ClassMAPTable copy = (ClassMAPTable)Activator.CreateInstance(GetType());
            copy.setNomTable(getNomTable());
            foreach (PropertyInfo property in getFieldList())
            {
                if (property.CanWrite)
                {
                    property.SetValue(copy, property.GetValue(this, null), null);
                }
            }
            return copy;
        }

        public ClassMAPTable dupliquer(string user, DbConnection c)
        {
            ClassMAPTable copy = dupliquerSansBase();
            copy.construirePK(c);
            copy.insertToTable(user, c);
            return copy;
        }

        public ClassMAPTable dupliquer(int freqMois, int qte, string user, DbConnection c)
        {
            return dupliquer(user, c);
        }

        protected int insertToTable(string user, DbConnection c)
        {
            return insertToTableWithHisto(user, c);
        }

        // ------------------------------------------------------------------
        // createObject / updateObject (portage de bean.ClassMAPTable)
        // ------------------------------------------------------------------

        /// <summary>Portage de createObject(String u, Connection c).</summary>
        public virtual ClassMAPTable createObject(string u, DbConnection c)
        {
            controler(c);
            if (!string.IsNullOrEmpty(getMessageNotif()))
            {
                creerNotification(u, c);
            }
            if (string.IsNullOrEmpty(getTuppleID())
                || string.Equals(getTuppleID(), "0", StringComparison.OrdinalIgnoreCase))
            {
                construirePK(c);
            }
            insertToTableWithHisto(u, c);
            return this;
        }

        public virtual ClassMAPTable createObject(Historique.MapUtilisateur u, DbConnection c)
        {
            return createObject(u == null ? null : u.getTuppleID(), c);
        }

        public virtual ClassMAPTable createObject(string u)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return createObject(u, c);
            }
        }

        public virtual ClassMAPTable createObject()
        {
            return createObject((string)null);
        }

        public virtual ClassMAPTable[] createObject(DbConnection c)
        {
            return new ClassMAPTable[] { createObject((string)null, c) };
        }

        public virtual ClassMAPTable[] createObjectBatch(DbConnection c)
        {
            return new ClassMAPTable[] { createObject((string)null, c) };
        }

        public virtual ClassMAPTable[] createObjectBatch(string u, DbConnection c)
        {
            return new ClassMAPTable[] { createObject(u, c) };
        }

        /// <summary>Portage de updateObject(String u, Connection c).</summary>
        public virtual int updateObject(string u, DbConnection c)
        {
            return updateToTableWithHisto(u, c);
        }

        public virtual int updateObject(Historique.MapUtilisateur u, DbConnection c)
        {
            return updateObject(u == null ? null : u.getTuppleID(), c);
        }

        public virtual int updateObject(string u)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return updateObject(u, c);
            }
        }

        public virtual int updateObject()
        {
            return updateObject((string)null);
        }

        // ------------------------------------------------------------------
        // Batch (Statement.addBatch -> DbCommand batch simplifié)
        // ------------------------------------------------------------------

        public virtual void insertToTableWithHistoBatch(string refUser, DbCommand cmd)
        {
            if (refUser != null && refUser.Contains("/"))
            {
                refUser = Utilitaire.Utilitaire.split(refUser, "/")[0];
            }
            MapHistorique histo = new MapHistorique(
                getNomTable(),
                "Insertion par " + refUser,
                refUser,
                getTuppleID());
            histo.setIdHistorique(histo.makePK(cmd.Connection));
            insertToTableBatch(cmd);
            histo.construirePK(cmd.Connection);
            histo.insertToTableBatch(cmd);
        }

        public virtual void insertToTableBatch(DbCommand cmd)
        {
            cmd.CommandText = getComandeInsert(cmd.Connection);
            cmd.ExecuteNonQuery();
            if (isSynchro())
            {
                string recSync = genererHistoSync("INSERT", cmd.CommandText);
                if (!string.IsNullOrEmpty(recSync))
                {
                    cmd.CommandText = recSync;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public virtual void updateToTableWithHistoBatch(string refUser, DbCommand cmd)
        {
            if (refUser != null && refUser.Contains("/"))
            {
                refUser = Utilitaire.Utilitaire.split(refUser, "/")[0];
            }
            MapHistorique histo = new MapHistorique(
                getNomTable(),
                "update par " + refUser,
                refUser,
                getTuppleID());
            updateToTableBatch(cmd);
            histo.construirePK(cmd.Connection);
            histo.insertToTableBatch(cmd);
        }

        public virtual void updateToTableBatch(DbCommand cmd)
        {
            cmd.CommandText = getComandeUpdate(cmd.Connection);
            cmd.ExecuteNonQuery();
            if (isSynchro())
            {
                string recSync = genererHistoSync("UPDATE", cmd.CommandText);
                if (!string.IsNullOrEmpty(recSync))
                {
                    cmd.CommandText = recSync;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public virtual void deleteToTableWithHistoBatch(string refUser, DbCommand cmd)
        {
            if (refUser != null && refUser.Contains("/"))
            {
                refUser = Utilitaire.Utilitaire.split(refUser, "/")[0];
            }
            MapHistorique histo = new MapHistorique(
                getNomTable(),
                "delete par " + refUser,
                refUser,
                getTuppleID());
            deleteToTableBatch(cmd);
            histo.construirePK(cmd.Connection);
            histo.insertToTableBatch(cmd);
        }

        public virtual void deleteToTableBatch(DbCommand cmd)
        {
            cmd.CommandText = getCommandeDelete();
            cmd.ExecuteNonQuery();
            if (isSynchro())
            {
                string recSync = genererHistoSync("DELETE", cmd.CommandText);
                if (!string.IsNullOrEmpty(recSync))
                {
                    cmd.CommandText = recSync;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void appendCsv(string filename, string[] entete)
        {
            string csv = toCsvLine(entete);
            File.AppendAllText(filename, csv + Environment.NewLine, Encoding.UTF8);
        }

        public void saveCsv(string filename, string[] entetesAffiche, string[] entete)
        {
            StringBuilder sb = new StringBuilder();
            if (entetesAffiche != null) sb.AppendLine(string.Join(";", entetesAffiche));
            sb.AppendLine(toCsvLine(entete));
            File.WriteAllText(filename, sb.ToString(), Encoding.UTF8);
        }

        public static void appendCsv(ClassMAPTable[] objects, string filename, string[] entete)
        {
            foreach (ClassMAPTable obj in objects)
            {
                obj.appendCsv(filename, entete);
            }
        }

        public static void saveCsv(ClassMAPTable[] objects, string filename, string[] entetesAffiche, string[] entete)
        {
            StringBuilder sb = new StringBuilder();
            if (entetesAffiche != null) sb.AppendLine(string.Join(";", entetesAffiche));
            foreach (ClassMAPTable obj in objects)
            {
                sb.AppendLine(obj.toCsvLine(entete));
            }
            File.WriteAllText(filename, sb.ToString(), Encoding.UTF8);
        }

        private string toCsvLine(string[] entete)
        {
            if (entete == null) return string.Empty;
            string[] values = new string[entete.Length];
            for (int i = 0; i < entete.Length; i++)
            {
                values[i] = Utilitaire.Utilitaire.cleanCsv(getValInsert(entete[i]));
            }
            return string.Join(";", values);
        }

        public string toJson()
        {
            Dictionary<string, object> values = new Dictionary<string, object>();
            foreach (PropertyInfo property in ListeColonneTable.getFieldListeHeritage(this))
            {
                object value = property.GetValue(this, null);
                values[property.Name] = value is DateTime ? Utilitaire.Utilitaire.formatterDaty((DateTime)value) : value;
            }
            return JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = false });
        }

        public static string toJson(ClassMAPTable[] mapTables)
        {
            List<string> items = new List<string>();
            foreach (ClassMAPTable table in mapTables)
            {
                items.Add(table.toJson());
            }
            return "[" + string.Join(",", items) + "]";
        }

        public static string toJsonStandard(ClassMAPTable[] mapTables)
        {
            return toJson(mapTables);
        }

        public virtual string[] getMotCles()
        {
            return new string[0];
        }

        public virtual string[] getValMotCles()
        {
            return new string[0];
        }

        public virtual void controleAnnule(DbConnection c) { }
        public virtual void testDelete(DbConnection c) { }
        public virtual void controleVisa(DbConnection c) { }

        /// <summary>Portage de genererHistoSync(String acte, String req).</summary>
        public virtual string genererHistoSync(string acte, string req)
        {
            if (!isSynchro())
            {
                return "";
            }
            if (!string.Equals(getNomTable(), histoSync, StringComparison.Ordinal)
                && !string.Equals(getNomTable(), "HISTORIQUE", StringComparison.OrdinalIgnoreCase))
            {
                string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES";
                string escaped = req == null ? null : req.Replace("'", "''");
                query += "('RQ'||getSeqRequeteAEnvoyer,'" + acte + "','" + getNomTable() + "','"
                         + escaped + "','" + Utilitaire.Utilitaire.dateDuJour() + "','"
                         + Utilitaire.Utilitaire.heureCourante() + "',null)";
                return query;
            }
            return "";
        }

        /// <summary>Portage de creerNotification(String u, Connection c) (socle : journalisation).</summary>
        public virtual void creerNotification(string u, DbConnection c)
        {
            if (string.IsNullOrEmpty(getMessageNotif()))
            {
                return;
            }
            try
            {
                object[] users = CGenUtil.rechercher(new Historique.MapUtilisateur(), null, null, c, getNotifAWhere() ?? "");
                if (users.Length == 0)
                {
                    return;
                }
                Console.WriteLine("[Notification] de " + u + " : " + getMessageNotif()
                                  + " (destinataires : " + users.Length + ")");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Notification : " + ex.Message);
            }
        }

        // ------------------------------------------------------------------
        // Placeholders pour les méthodes avancées (portage ultérieur)
        // ------------------------------------------------------------------

        public static int getMaxColonneFactFin(string daty)
        {
            return Utilitaire.Utilitaire.getMaxColonneFactFin(daty);
        }

        public static int getMaxColonneFactFinEntite(string daty, string entite)
        {
            return getMaxColonneFactFinEntite(daty, entite, null);
        }

        public static int getMaxColonneFactFinEntite(string daty, string entite, DbConnection c)
        {
            return 0;
        }

        public static int getMaxColonneFactFinEntiteProforma(string daty, string entite)
        {
            return 0;
        }

        public static int getMaxColonneFactFinEntiteProforma(string daty, string entite, DbConnection c)
        {
            return 0;
        }

        public string getSQLinsert(DbConnection cDb)
        {
            return getComandeInsert(cDb);
        }

        public string getCommandeDelete()
        {
            return "DELETE FROM " + getNomTable() + " WHERE " + getAttributIDName() + " = '" + getTuppleID() + "'";
        }

        public int insertUpdateWithHisto(string refuser, string nomcolonne, DbConnection c)
        {
            if (string.IsNullOrEmpty(getTuppleID()))
            {
                return insertToTableWithHisto(refuser, c);
            }
            return updateToTableWithHisto(refuser, c);
        }

        public void changerDyn(ClassMAPTable o, string colonne, string newValeur, string oldValeur, DbConnection c)
        {
            updateToTable(colonne + "='" + newValeur + "' where " + colonne + "='" + oldValeur + "'", c);
        }
    }
}
