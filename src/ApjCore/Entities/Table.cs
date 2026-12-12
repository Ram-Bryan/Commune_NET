using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.Table : description des colonnes d'une table.
    ///
    /// Java interrogeait USER_TAB_COLUMNS (Oracle). Le portage utilise
    /// DbConnection.GetSchema("Columns"), avec repli sur USER_TAB_COLUMNS Oracle.
    /// </summary>
    public class Table
    {
        internal string nomTable;
        internal int nombreCol;
        internal Champ[] champ;

        public Table()
        {
        }

        public Table(string nom)
        {
            nomTable = nom;
        }

        public Table(string nom, DbConnection c)
        {
            nomTable = nom;
        }

        public Champ[] getChamp()
        {
            findInfoTable();
            return champ;
        }

        public Champ[] getChamp(DbConnection c)
        {
            findInfoTable(c);
            return champ;
        }

        public string getNomTable()
        {
            return nomTable;
        }

        public void findInfoTable()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                findInfoTable(c);
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("RechercheExecution44444 " + getNomTable() + " par Reference " + s.Message);
            }
            finally
            {
                if (c != null)
                {
                    c.Close();
                }
            }
        }

        public void findInfoTable(DbConnection c)
        {
            List<Champ> v = new List<Champ>();
            try
            {
                DataTable columns = c.GetSchema("Columns", new string[] { null, null, nomTable == null ? null : nomTable.ToUpperInvariant() });
                foreach (DataRow row in columns.Rows)
                {
                    string colName = GetString(row, "COLUMN_NAME");
                    string dataType = GetString(row, "DATA_TYPE");
                    int size = GetInt(row, "CHARACTER_MAXIMUM_LENGTH");
                    int precision = GetInt(row, "NUMERIC_PRECISION");
                    if (colName == null)
                    {
                        continue;
                    }
                    v.Add(new Champ(colName, dataType, size, precision));
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("findInfoTable " + getNomTable() + " par Reference " + s.Message);
            }

            if (v.Count == 0)
            {
                try
                {
                    using (DbCommand cmd = UtilDB.CreateCommand(c))
                    {
                        cmd.CommandText = "SELECT COLUMN_NAME, DATA_TYPE, DATA_LENGTH, DATA_PRECISION "
                                          + "FROM USER_TAB_COLUMNS WHERE TABLE_NAME = :tableName ORDER BY COLUMN_ID";
                        DbParameter parameter = cmd.CreateParameter();
                        parameter.ParameterName = "tableName";
                        parameter.Value = nomTable == null ? string.Empty : nomTable.ToUpperInvariant();
                        cmd.Parameters.Add(parameter);
                        using (DbDataReader rs = cmd.ExecuteReader())
                        {
                            while (rs.Read())
                            {
                                string colName = rs.IsDBNull(0) ? null : rs.GetString(0);
                                string dataType = rs.IsDBNull(1) ? null : rs.GetString(1);
                                int size = rs.IsDBNull(2) ? 0 : Convert.ToInt32(rs.GetValue(2), Utilitaire.Utilitaire.INVARIANT);
                                int precision = rs.IsDBNull(3) ? 0 : Convert.ToInt32(rs.GetValue(3), Utilitaire.Utilitaire.INVARIANT);
                                if (colName == null)
                                {
                                    continue;
                                }
                                v.Add(new Champ(colName, dataType, size, precision));
                            }
                        }
                    }
                }
                catch (Exception s)
                {
                    Console.Error.WriteLine("findInfoTable (USER_TAB_COLUMNS) " + getNomTable() + " : " + s.Message);
                }
            }

            champ = v.ToArray();
            nombreCol = champ.Length;
        }

        private static string GetString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
            {
                return null;
            }
            return row[column].ToString();
        }

        private static int GetInt(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
            {
                return 0;
            }
            int value;
            return int.TryParse(row[column].ToString(), out value) ? value : 0;
        }

        public void setNomTable(string nomTable)
        {
            this.nomTable = nomTable;
        }
    }
}
