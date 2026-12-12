using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Réplique de java.util.Properties pour rester proche du code Java :
    /// properties.getProperty("clé"), setProperty(...), etc.
    /// </summary>
    public class Properties
    {
        private readonly Dictionary<string, string> _values;

        public Properties()
        {
            _values = new Dictionary<string, string>(StringComparer.Ordinal);
        }

        public Properties(IDictionary<string, string> values)
        {
            _values = new Dictionary<string, string>(StringComparer.Ordinal);
            if (values != null)
            {
                foreach (KeyValuePair<string, string> kv in values)
                {
                    _values[kv.Key] = kv.Value;
                }
            }
        }

        public string GetProperty(string key)
        {
            if (key == null)
            {
                return null;
            }
            string value;
            return _values.TryGetValue(key, out value) ? value : null;
        }

        public string GetProperty(string key, string defaultValue)
        {
            string value = GetProperty(key);
            return value ?? defaultValue;
        }

        public void SetProperty(string key, string value)
        {
            if (key == null)
            {
                return;
            }
            _values[key] = value;
        }

        public bool ContainsKey(string key)
        {
            return key != null && _values.ContainsKey(key);
        }

        public IDictionary<string, string> AsDictionary()
        {
            return new Dictionary<string, string>(_values, StringComparer.Ordinal);
        }

        public void Load(Stream stream)
        {
            if (stream == null)
            {
                return;
            }
            using (StreamReader reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith("#") || trimmed.StartsWith("!"))
                    {
                        continue;
                    }
                    int separator = FindSeparator(trimmed);
                    if (separator < 0)
                    {
                        _values[Unescape(trimmed)] = string.Empty;
                    }
                    else
                    {
                        string key = Unescape(trimmed.Substring(0, separator).Trim());
                        string value = Unescape(trimmed.Substring(separator + 1).Trim());
                        _values[key] = value;
                    }
                }
            }
        }

        private static int FindSeparator(string line)
        {
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '=' || c == ':')
                {
                    return i;
                }
                if (char.IsWhiteSpace(c))
                {
                    return i;
                }
            }
            return -1;
        }

        private static string Unescape(string value)
        {
            if (value == null || value.IndexOf('\\') < 0)
            {
                return value;
            }
            return value.Replace("\\:", ":").Replace("\\=", "=").Replace("\\\\", "\\");
        }
    }

    /// <summary>
    /// Portage de utilitaire.PropertiesLoader (chargement de apj.properties).
    /// Singleton thread-safe, comme l'implémentation Java.
    /// </summary>
    public sealed class PropertiesLoader
    {
        private static readonly object SyncRoot = new object();
        private static volatile PropertiesLoader _instance;
        private Properties _properties;

        private PropertiesLoader()
        {
            _properties = new Properties();
            try
            {
                string path = LocateApjProperties();
                if (path != null)
                {
                    using (FileStream stream = File.OpenRead(path))
                    {
                        _properties.Load(stream);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("PropertiesLoader : impossible de charger apj.properties : " + ex.Message);
            }
        }

        public static PropertiesLoader GetInstance()
        {
            if (_instance == null)
            {
                lock (SyncRoot)
                {
                    if (_instance == null)
                    {
                        _instance = new PropertiesLoader();
                    }
                }
            }
            return _instance;
        }

        public Properties GetProperties()
        {
            return _properties;
        }

        public void SetProperties(Properties properties)
        {
            _properties = properties ?? new Properties();
        }

        private static string LocateApjProperties()
        {
            string[] candidates = new string[]
            {
                Path.Combine(AppContext.BaseDirectory ?? ".", "apj.properties"),
                Path.Combine(Directory.GetCurrentDirectory(), "apj.properties"),
                Path.Combine(Directory.GetCurrentDirectory(), "src", "apj.properties"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "apj.properties")
            };

            foreach (string candidate in candidates)
            {
                if (!string.IsNullOrEmpty(candidate) && File.Exists(candidate))
                {
                    return candidate;
                }
            }
            return null;
        }
    }
}
