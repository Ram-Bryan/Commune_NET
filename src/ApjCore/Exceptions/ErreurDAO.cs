using System;

namespace ApjCore.Exceptions
{
    /// <summary>
    /// Portage de bean.ErreurDAO.
    /// </summary>
    public class ErreurDAO : Exception
    {
        public ErreurDAO() { }

        public ErreurDAO(string message) : base(message) { }

        public ErreurDAO(string message, Exception innerException) : base(message, innerException) { }

        public ErreurDAO(Exception innerException) : base(innerException?.Message, innerException) { }
    }
}
