using System.Globalization;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public static class FirestoreDocumentParser
    {
        public static Dictionary<string, JsonElement> ReadFields(JsonElement document)
        {
            if (!document.TryGetProperty("fields", out var fieldsElement))
                return new Dictionary<string, JsonElement>();

            var result = new Dictionary<string, JsonElement>();
            foreach (var property in fieldsElement.EnumerateObject())
                result[property.Name] = property.Value;

            return result;
        }

        public static string? GetString(Dictionary<string, JsonElement> fields, string key)
        {
            if (!fields.TryGetValue(key, out var value)) return null;
            return value.TryGetProperty("stringValue", out var s) ? s.GetString() : null;
        }

        public static bool GetBool(Dictionary<string, JsonElement> fields, string key)
        {
            if (!fields.TryGetValue(key, out var value)) return false;
            return value.TryGetProperty("booleanValue", out var b) && b.GetBoolean();
        }

        public static decimal GetDecimal(Dictionary<string, JsonElement> fields, string key)
        {
            if (!fields.TryGetValue(key, out var value)) return 0m;

            if (value.TryGetProperty("doubleValue", out var d))
                return Convert.ToDecimal(d.GetDouble(), CultureInfo.InvariantCulture);

            if (value.TryGetProperty("integerValue", out var i) && decimal.TryParse(i.GetString(), out var dec))
                return dec;

            return 0m;
        }

        public static int GetInt(Dictionary<string, JsonElement> fields, string key)
        {
            if (!fields.TryGetValue(key, out var value)) return 0;

            if (value.TryGetProperty("integerValue", out var i) && int.TryParse(i.GetString(), out var parsed))
                return parsed;

            return 0;
        }

        public static DateTime GetDateTime(Dictionary<string, JsonElement> fields, string key)
        {
            if (!fields.TryGetValue(key, out var value)) return DateTime.MinValue;

            if (value.TryGetProperty("timestampValue", out var ts) && DateTime.TryParse(ts.GetString(), out var dt))
                return DateTime.SpecifyKind(dt, DateTimeKind.Utc);

            return DateTime.MinValue;
        }
    }
}
    