using System;
using System.Data;
using System.Data.Common;
using System.Text;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Enveloppe une <see cref="DbCommand"/> Oracle pour convertir les marqueurs
    /// positionnels <c>?</c> (style JDBC / portage Java) en paramètres nommés
    /// <c>:0</c>, <c>:1</c>, ... attendus par Oracle.ManagedDataAccess.
    ///
    /// Les paramètres sont liés par position (BindByName = false, comportement
    /// par défaut du provider Oracle) : l'ordre d'ajout des paramètres reste donc
    /// identique à l'ordre des marqueurs dans la requête.
    /// </summary>
    internal sealed class OraclePlaceholderCommand : DbCommand
    {
        private readonly DbCommand inner;

        public OraclePlaceholderCommand(DbCommand inner)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>Convertit chaque <c>?</c> en <c>:index</c> (0, 1, 2, ...).</summary>
        public static string Normalize(string sql)
        {
            if (string.IsNullOrEmpty(sql) || sql.IndexOf('?') < 0) return sql;

            StringBuilder builder = new StringBuilder(sql.Length + 8);
            int index = 0;
            foreach (char character in sql)
            {
                if (character == '?') builder.Append(':').Append(index++);
                else builder.Append(character);
            }
            return builder.ToString();
        }

        public override string CommandText
        {
            get => inner.CommandText;
            set => inner.CommandText = Normalize(value);
        }

        public override int CommandTimeout
        {
            get => inner.CommandTimeout;
            set => inner.CommandTimeout = value;
        }

        public override CommandType CommandType
        {
            get => inner.CommandType;
            set => inner.CommandType = value;
        }

        public override bool DesignTimeVisible
        {
            get => inner.DesignTimeVisible;
            set => inner.DesignTimeVisible = value;
        }

        public override UpdateRowSource UpdatedRowSource
        {
            get => inner.UpdatedRowSource;
            set => inner.UpdatedRowSource = value;
        }

        protected override DbConnection DbConnection
        {
            get => inner.Connection;
            set => inner.Connection = value;
        }

        protected override DbParameterCollection DbParameterCollection => inner.Parameters;

        protected override DbTransaction DbTransaction
        {
            get => inner.Transaction;
            set => inner.Transaction = value;
        }

        public override void Cancel() => inner.Cancel();

        public override int ExecuteNonQuery() => inner.ExecuteNonQuery();

        public override object ExecuteScalar() => inner.ExecuteScalar();

        public override void Prepare() => inner.Prepare();

        protected override DbParameter CreateDbParameter() => inner.CreateParameter();

        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => inner.ExecuteReader(behavior);

        protected override void Dispose(bool disposing)
        {
            if (disposing) inner.Dispose();
            base.Dispose(disposing);
        }
    }
}
