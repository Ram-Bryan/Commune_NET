using System;
using System.Collections.Generic;
using System.Data.Common;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.ConnectionProxy.
    /// En Java, la classe suit les connexions ouvertes pour les fermer en fin de requête.
    /// En .NET, on conserve ce suivi via un registre statique.
    /// </summary>
    public static class ConnectionProxy
    {
        private static readonly object SyncRoot = new object();
        private static readonly List<DbConnection> OpenConnections = new List<DbConnection>();

        public static DbConnection Register(DbConnection connection)
        {
            if (connection == null)
            {
                return null;
            }
            lock (SyncRoot)
            {
                OpenConnections.Add(connection);
            }
            return connection;
        }

        public static void Unregister(DbConnection connection)
        {
            if (connection == null)
            {
                return;
            }
            lock (SyncRoot)
            {
                OpenConnections.Remove(connection);
            }
        }

        public static int GetOpenConnectionCount()
        {
            lock (SyncRoot)
            {
                RemoveClosedConnections();
                return OpenConnections.Count;
            }
        }

        public static void PrintOpenConnections()
        {
            lock (SyncRoot)
            {
                RemoveClosedConnections();
                for (int i = 0; i < OpenConnections.Count; i++)
                {
                    Console.WriteLine("Connexion ouverte #" + i + " : " + OpenConnections[i].DataSource + "/" + OpenConnections[i].Database);
                }
            }
        }

        public static int CloseAllOpenConnections()
        {
            lock (SyncRoot)
            {
                int closed = 0;
                foreach (DbConnection connection in OpenConnections.ToArray())
                {
                    try
                    {
                        connection.Close();
                        closed++;
                    }
                    catch
                    {
                        // fidèle au Java : on ignore les erreurs de fermeture
                    }
                }
                OpenConnections.Clear();
                return closed;
            }
        }

        private static void RemoveClosedConnections()
        {
            OpenConnections.RemoveAll(c =>
            {
                try
                {
                    return c == null || c.State == System.Data.ConnectionState.Closed;
                }
                catch
                {
                    return true;
                }
            });
        }
    }
}
