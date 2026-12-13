using System.Data.Common;
using System.Reflection;
using ApjCore.Utilitaire;

namespace commune.Data;

/// <summary>
/// Petites aides ADO.NET pour les lectures paramétrées et les agrégats.
/// Toutes les requêtes de ce projet passent par des paramètres liés : jamais
/// de concaténation de valeur utilisateur dans le SQL.
/// </summary>
public static class Db
{
    public static DbConnection Open(out UtilDB database, bool transaction)
    {
        database = new UtilDB();
        DbConnection connection = database.GetConn();
        if (connection == null)
            throw new InvalidOperationException("Connexion Oracle indisponible.");
        if (transaction) database.commitOFF();
        return connection;
    }

    public static DbCommand Command(DbConnection connection, string sql, params object[] values)
    {
        DbCommand command = UtilDB.CreateCommand(connection);
        command.CommandText = sql;
        Bind(command, values);
        return command;
    }

    public static void Bind(DbCommand command, object[] values)
    {
        if (values == null) return;
        foreach (object value in values)
        {
            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = "p" + command.Parameters.Count;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }

    public static int Execute(DbConnection connection, string sql, params object[] values)
    {
        using DbCommand command = Command(connection, sql, values);
        return command.ExecuteNonQuery();
    }

    public static object Scalar(DbConnection connection, string sql, params object[] values)
    {
        using DbCommand command = Command(connection, sql, values);
        object value = command.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    public static T Scalar<T>(DbConnection connection, string sql, params object[] values)
    {
        object value = Scalar(connection, sql, values);
        if (value == null) return default;
        Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        if (target == typeof(string)) return (T)(object)Convert.ToString(value);
        if (target == typeof(int)) return (T)(object)Convert.ToInt32(value);
        if (target == typeof(long)) return (T)(object)Convert.ToInt64(value);
        if (target == typeof(double)) return (T)(object)Convert.ToDouble(value);
        if (target == typeof(decimal)) return (T)(object)Convert.ToDecimal(value);
        if (target == typeof(DateTime)) return (T)(object)Convert.ToDateTime(value);
        return (T)value;
    }

    public static List<T> Query<T>(DbConnection connection, string sql, params object[] values)
        where T : new()
    {
        List<T> result = new();
        using DbCommand command = Command(connection, sql, values);
        using DbDataReader reader = command.ExecuteReader();
        Dictionary<string, PropertyInfo> properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && p.GetIndexParameters().Length == 0)
            .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        while (reader.Read())
        {
            T item = new();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string name = reader.GetName(i);
                if (!properties.TryGetValue(name, out PropertyInfo property)) continue;
                object value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                property.SetValue(item, ConvertValue(value, property.PropertyType));
            }
            result.Add(item);
        }
        return result;
    }

    public static T QueryFirst<T>(DbConnection connection, string sql, params object[] values)
        where T : new()
    {
        return Query<T>(connection, sql, values).FirstOrDefault();
    }

    private static object ConvertValue(object value, Type targetType)
    {
        if (value == null) return null;
        Type target = Nullable.GetUnderlyingType(targetType) ?? targetType;
        if (target.IsInstanceOfType(value)) return value;
        if (target == typeof(string)) return Convert.ToString(value);
        if (target == typeof(int)) return Convert.ToInt32(value);
        if (target == typeof(long)) return Convert.ToInt64(value);
        if (target == typeof(short)) return Convert.ToInt16(value);
        if (target == typeof(double)) return Convert.ToDouble(value);
        if (target == typeof(float)) return Convert.ToSingle(value);
        if (target == typeof(decimal)) return Convert.ToDecimal(value);
        if (target == typeof(DateTime)) return Convert.ToDateTime(value);
        if (target == typeof(bool)) return Convert.ToInt32(value) != 0;
        return value;
    }
}
