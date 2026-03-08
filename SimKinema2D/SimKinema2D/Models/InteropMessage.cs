using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimKinema2D.Models;

public class InteropMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public JsonElement Data { get; set; }
}

public class UpdateFunctionData
{
    [JsonPropertyName("objectId")]
    public string ObjectId { get; set; } = string.Empty;

    [JsonPropertyName("newFunction")]
    public string NewFunction { get; set; } = string.Empty;
}
public class InitializeSceneData
{
    [JsonPropertyName("objects")]
    public System.Collections.Generic.IEnumerable<SimObject> Objects { get; set; } = System.Linq.Enumerable.Empty<SimObject>();
}
