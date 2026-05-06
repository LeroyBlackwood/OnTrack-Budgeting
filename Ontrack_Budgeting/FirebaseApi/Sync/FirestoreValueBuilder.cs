using System.Globalization;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public static class FirestoreValueBuilder
    {
        // Converts an object to a Firestore-compatible dictionary of fields
        public static Dictionary<string, object?> ToFirestoreFields(object source)
        {
            var result = new Dictionary<string, object?>();
            var props = source.GetType().GetProperties();

            foreach (var prop in props)
            {
                var value = prop.GetValue(source);
                result[prop.Name] = ToFirestoreValue(value);
            }

            return result;
        }

        // Converts a single value to a Firestore-compatible dictionary
        public static object ToFirestoreValue(object? value)
        {
            if (value == null)
                return new Dictionary<string, object?> { ["nullValue"] = null };

            return value switch
            {
                string s => new Dictionary<string, object?> { ["stringValue"] = s },
                bool b => new Dictionary<string, object?> { ["booleanValue"] = b },
                int i => new Dictionary<string, object?> { ["integerValue"] = i.ToString(CultureInfo.InvariantCulture) },
                long l => new Dictionary<string, object?> { ["integerValue"] = l.ToString(CultureInfo.InvariantCulture) },
                decimal d => new Dictionary<string, object?> { ["doubleValue"] = (double)d },
                double d => new Dictionary<string, object?> { ["doubleValue"] = d },
                float f => new Dictionary<string, object?> { ["doubleValue"] = f },
                DateTime dt => new Dictionary<string, object?> { ["timestampValue"] = dt.ToUniversalTime().ToString("O") },
                DateTimeOffset dto => new Dictionary<string, object?> { ["timestampValue"] = dto.ToUniversalTime().ToString("O") },
                _ => new Dictionary<string, object?> { ["stringValue"] = JsonSerializer.Serialize(value) }
            };
        }
    }
}
    