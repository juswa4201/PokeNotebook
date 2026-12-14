using System.Text.Json.Serialization;

namespace PokeNotebook.Models;

public sealed class BulbagardenResponse
{
    [JsonPropertyName("query")] public BulbagardenQuery? Query { get; set; }
}

public sealed class BulbagardenQuery
{
    [JsonPropertyName("pages")] public Dictionary<string, BulbagardenPage> Pages { get; set; } = new();
}

public sealed class BulbagardenPage
{
    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
    [JsonPropertyName("imageinfo")] public List<BulbagardenImageInfo> ImageInfo { get; set; } = new();
}

public sealed class BulbagardenImageInfo
{
    [JsonPropertyName("url")] public string Url { get; set; } = string.Empty;
}

public sealed record BulbagardenImage(string Title, string Url);
