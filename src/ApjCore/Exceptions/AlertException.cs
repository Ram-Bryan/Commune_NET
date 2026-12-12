using System;

namespace ApjCore.Exceptions
{
    /// <summary>
    /// Portage de bean.exceptions.AlertException.
    /// </summary>
    public class AlertException : Exception
    {
        public string TypeAlerte { get; set; }

        public AlertException() { }

        public AlertException(string message) : base(message) { }

        public AlertException(string message, Exception innerException) : base(message, innerException) { }

        public AlertException(string typeAlerte, string message, Exception innerException = null)
            : base(message, innerException)
        {
            TypeAlerte = typeAlerte;
        }
    }
}
