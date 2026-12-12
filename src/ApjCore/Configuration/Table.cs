using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Configuration
{
    /// <summary>Portage de config.Table (liste des tables accessibles à un rôle).</summary>
    public class Table : ClassMAPTable
    {
        private string table_name;

        public Table()
        {
            setNomTable("table");
        }

        public Table(string name)
        {
            setNomTable("table");
            table_name = name;
        }

        public override string getTuppleID() { return null; }
        public override string getAttributIDName() { return null; }

        public string getTable_name() { return table_name; }
        public void setTable_name(string table_name) { this.table_name = table_name; }

        public Table[] getListeTable(string role)
        {
            using (DbConnection con = new UtilDB().GetConn())
            {
                string req = "SELECT * FROM matable where 1<2 and  table_name not in(select r.nomtable from restriction r where r.idrole='" + role + "')";
                Console.Write(req);
                using (DbCommand s = con.CreateCommand())
                {
                    s.CommandText = req;
                    using (DbDataReader res = s.ExecuteReader())
                    {
                        List<Table> v = new List<Table>();
                        while (res.Read())
                        {
                            Table st = new Table();
                            st.setTable_name(res.GetString(0));
                            v.Add(st);
                        }
                        return v.ToArray();
                    }
                }
            }
        }

        public Table[] getListeTable(string role, string adr)
        {
            using (DbConnection con = new UtilDB().GetConn())
            {
                // Requête conservée telle quelle (fidélité au code Java d'origine).
                string req = "SELECT * FROM matable where 1<2 and  table_name not in(select r.tablename from restriction r where r.idrole='" + role + "' and r.iddirection='" + adr + ")";
                using (DbCommand s = con.CreateCommand())
                {
                    s.CommandText = req;
                    using (DbDataReader res = s.ExecuteReader())
                    {
                        List<Table> v = new List<Table>();
                        while (res.Read())
                        {
                            Table st = new Table();
                            st.setTable_name(res.GetString(0));
                            v.Add(st);
                        }
                        return v.ToArray();
                    }
                }
            }
        }
    }
}
