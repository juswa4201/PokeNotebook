using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using PokeNotebook.Models;
namespace PokeNotebook.Services;

public class PokeApiService
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://pokeapi.co/api/v2/") };
    private IReadOnlyList<PokemonIndexEntry>? _pokemonIndex;
    private Dictionary<string, string>? _animeLore;

    public static string SanitizePixelText(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        var replaced = text
            .Replace('\n', ' ')
            .Replace('\f', ' ')
            .Replace('\r', ' ')
            .Replace('\u2018', '\'')
            .Replace('\u2019', '\'')
            .Replace('\u201C', '"')
            .Replace('\u201D', '"')
            .Replace('\u2013', '-')
            .Replace('\u2014', '-');
        var decomposed = replaced.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).Trim();
    }

    public async Task<string> GetAnimeLoreAsync(int speciesId)
    {
        if (_animeLore is null)
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("anime_lore.json");
                _animeLore = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(stream) ?? new();
            }
            catch
            {
                _animeLore = new();
            }
        }

        if (_animeLore.TryGetValue(speciesId.ToString(), out var lore) && !string.IsNullOrWhiteSpace(lore))
            return SanitizePixelText(lore);

        return "No anime field archive recorded for this species yet. Check Fun Fact below for Pokedex trivia.";
    }

    public async Task<IReadOnlyList<PokemonIndexEntry>> GetPokemonIndexAsync()
    {
        if (_pokemonIndex is not null) return _pokemonIndex;
        var list = await GetRequiredAsync<PokemonListResponse>("pokemon?limit=1025");
        _pokemonIndex = list.Results
            .Select(r => new PokemonIndexEntry(ParseIdFromUrl(r.Url), r.Name))
            .Where(e => e.Id > 0)
            .ToList();
        return _pokemonIndex;
    }

    private static int ParseIdFromUrl(string url)
    {
        var trimmed = url.TrimEnd('/');
        var idx = trimmed.LastIndexOf('/');
        return idx >= 0 && int.TryParse(trimmed[(idx + 1)..], out var id) ? id : 0;
    }

    public Task<PokemonSpeciesDto> GetSpeciesAsync(string nameOrId)
        => GetRequiredAsync<PokemonSpeciesDto>($"pokemon-species/{nameOrId.Trim().ToLower()}");

    public Task<PokemonDto> GetPokemonAsync(int id)
        => GetRequiredAsync<PokemonDto>($"pokemon/{id}");

    public Task<EvolutionChainDto> GetEvolutionChainAsync(string url)
        => GetRequiredAsync<EvolutionChainDto>(url);

    public Task<MoveDto> GetMoveAsync(string nameOrUrl)
        => GetRequiredAsync<MoveDto>(nameOrUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? nameOrUrl : $"move/{nameOrUrl}");

    private async Task<T> GetRequiredAsync<T>(string requestUri)
        => await _http.GetFromJsonAsync<T>(requestUri)
            ?? throw new InvalidOperationException($"PokéAPI returned no data for '{requestUri}'.");
}

public sealed class PokemonListResponse
{
    public List<NamedResourceUrl> Results { get; set; } = new();
}

public sealed record PokemonIndexEntry(int Id, string Name)
{
    public string DisplayText => $"#{Id:0000} {Name.ToUpperInvariant()}";
}