namespace PokeNotebook.Models;

public static class EggColors
{
    private static readonly IReadOnlyDictionary<string, string> Colors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["black"] = "#303030",
        ["blue"] = "#6390F0",
        ["brown"] = "#A5825A",
        ["gray"] = "#A8A8A8",
        ["green"] = "#7AC74C",
        ["pink"] = "#EE99AC",
        ["purple"] = "#A33EA1",
        ["red"] = "#EE8130",
        ["white"] = "#F8F8F8",
        ["yellow"] = "#F7D02C"
    };

    public static Microsoft.Maui.Graphics.Color GetFor(string? colorName)
        => Microsoft.Maui.Graphics.Color.FromArgb(
            Colors.TryGetValue(colorName ?? string.Empty, out var color) ? color : Colors["white"]);
}

public static class EggImages
{
    public static string GetFor(string? colorName) => "egg.jpg";
}