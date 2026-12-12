using System;

namespace ApjCore.Exceptions
{
    /// <summary>
    /// Portage de bean.ClassMAPTableException.
    /// En Java, cette exception est vérifiée ; en .NET toutes les exceptions héritent de Exception.
    /// </summary>
    public class ClassMAPTableException : Exception
    {
        public ClassMAPTableException() { }

        public ClassMAPTableException(string message) : base(message) { }

        public ClassMAPTableException(string message, Exception innerException) : base(message, innerException) { }

        public ClassMAPTableException(Exception innerException) : base(innerException?.Message, innerException) { }
    }
}
