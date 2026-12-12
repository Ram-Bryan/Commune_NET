using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using ApjCore.Abstractions;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.UtilDB.
    ///
    /// Différences assumées par rapport à Java EE :
    ///  - pas de JNDI : la connexion est créée par une factory injectée, par
    ///    DbProviderFactories, ou par chargement réflexif du provider ;
    ///  - Oracle est le SGBD cible du projet (Oracle.ManagedDataAccess.Core) ;
    ///  - d'autres providers ADO.NET peuvent être fournis par la factory applicative.
    /// </summary>
    public class UtilDB
    {
        public static PropertiesLoader loader = PropertiesLoader.GetInstance();
        public static Properties properties = loader.GetProperties();

        public static int COUNT_CONN = 0;
        public const string INITIAL_CONTEXT_FACTORY = "org.jnp.interfaces.NamingContextFactory";
        public const string PROVIDER_URL = "localhost:1099";

        /// <summary>Injection utilisée par les tests ou par l'hôte .NET.</summary>
        public static Func<DbConnection> ConnectionFactory { get; set; }

        /// <summary>Injection dédiée à GetConnFinance().</summary>
        public static Func<DbConnection> FinanceConnectionFactory { get; set; }

        private static readonly ConditionalWeakTable<DbConnection, DbTransaction> ActiveTransactions = new ConditionalWeakTable<DbConnection, DbTransaction>();

        private DbConnection conn;

        public UtilDB()
        {
        }

        public UtilDB(string user, string passWOracle)
        {
            try
            {
                if (ConnectionFactory != null)
                {
                    conn = ConnectionProxy.Register(ConnectionFactory());
                    return;
                }

                string datasource = properties.GetProperty("apj.datasource");
                if (!string.IsNullOrEmpty(datasource))
                {
                    // En Java : InitialContext.lookup("java:/" + datasource).
                    // En .NET, le nom de datasource est résolu par la factory injectée.
                    throw new InvalidOperationException(
                        "JNDI n'existe pas en .NET. Configurez UtilDB.ConnectionFactory pour la datasource '" + datasource + "'.");
                }

                string driver = properties.GetProperty("apj.connection.driver", "oracle.jdbc.driver.OracleDriver");
                string url = properties.GetProperty("apj.connection.url");
                conn = ConnectionProxy.Register(CreateConnection(driver, url, user, passWOracle));
                if (conn.State != ConnectionState.Open) conn.Open();
                SetDefaulteDateFormat(conn);
            }
            catch (Exception ex)
            {
                Console.WriteLine("UtilDB Erreur Connexion : " + ex.Message);
            }
        }

        public static int GetOpenConnectionCount()
        {
            return ConnectionProxy.GetOpenConnectionCount();
        }

        public static void PrintOpenConnections()
        {
            ConnectionProxy.PrintOpenConnections();
        }

        public static int CloseAllOpenConnections()
        {
            return ConnectionProxy.CloseAllOpenConnections();
        }

        public DbConnection GetConn()
        {
            DbConnection connection = null;
            try
            {
                if (ConnectionFactory != null)
                {
                    connection = ConnectionFactory();
                }
                else
                {
                    string datasource = properties.GetProperty("apj.datasource");
                    if (!string.IsNullOrEmpty(datasource))
                    {
                        throw new InvalidOperationException(
                            "JNDI n'existe pas en .NET. Configurez UtilDB.ConnectionFactory pour la datasource '" + datasource + "'.");
                    }

                    string driver = properties.GetProperty("apj.connection.driver", "oracle.jdbc.driver.OracleDriver");
                    string url = properties.GetProperty("apj.connection.url");
                    string user = properties.GetProperty("apj.connection.user");
                    string password = properties.GetProperty("apj.connection.password");
                    connection = CreateConnection(driver, url, user, password);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur etablissement connection : " + ex.Message);
            }
            if (connection != null && connection.State != ConnectionState.Open) connection.Open();
            conn = ConnectionProxy.Register(connection);
            if (conn != null) SetDefaulteDateFormat(conn);
            return conn;
        }

        public DbConnection GetConnFinance()
        {
            try
            {
                if (FinanceConnectionFactory != null)
                {
                    conn = ConnectionProxy.Register(FinanceConnectionFactory());
                    if (conn != null && conn.State != ConnectionState.Open) conn.Open();
                    return conn;
                }

                string driver = properties.GetProperty("apj.finance.connection.driver", "oracle.jdbc.driver.OracleDriver");
                string url = properties.GetProperty("apj.finance.connection.url", "jdbc:oracle:thin:@192.168.88.18:1521:orcl");
                string user = properties.GetProperty("apj.finance.connection.user", "financemax");
                string password = properties.GetProperty("apj.finance.connection.password", "financemax");
                conn = ConnectionProxy.Register(CreateConnection(driver, url, user, password));
                if (conn.State != ConnectionState.Open) conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UtilDB Erreur Connexion : " + ex.Message);
                return null;
            }
        }

        private void SetDefaulteDateFormat(DbConnection connection)
        {
            if (connection == null)
            {
                return;
            }
            try
            {
                using (DbCommand command = connection.CreateCommand())
                {
                    string driver = properties.GetProperty("apj.connection.driver");
                    string request = string.Empty;
                    if (driver == null || driver.Contains("oracle"))
                    {
                        request = "ALTER SESSION SET NLS_DATE_FORMAT = 'dd/mm/yyyy'";
                    }
                    else if (driver.Contains("postgresql"))
                    {
                        request = "SET datestyle TO DMY";
                    }

                    if (request.Length > 0)
                    {
                        command.CommandText = request;
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("UtilDB SetDefaulteDateFormat : " + ex.Message);
            }
        }

        public void commitON()
        {
            CompleteTransaction(true);
        }

        public void commitOFF()
        {
            if (conn == null) return;
            if (conn.State != ConnectionState.Open) conn.Open();
            if (!ActiveTransactions.TryGetValue(conn, out _))
                ActiveTransactions.Add(conn, conn.BeginTransaction());
        }

        public static DbCommand CreateCommand(DbConnection connection)
        {
            if (connection == null)
                throw new InvalidOperationException("Connexion à la base de données indisponible. Vérifiez CINEMA_ORACLE_CONNECTION_STRING.");

            DbCommand command = connection.CreateCommand();
            if (ActiveTransactions.TryGetValue(connection, out DbTransaction transaction))
                command.Transaction = transaction;

            // Oracle n'accepte pas les marqueurs positionnels '?' : on les
            // convertit en paramètres ':0', ':1', ... comme le faisait le
            // framework Java via JDBC.
            string typeName = connection.GetType().FullName ?? string.Empty;
            if (typeName.IndexOf("Oracle", StringComparison.OrdinalIgnoreCase) >= 0)
                command = new OraclePlaceholderCommand(command);

            return command;
        }

        private void CompleteTransaction(bool commit)
        {
            if (conn == null || !ActiveTransactions.TryGetValue(conn, out DbTransaction transaction)) return;
            try
            {
                if (commit) transaction.Commit(); else transaction.Rollback();
            }
            finally
            {
                ActiveTransactions.Remove(conn);
                transaction.Dispose();
            }
        }

        public void close_connection()
        {
            try
            {
                if (conn != null)
                {
                    CompleteTransaction(false);
                    ConnectionProxy.Unregister(conn);
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }

        public void valider()
        {
            CompleteTransaction(true);
        }

        public void annuler()
        {
            CompleteTransaction(false);
        }

        public static DbConnection CreateConnection(string driver, string url, string user, string password)
        {
            if (string.IsNullOrEmpty(url))
            {
                throw new InvalidOperationException("apj.connection.url n'est pas défini.");
            }

            bool isPostgres = (driver != null && driver.IndexOf("postgres", StringComparison.OrdinalIgnoreCase) >= 0)
                              || url.StartsWith("jdbc:postgresql:", StringComparison.OrdinalIgnoreCase);
            bool isOracle = (driver != null && driver.IndexOf("oracle", StringComparison.OrdinalIgnoreCase) >= 0)
                            || url.StartsWith("jdbc:oracle:", StringComparison.OrdinalIgnoreCase);

            if (isPostgres)
            {
                return CreatePostgresConnection(url, user, password);
            }
            if (isOracle)
            {
                return CreateOracleConnection(url, user, password);
            }

            // Provider ADO.NET générique : la chaîne doit déjà être au format ADO.
            return CreateFromProvider(driver, url);
        }

        private static DbConnection CreatePostgresConnection(string url, string user, string password)
        {
            string connectionString = url;
            if (url != null && url.StartsWith("jdbc:postgresql:", StringComparison.OrdinalIgnoreCase))
            {
                connectionString = ConvertJdbcPostgresUrl(url, user, password);
            }
            else
            {
                connectionString = AppendCredentials(url, user, password);
            }

            DbConnection connection = TryCreate("Npgsql", "Npgsql.NpgsqlConnection, Npgsql");
            if (connection == null)
            {
                throw new InvalidOperationException(
                    "Provider PostgreSQL introuvable. Ajoutez le package NuGet Npgsql ou configurez UtilDB.ConnectionFactory.");
            }
            connection.ConnectionString = connectionString;
            return connection;
        }

        private static DbConnection CreateOracleConnection(string url, string user, string password)
        {
            string connectionString = url;
            if (url != null && url.StartsWith("jdbc:oracle:", StringComparison.OrdinalIgnoreCase))
            {
                connectionString = ConvertJdbcOracleUrl(url, user, password);
            }
            else
            {
                connectionString = AppendCredentials(url, user, password);
            }

            DbConnection connection = TryCreate("Oracle.ManagedDataAccess.Client", "Oracle.ManagedDataAccess.Client.OracleConnection, Oracle.ManagedDataAccess");
            if (connection == null)
            {
                throw new InvalidOperationException(
                    "Provider Oracle introuvable. Ajoutez Oracle.ManagedDataAccess ou configurez UtilDB.ConnectionFactory.");
            }
            connection.ConnectionString = connectionString;
            return connection;
        }

        private static DbConnection CreateFromProvider(string providerName, string connectionString)
        {
            DbConnection connection = TryCreate(providerName, providerName);
            if (connection == null)
            {
                throw new InvalidOperationException("Provider ADO.NET introuvable : " + providerName);
            }
            connection.ConnectionString = connectionString;
            return connection;
        }

        private static DbConnection TryCreate(string providerInvariantName, string typeName)
        {
            try
            {
                DbProviderFactory factory = DbProviderFactories.GetFactory(providerInvariantName);
                if (factory != null)
                {
                    DbConnection connection = factory.CreateConnection();
                    if (connection != null)
                    {
                        return connection;
                    }
                }
            }
            catch
            {
                // Le provider n'est pas enregistré : on tente le chargement réflexif.
            }

            try
            {
                Type type = Type.GetType(typeName, false);
                if (type != null && typeof(DbConnection).IsAssignableFrom(type))
                {
                    return (DbConnection)Activator.CreateInstance(type);
                }
            }
            catch
            {
                // ignored
            }

            return null;
        }

        private static string ConvertJdbcPostgresUrl(string url, string user, string password)
        {
            // jdbc:postgresql://host:port/database?params
            string rest = url.Substring("jdbc:postgresql://".Length);
            string query = string.Empty;
            int question = rest.IndexOf('?');
            if (question >= 0)
            {
                query = rest.Substring(question + 1);
                rest = rest.Substring(0, question);
            }

            string database = string.Empty;
            int slash = rest.IndexOf('/');
            if (slash >= 0)
            {
                database = rest.Substring(slash + 1);
                rest = rest.Substring(0, slash);
            }

            string host = rest;
            string port = "5432";
            int colon = rest.LastIndexOf(':');
            if (colon >= 0)
            {
                host = rest.Substring(0, colon);
                port = rest.Substring(colon + 1);
            }

            string result = "Host=" + host + ";Port=" + port + ";Database=" + database;
            if (!string.IsNullOrEmpty(user))
            {
                result += ";Username=" + user;
            }
            if (!string.IsNullOrEmpty(password))
            {
                result += ";Password=" + password;
            }
            if (!string.IsNullOrEmpty(query))
            {
                result += ";" + query.Replace('&', ';');
            }
            return result;
        }

        private static string ConvertJdbcOracleUrl(string url, string user, string password)
        {
            // jdbc:oracle:thin:@host:port:sid
            string rest = url;
            int at = rest.LastIndexOf('@');
            if (at >= 0)
            {
                rest = rest.Substring(at + 1);
            }

            string host = rest;
            string port = "1521";
            string sid = string.Empty;
            string[] parts = rest.Split(':');
            if (parts.Length >= 2)
            {
                host = parts[0];
                port = parts[1];
            }
            if (parts.Length >= 3)
            {
                sid = parts[2];
            }

            string result = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=" + host + ")(PORT=" + port +
                            "))(CONNECT_DATA=(SID=" + sid + ")))";
            if (!string.IsNullOrEmpty(user))
            {
                result += ";User Id=" + user;
            }
            if (!string.IsNullOrEmpty(password))
            {
                result += ";Password=" + password;
            }
            return result;
        }

        private static string AppendCredentials(string connectionString, string user, string password)
        {
            string result = connectionString ?? string.Empty;
            if (!string.IsNullOrEmpty(user) && result.IndexOf("User", StringComparison.OrdinalIgnoreCase) < 0)
            {
                result += ";Username=" + user + ";User Id=" + user;
            }
            if (!string.IsNullOrEmpty(password) && result.IndexOf("Password", StringComparison.OrdinalIgnoreCase) < 0)
            {
                result += ";Password=" + password;
            }
            return result;
        }
    }
}
