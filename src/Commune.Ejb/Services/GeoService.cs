using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Nodes;
using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

namespace commune.Services;

/// <summary>
/// Lecture et écriture dédiées des colonnes GEOJSON (CLOB), jamais mappées par
/// le framework, plus export FeatureCollection pour la carte (docs/projet.md §6).
/// </summary>
public sealed class GeoService
{
    public string ReadGeometry(DbConnection connection, string table, string id)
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

    public void WriteGeometry(DbConnection connection, string table, string id, string geojson)
    {
        string sql = table switch
        {
            "commune" => "UPDATE commune SET geojson = :geo WHERE id = :id",
            "fokontany" => "UPDATE fokontany SET geojson = :geo WHERE id = :id",
            _ => throw new ArgumentOutOfRangeException(nameof(table), "Table géographique inconnue.")
        };
        using DbCommand command = UtilDB.CreateCommand(connection);
        command.CommandText = sql;
        OracleParameter geo = new("geo", OracleDbType.Clob) { Value = (object)geojson ?? DBNull.Value };
        OracleParameter idParameter = new("id", OracleDbType.Varchar2) { Value = id };
        command.Parameters.Add(geo);
        command.Parameters.Add(idParameter);
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Élément géographique introuvable : " + id);
    }

    public bool ValidateGeometry(string json, out string normalized, out string error)
    {
        normalized = null;
        error = null;
        if (string.IsNullOrWhiteSpace(json))
            return true; // géométrie facultative

        JsonNode node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException ex)
        {
            error = "GeoJSON invalide : " + ex.Message;
            return false;
        }

        if (node is not JsonObject root
            || root["type"] is not JsonValue typeValue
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

        JsonObject clean = new() { ["type"] = type, ["coordinates"] = coordinates.DeepClone() };
        normalized = clean.ToJsonString();
        return true;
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
                if (string.IsNullOrWhiteSpace(error))
                    error = "Chaque polygone d'un MultiPolygon doit être un tableau d'anneaux.";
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
                if (pointNode is not JsonArray point || point.Count < 2)
                {
                    error = "Chaque point doit être un couple [longitude, latitude].";
                    return false;
                }
                if (!TryNumber(point[0], out double lon) || !TryNumber(point[1], out double lat))
                {
                    error = "Coordonnées non numériques.";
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
            if (first.Value.lon != last.Value.lon || first.Value.lat != last.Value.lat)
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
        if (jsonValue.TryGetValue(out double d)) { value = d; return true; }
        if (jsonValue.TryGetValue(out int i)) { value = i; return true; }
        if (jsonValue.TryGetValue(out long l)) { value = l; return true; }
        if (jsonValue.TryGetValue(out decimal m)) { value = (double)m; return true; }
        return false;
    }

    public string CommunesGeoJson(DbConnection connection)
    {
        List<GeoFeature> features = new();
        foreach (GeometryRow row in LoadGeometryRows(connection, "commune", null))
        {
            JsonNode geometry = ParseGeometry(row.geojson);
            if (geometry == null) continue;
            features.Add(new GeoFeature(row.id, row.nom, geometry));
        }
        return FeatureCollection(features);
    }

    public string FokontanyGeoJson(DbConnection connection, string idCommune)
    {
        List<GeoFeature> features = new();
        foreach (GeometryRow row in LoadGeometryRows(connection, "fokontany", idCommune))
        {
            JsonNode geometry = ParseGeometry(row.geojson);
            if (geometry == null) continue;
            features.Add(new GeoFeature(row.id, row.nom, geometry));
        }
        return FeatureCollection(features);
    }

    public string LogementsGeoJson(DbConnection connection, string idFokontany)
    {
        List<GeoFeature> features = new();
        string sql = "SELECT id, nom, longitude, latitude FROM logement WHERE longitude IS NOT NULL AND latitude IS NOT NULL";
        List<object> parameters = new();
        if (!string.IsNullOrWhiteSpace(idFokontany))
        {
            sql += " AND idfokontany = ?";
            parameters.Add(idFokontany);
        }
        sql += " ORDER BY nom, id";
        foreach (LogementPoint row in Data.Db.Query<LogementPoint>(connection, sql, parameters.ToArray()))
        {
            JsonObject geometry = new()
            {
                ["type"] = "Point",
                ["coordinates"] = new JsonArray(row.longitude.Value, row.latitude.Value)
            };
            features.Add(new GeoFeature(row.id, row.nom, geometry));
        }
        return FeatureCollection(features);
    }

    private List<GeometryRow> LoadGeometryRows(DbConnection connection, string table, string parentId)
    {
        string sql;
        object[] args;
        if (table == "commune")
        {
            sql = "SELECT id, nom FROM commune";
            args = Array.Empty<object>();
        }
        else if (string.IsNullOrWhiteSpace(parentId))
        {
            sql = "SELECT id, nom FROM fokontany";
            args = Array.Empty<object>();
        }
        else
        {
            sql = "SELECT id, nom FROM fokontany WHERE idcommune = ?";
            args = new object[] { parentId };
        }
        List<GeometryRow> rows = Data.Db.Query<GeometryRow>(connection, sql + " ORDER BY nom, id", args);
        foreach (GeometryRow row in rows)
        {
            row.geojson = ReadGeometry(connection, table, row.id);
        }
        return rows;
    }

    private static JsonNode ParseGeometry(string geojson)
    {
        if (string.IsNullOrWhiteSpace(geojson)) return null;
        try
        {
            JsonNode node = JsonNode.Parse(geojson);
            if (node?["type"] is not JsonValue typeValue || !typeValue.TryGetValue(out string type)
                || (type != "Polygon" && type != "MultiPolygon")) return null;
            return node;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string FeatureCollection(List<GeoFeature> features)
    {
        JsonArray array = new();
        foreach (GeoFeature feature in features)
        {
            array.Add(new JsonObject
            {
                ["type"] = "Feature",
                ["properties"] = new JsonObject
                {
                    ["id"] = feature.id,
                    ["nom"] = feature.nom
                },
                ["geometry"] = feature.geometry
            });
        }
        JsonObject collection = new() { ["type"] = "FeatureCollection", ["features"] = array };
        return collection.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    private sealed class GeoFeature
    {
        public GeoFeature(string id, string nom, JsonNode geometry)
        {
            this.id = id;
            this.nom = nom;
            this.geometry = geometry;
        }
        public string id { get; }
        public string nom { get; }
        public JsonNode geometry { get; }
    }

    private sealed class GeometryRow
    {
        public string id { get; set; }
        public string nom { get; set; }
        public string geojson { get; set; }
    }

    private sealed class LogementPoint
    {
        public string id { get; set; }
        public string nom { get; set; }
        public double? longitude { get; set; }
        public double? latitude { get; set; }
    }
}
