using System;
using ApjCore.Abstractions;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Implémentation console de IApjLogger, utilisée par défaut pour le socle.
    /// </summary>
    public sealed class ConsoleApjLogger : IApjLogger
    {
        public void Debug(string message)
        {
            Console.WriteLine("[DEBUG] " + message);
        }

        public void Info(string message)
        {
            Console.WriteLine("[INFO] " + message);
        }

        public void Warn(string message, Exception exception = null)
        {
            Console.Error.WriteLine("[WARN] " + message + (exception == null ? string.Empty : " : " + exception.Message));
        }

        public void Error(string message, Exception exception = null)
        {
            Console.Error.WriteLine("[ERROR] " + message + (exception == null ? string.Empty : " : " + exception.Message));
        }
    }
}
