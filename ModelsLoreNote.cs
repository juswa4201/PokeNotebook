using SQLite;
namespace PokeNotebook.Models;

public class LoreNote
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int PokemonId { get; set; }
    public string PokemonName { get; set; } = string.Empty;
    public string OfficialEntry { get; set; } = string.Empty;
    public string MyNotes { get; set; } = string.Empty;
    public DateTime LastEdited { get; set; }

    /// <summary>Stored sprite URL. Nullable so pre-existing rows (added via auto-migration) stay valid.</summary>
    public string? SpriteUrl { get; set; }

    /// <summary>Resolves a sprite for old notes and replaces broken Gen 8 icon URLs.</summary>
    [Ignore] public string ResolvedSpriteUrl => !string.IsNullOrWhiteSpace(SpriteUrl) && !SpriteUrl.Contains("generation-viii/icons", StringComparison.OrdinalIgnoreCase)
        ? SpriteUrl!
        : PokemonId > 0 ? DefaultSpriteUrl(PokemonId) : string.Empty;

    [Ignore] public string DisplayName => string.IsNullOrWhiteSpace(PokemonName)
        ? "???"
        : char.ToUpperInvariant(PokemonName[0]) + PokemonName[1..];

    [Ignore] public string NoteText => string.IsNullOrWhiteSpace(MyNotes) ? "No field note recorded." : MyNotes;

    public static string DefaultSpriteUrl(int id)
        => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{id}.png";
}
