using System;
using System.Data.Common;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.Parametre : paramètres applicatifs globaux
    /// (JNDI, pagination, exercice).
    /// </summary>
    public static class Parametre
    {
        private static string refe = "1";
        private static string user = "haja";
        private static string pwd = "haja";
        private static string serveurApp = "localhost";
        private static string nomJndiDB = "Port";
        private static string monographieJNDI = "MonographieJNDI";
        private static string entrepriseJNDI = "Entreprise";
        private static string transportJNDI = "TransportRemote";
        private static string santeJNDI = "CentresanteRemote";
        private static string telecomJNDI = "Telecom";
        private static string trasnportJNDI = "Transport";
        private static string ministereJNDI = "Ministere";
        private static string serviceadmJNDI = "Serviceadm";
        private static string infoetcommunicJNDI = "Infoetcommunic";
        private static int reductionTrafic = 20;
        private static int nbParPage = 100;
        private static int exercice = 2009;

        public const int maxRecherche = 50;

        public static void getParametre()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand st = UtilDB.CreateCommand(c))
                {
                    st.CommandText = "SELECT * FROM parametre WHERE ref LIKE ?";
                    DbParameter p = st.CreateParameter();
                    p.Value = "1";
                    st.Parameters.Add(p);
                    using (DbDataReader rs = st.ExecuteReader())
                    {
                        if (rs.Read())
                        {
                            nbParPage = rs.IsDBNull(2) ? nbParPage : Convert.ToInt32(rs.GetValue(2), Utilitaire.INVARIANT);
                            exercice = rs.IsDBNull(1) ? exercice : Convert.ToInt32(rs.GetValue(1), Utilitaire.INVARIANT);
                        }
                    }
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Parametre non recu " + s.Message);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static int updParametre()
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                using (DbCommand st = UtilDB.CreateCommand(c))
                {
                    st.CommandText = "update parametre set reductionTrafic=?, nbPage=? where ref LIKE ?";
                    Add(st, reductionTrafic);
                    Add(st, nbParPage);
                    Add(st, refe);
                    return st.ExecuteNonQuery();
                }
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Parametre non recu " + s.Message);
                return 0;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        private static void Add(DbCommand cmd, object value)
        {
            DbParameter p = cmd.CreateParameter();
            p.Value = value;
            cmd.Parameters.Add(p);
        }

        public static string getNomJndiDB() { return nomJndiDB; }
        public static void setNomJndiDB(string nomJnd) { nomJndiDB = nomJnd; }

        public static string getPwd() { return pwd; }
        public static void setPwd(string pwdd) { pwd = pwdd; }

        public static string getServeurApp() { return serveurApp; }
        public static void setServeurApp(string serveurAppl) { serveurApp = serveurAppl; }

        public static string getUser() { return user; }
        public static void setUser(string usere) { user = usere; }

        public static string getMonographieJNDI() { return monographieJNDI; }
        public static void setMonographieJNDI(string mono) { monographieJNDI = mono; }

        public static string getEntrepriseJNDI() { return entrepriseJNDI; }
        public static void setEntrepriseJNDI(string mono) { entrepriseJNDI = mono; }

        public static string getTransportJNDI() { return transportJNDI; }
        public static void setTransportJNDI(string mono) { transportJNDI = mono; }

        public static string getSanteJNDI() { return santeJNDI; }
        public static void setSanteJNDI(string mono) { santeJNDI = mono; }

        public static string getTelecomJNDI() { return telecomJNDI; }
        public static void setTelecomJNDI(string mono) { telecomJNDI = mono; }

        public static void setReductionTrafic(int red) { reductionTrafic = red; }
        public static int getReductionTrafic() { return reductionTrafic; }

        public static void setNbParPage(int page) { nbParPage = page; }
        public static int getNbParPage() { return nbParPage; }

        public static int getExercice() { return exercice; }
        public static void setExercice(int value) { exercice = value; }

        public static string getRef() { return refe; }
        public static void setRef(string value) { refe = value; }
    }
}
