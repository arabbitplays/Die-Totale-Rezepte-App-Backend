using System.Text.Json;
using System.Text.Json.Serialization;

namespace DtraBackend.Serialization;

/// <summary>
/// Shared serializer settings. Numbers are read from JSON strings as well because the
/// Angular client sends amounts such as <c>"350.0"</c>, while also accepting real numbers.
/// </summary>
public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Storage = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };
}
