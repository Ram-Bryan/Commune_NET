using System;
using System.Reflection;

namespace ApjCore.Bean
{
    /// <summary>
    /// Équivalent .NET de l'annotation Java bean.LibelleAffichage.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class LibelleAffichageAttribute : Attribute
    {
        public string Value { get; }

        public LibelleAffichageAttribute(string value)
        {
            Value = value;
        }
    }

    /// <summary>
    /// Portage de bean.Champ.
    ///
    /// Adaptation .NET : Java utilise java.lang.reflect.Field ; en C#, les entités
    /// portées exposent des propriétés. Champ manipule donc une PropertyInfo.
    /// L'API conserve les noms et la logique Java (javaToSql / sqlToJava).
    /// </summary>
    public class Champ
    {
        private string nomColonne;
        private string type;
        private string typeJava;
        private int size;
        private int precision;
        private PropertyInfo nomClasse;

        public Champ(PropertyInfo f)
        {
            nomClasse = f;
            nomColonne = f.Name;
            typeJava = JavaTypeName(f.PropertyType);
            size = 10;
            javaToSql();
        }

        public Champ(PropertyInfo f, int precision) : this(f)
        {
            setPrecision(precision);
            javaToSql();
        }

        public Champ(string nomCol, string typ, int val)
        {
            nomColonne = nomCol;
            type = typ;
            size = val;
            sqlToJava();
        }

        public Champ(string nomCol, string typ, int val, int precis)
        {
            nomColonne = nomCol;
            type = typ;
            size = val;
            setPrecision(precis);
            sqlToJava();
        }

        public Champ(string nomCol, string typ)
        {
            nomColonne = nomCol;
            type = typ;
        }

        public PropertyInfo getField()
        {
            return nomClasse;
        }

        public PropertyInfo toField()
        {
            return nomClasse;
        }

        public static PropertyInfo[] toField(Champ[] lchamp)
        {
            PropertyInfo[] retour = new PropertyInfo[lchamp.Length];
            for (int i = 0; i < lchamp.Length; i++)
            {
                retour[i] = lchamp[i].toField();
            }
            return retour;
        }

        public string getNomColonne()
        {
            return nomColonne;
        }

        public string getTypeColonne()
        {
            return type;
        }

        public string getTypeJava()
        {
            return typeJava;
        }

        public int getSize()
        {
            return size;
        }

        public void sqlToJava()
        {
            if (type == null) return;
            if (type.Equals("character varying", StringComparison.OrdinalIgnoreCase)
                || type.Equals("char", StringComparison.OrdinalIgnoreCase)
                || type.Equals("varchar2", StringComparison.OrdinalIgnoreCase))
            {
                typeJava = "System.String";
            }
            if (type.Equals("geometry", StringComparison.OrdinalIgnoreCase))
            {
                typeJava = "Geometry";
            }
            if (type.Equals("Number", StringComparison.OrdinalIgnoreCase) && precision == 0 && size < 10)
            {
                typeJava = "System.Int32";
            }
            if (type.Equals("Number", StringComparison.OrdinalIgnoreCase) && (precision >= 0 || size >= 10))
            {
                typeJava = "System.Double";
            }
            if (type.Equals("Long", StringComparison.OrdinalIgnoreCase))
            {
                typeJava = "System.Double";
            }
            if (type.Equals("Date", StringComparison.OrdinalIgnoreCase))
            {
                typeJava = "System.DateTime";
            }
            if (type.Equals("blob", StringComparison.OrdinalIgnoreCase))
            {
                typeJava = "System.IO.Stream";
            }
            if (type.IndexOf("timestamp", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                typeJava = "System.DateTime";
            }
            if (type.IndexOf("time", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                typeJava = "System.TimeSpan";
            }
        }

        public void javaToSql()
        {
            if (typeJava == null) return;
            if (typeJava.Equals("System.String", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.lang.String", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("char", StringComparison.OrdinalIgnoreCase))
            {
                type = "Varchar2";
            }
            if (typeJava.Equals("System.Int32", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("int", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("System.Single", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("float", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("System.Double", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("double", StringComparison.OrdinalIgnoreCase))
            {
                type = "Number";
            }
            if (typeJava.Equals("System.DateTime", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.sql.Date", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.util.Date", StringComparison.OrdinalIgnoreCase))
            {
                type = "Date";
            }
            if (typeJava.Equals("System.TimeSpan", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.sql.Time", StringComparison.OrdinalIgnoreCase))
            {
                type = "Time";
            }
            if (typeJava.Equals("System.IO.Stream", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.io.InputStream", StringComparison.OrdinalIgnoreCase))
            {
                type = "blob";
            }
            if (typeJava.Equals("timestamp", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("java.sql.Timestamp", StringComparison.OrdinalIgnoreCase))
            {
                type = "Timestamp(6)";
            }
            if (typeJava.Equals("Geometry", StringComparison.OrdinalIgnoreCase)
                || typeJava.Equals("org.postgis.PGgeometry", StringComparison.OrdinalIgnoreCase))
            {
                type = "geometry";
            }
        }

        public int getPrecision()
        {
            return precision;
        }

        public void setPrecision(int precision)
        {
            this.precision = precision;
        }

        public PropertyInfo getNomClasse()
        {
            return nomClasse;
        }

        public void setNomClasse(PropertyInfo nomClasse)
        {
            this.nomClasse = nomClasse;
        }

        public override string ToString()
        {
            return getNomColonne();
        }

        public string getLibelleAfficheAnnotation()
        {
            if (nomClasse != null)
            {
                LibelleAffichageAttribute annotation = nomClasse.GetCustomAttribute<LibelleAffichageAttribute>(true);
                if (annotation != null && !string.IsNullOrWhiteSpace(annotation.Value))
                {
                    return annotation.Value;
                }
            }
            return getNomColonne();
        }

        public static string JavaTypeName(Type type)
        {
            if (type == typeof(string)) return "java.lang.String";
            if (type == typeof(int)) return "int";
            if (type == typeof(long)) return "long";
            if (type == typeof(double)) return "double";
            if (type == typeof(float)) return "float";
            if (type == typeof(short)) return "short";
            if (type == typeof(byte)) return "byte";
            if (type == typeof(bool)) return "boolean";
            if (type == typeof(DateTime)) return "java.sql.Date";
            if (type == typeof(TimeSpan)) return "java.sql.Time";
            if (type == typeof(byte[])) return "java.sql.Blob";
            if (type == typeof(decimal)) return "java.lang.Number";
            if (Nullable.GetUnderlyingType(type) != null)
            {
                return JavaTypeName(Nullable.GetUnderlyingType(type));
            }
            return type.FullName;
        }
    }
}
