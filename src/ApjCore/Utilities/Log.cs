using System;
using ApjCore.Abstractions;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.Log. Journalisation statique, comme en Java.
    /// </summary>
    public static class Log
    {
        private static readonly object SyncRoot = new object();
        private static IApjLogger _logger;

        public static void SetLogger(IApjLogger logger)
        {
            lock (SyncRoot)
            {
                _logger = logger;
            }
        }

        public static void SetLog(string message)
        {
            Info(message);
        }

        public static void Debug(string message)
        {
            IApjLogger logger = _logger;
            if (logger != null)
            {
                logger.Debug(message);
            }
        }

        public static void Info(string message)
        {
            IApjLogger logger = _logger;
            if (logger != null)
            {
                logger.Info(message);
            }
            else
            {
                Console.WriteLine(message);
            }
        }

        public static void Warn(string message, Exception exception = null)
        {
            IApjLogger logger = _logger;
            if (logger != null)
            {
                logger.Warn(message, exception);
            }
            else
            {
                Console.Error.WriteLine(message + (exception == null ? string.Empty : " : " + exception.Message));
            }
        }

        public static void Error(string message, Exception exception = null)
        {
            IApjLogger logger = _logger;
            if (logger != null)
            {
                logger.Error(message, exception);
            }
            else
            {
                Console.Error.WriteLine(message + (exception == null ? string.Empty : " : " + exception.Message));
            }
        }
    }
}
