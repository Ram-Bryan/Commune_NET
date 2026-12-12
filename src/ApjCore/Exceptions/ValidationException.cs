using System;

namespace ApjCore.Exceptions
{
    /// <summary>
    /// Portage de bean.ValidationException.
    /// </summary>
    public class ValidationException : Exception
    {
        public string Champ { get; set; }
        public string Code { get; set; }

        public ValidationException() { }

        public ValidationException(string message) : base(message) { }

        public ValidationException(string message, Exception innerException) : base(message, innerException) { }

        public ValidationException(string champ, string message) : base(message)
        {
            Champ = champ;
        }

        public ValidationException(string champ, string code, string message) : base(message)
        {
            Champ = champ;
            Code = code;
        }
    }
}
