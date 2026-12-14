using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Nodes;
using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

namespace commune;

public static class GeoJson
{
    public static string ReadGeometry(DbConnection connection, string table, string id)
    {
        string sql = table switch
        {
            "commune" => "SELECT geojson FROM commune WHERE id = ?",
            "fokontany" => "SELECT geojson FROM fokontany WHERE id = ?",
            _ => throw new ArgumentOutOfRangeException(nameof(table), "Table géographique inconnue.")
        };
        using DbCommand command = UtilDB.CreateCommand(connection);
        command.CommandText = sql;
        Data.Db.Bind(command, new object[] { id });
        using DbDataReader reader = command.ExecuteReader();
        if (!reader.Read() || reader.IsDBNull(0)) return null;
        return reader.GetString(0);
    }

    public static void WriteGeometry(DbConnection connection, string table, string id, string geojson)
    {
        string sql = table switch
        {
            "commune" => "UPDATE commune SET geojson = :geo WHERE id = :id",
            "fokontany" => "UPDATE fokontany SET geojson = :geo WHERE id = :id",
            _ => throw new ArgumentOutOfRangeException(nameof(table), "Table géographique inconnue.")
        };
        using DbCommand command = UtilDB.CreateCommand(connection);
        command.CommandText = sql;
        command.Parameters.Add(new OracleParameter("geo", OracleDbType.Clob) { Value = (object)geojson ?? DBNull.Value });
        command.Parameters.Add(new OracleParameter("id", OracleDbType.Varchar2) { Value = id });
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Élément géographique introuvable : " + id);
    }

    public static bool Validate(string json, out string normalized, out string error)
    {
        normalized = null;
        error = null;
        if (string.IsNullOrWhiteSpace(json)) return true;

        JsonNode node;
        try { node = JsonNode.Parse(json); }
        catch (JsonException exception)
        {
            error = "GeoJSON invalide : " + exception.Message;
            return false;
        }

        if (node is not JsonObject root || root["type"] is not JsonValue typeValue
            || !typeValue.TryGetValue(out string type))
        {
            error = "Le GeoJSON doit être un objet avec un champ type.";
            return false;
        }
        if (type != "Polygon" && type != "MultiPolygon")
        {
            error = "Seules les géométries Polygon et MultiPolygon sont acceptées.";
            return false;
        }
        if (root["coordinates"] is not JsonArray coordinates)
        {
            error = "Le GeoJSON doit contenir un tableau coordinates.";
            return false;
        }

        bool valid = type == "Polygon"
            ? ValidatePolygon(coordinates, out error)
            : ValidateMultiPolygon(coordinates, out error);
        if (!valid) return false;
        normalized = new JsonObject { ["type"] = type, ["coordinates"] = coordinates.DeepClone() }.ToJsonString();
        return true;
    }

    public static string Communes(DbConnection connection)
    {
        return FeatureCollection(connection, "commune", null);
    }

    public static string Fokontany(DbConnection connection, string idCommune, string idFokontany = null)
    {
        return FeatureCollection(connection, "fokontany", idCommune, idFokontany);
    }

    public static string Logements(DbConnection connection, string idFokontany)
    {
        string sql = "SELECT id, nom, longitude, latitude FROM logement WHERE longitude IS NOT NULL AND latitude IS NOT NULL";
        List<object> parameters = new();
        if (!string.IsNullOrWhiteSpace(idFokontany))
        {
            sql += " AND idfokontany = ?";
            parameters.Add(idFokontany);
        }
        List<Logement> rows = Data.Db.Query<Logement>(connection, sql + " ORDER BY nom, id", parameters.ToArray());
        List<JsonObject> features = new();
        foreach (Logement row in rows)
        {
            features.Add(new JsonObject
            {
                ["type"] = "Feature",
                ["properties"] = new JsonObject { ["id"] = row.id, ["nom"] = row.nom },
                ["geometry"] = new JsonObject
                {
                    ["type"] = "Point",
                    ["coordinates"] = new JsonArray(row.longitude.Value, row.latitude.Value)
                }
            });
        }
        return Serialize(features);
    }

    private static string FeatureCollection(DbConnection connection, string table, string parentId, string ownId = null)
    {
        string sql;
        object[] parameters;
        if (table == "commune")
        {
            sql = "SELECT id, nom FROM commune";
            parameters = Array.Empty<object>();
        }
        else
        {
            sql = "SELECT id, nom FROM fokontany";
            List<string> conditions = new();
            List<object> filters = new();
            if (!string.IsNullOrWhiteSpace(parentId))
            {
                conditions.Add("idcommune = ?");
                filters.Add(parentId);
            }
            if (!string.IsNullOrWhiteSpace(ownId))
            {
                conditions.Add("id = ?");
                filters.Add(ownId);
            }
            if (conditions.Count > 0) sql += " WHERE " + string.Join(" AND ", conditions);
            parameters = filters.ToArray();
        }

        List<JsonObject> features = new();
        if (table == "commune")
        {
            foreach (CommuneLib row in Data.Db.Query<CommuneLib>(connection, sql + " ORDER BY nom, id", parameters))
                AddFeature(features, connection, table, row.id, row.nom);
        }
        else
        {
            foreach (FokontanyLib row in Data.Db.Query<FokontanyLib>(connection, sql + " ORDER BY nom, id", parameters))
                AddFeature(features, connection, table, row.id, row.nom);
        }
        return Serialize(features);
    }

    private static void AddFeature(List<JsonObject> features, DbConnection connection, string table, string id, string nom)
    {
        JsonNode geometry = ParseGeometry(ReadGeometry(connection, table, id));
        if (geometry == null) return;
        features.Add(new JsonObject
        {
            ["type"] = "Feature",
            ["properties"] = new JsonObject { ["id"] = id, ["nom"] = nom },
            ["geometry"] = geometry
        });
    }

    private static bool ValidateMultiPolygon(JsonArray polygons, out string error)
    {
        error = null;
        if (polygons.Count == 0)
        {
            error = "MultiPolygon sans polygone.";
            return false;
        }
        foreach (JsonNode polygon in polygons)
        {
            if (polygon is not JsonArray rings || !ValidatePolygon(rings, out error))
            {
                if (string.IsNullOrWhiteSpace(error)) error = "Chaque polygone d'un MultiPolygon doit être un tableau d'anneaux.";
                return false;
            }
        }
        return true;
    }

    private static bool ValidatePolygon(JsonArray rings, out string error)
    {
        error = null;
        if (rings.Count == 0)
        {
            error = "Polygon sans anneau.";
            return false;
        }
        foreach (JsonNode ringNode in rings)
        {
            if (ringNode is not JsonArray ring || ring.Count < 4)
            {
                error = "Chaque anneau doit contenir au moins 4 points.";
                return false;
            }
            (double lon, double lat)? first = null;
            (double lon, double lat)? last = null;
            foreach (JsonNode pointNode in ring)
            {
                if (pointNode is not JsonArray point || point.Count < 2
                    || !TryNumber(point[0], out double lon) || !TryNumber(point[1], out double lat))
                {
                    error = "Chaque point doit être un couple numérique [longitude, latitude].";
                    return false;
                }
                if (lon < -180 || lon > 180 || lat < -90 || lat > 90)
                {
                    error = "Coordonnées hors des bornes WGS84.";
                    return false;
                }
                first ??= (lon, lat);
                last = (lon, lat);
            }
            if (first.Value != last.Value)
            {
                error = "L'anneau doit être fermé (dernier point = premier point).";
                return false;
            }
        }
        return true;
    }

    private static bool TryNumber(JsonNode node, out double value)
    {
        value = 0;
        if (node is not JsonValue jsonValue) return false;
        if (jsonValue.TryGetValue(out double number)) { value = number; return true; }
        if (jsonValue.TryGetValue(out int integer)) { value = integer; return true; }
        if (jsonValue.TryGetValue(out long longValue)) { value = longValue; return true; }
        if (jsonValue.TryGetValue(out decimal decimalValue)) { value = (double)decimalValue; return true; }
        return false;
    }

    private static JsonNode ParseGeometry(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            JsonNode node = JsonNode.Parse(json);
            if (node?["type"] is not JsonValue typeValue || !typeValue.TryGetValue(out string type)
                || (type != "Polygon" && type != "MultiPolygon")) return null;
            return node;
        }
        catch (JsonException) { return null; }
    }

    private static string Serialize(List<JsonObject> features)
    {
        JsonArray array = new();
        foreach (JsonObject feature in features) array.Add(feature);
        return new JsonObject { ["type"] = "FeatureCollection", ["features"] = array }
            .ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }
}
