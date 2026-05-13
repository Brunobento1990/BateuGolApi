using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Model;

public static class JsonSerializeModel
{
    private static readonly JsonSerializerOptions _options = new()
    {

        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };
    
    public static JsonSerializerOptions Options()
    {
        return _options;
    }

    public static StringContent ToJson<T>(T body)
    {
        return new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
    }

    public static T? FromJson<T>(Stream body)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(body, _options);
        }
        catch (Exception ex)
        {
            return default;
        }
    }
}