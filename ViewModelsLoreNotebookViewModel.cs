using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeNotebook.Models;
using PokeNotebook.Services;
namespace PokeNotebook.ViewModels;

[QueryProperty(nameof(PokemonIdQuery), "pokemonId")]
public partial class LoreNotebookViewModel : ObservableObject, IQueryAttributable
{
    private readonly PokeApiService _api;
    private readonly DatabaseService _db;
    public LoreNotebookViewModel(PokeApiService api, DatabaseService db) { _api = api; _db = db; }

    public ObservableCollection<LoreNote> Notes { get; } = new();
    public ObservableCollection<PokemonTypeBadge> PokemonTypes { get; } = new();
    public ObservableCollection<PokemonSpriteOption> PokemonSprites { get; } = new();
    public ObservableCollection<PokemonStatRow> Stats { get; } = new();
    public ObservableCollection<EvolutionStage> EvolutionStages { get; } = new();
    public ObservableCollection<PokemonIndexEntry> Suggestions { get; } = new();
    public bool HasSuggestions => Suggestions.Count > 0;
    private bool _suppressSuggestions;
    public bool HasNoNotes => Notes.Count == 0;
    public bool HasMultipleSprites => PokemonSprites.Count > 1;
    public bool QuerySearchRequested => _querySearchRequested;
    [ObservableProperty] private string searchName = "pikachu";
    [ObservableProperty] private string pokemonName = string.Empty;
    [ObservableProperty] private int pokemonId;
    private string _pokemonIdQuery = string.Empty;
    public string PokemonIdQuery
    {
        get => _pokemonIdQuery;
        set
        {
            if (string.Equals(_pokemonIdQuery, value, StringComparison.Ordinal)) return;
            _pokemonIdQuery = value;
            SearchName = value;
            _querySearchRequested = true;
            _ = SearchCommand.ExecuteAsync(null);
        }
    }
    [ObservableProperty] private string officialEntry = string.Empty;
    [ObservableProperty] private string evolutionLine = string.Empty;
    [ObservableProperty] private string habitat = string.Empty;
    public double HabitatFontSize => string.IsNullOrWhiteSpace(Habitat) || Habitat == "—"
        ? 13
        : Habitat.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 2 ? 18 : 13;
    [ObservableProperty] private string genus = "—";
    [ObservableProperty] private string heightText = "—";
    [ObservableProperty] private string weightText = "—";
    [ObservableProperty] private string abilitiesText = "—";
    [ObservableProperty] private string genderText = "—";
    [ObservableProperty] private string captureRate = "—";
    [ObservableProperty] private string baseHappiness = "—";
    [ObservableProperty] private string growthRate = "—";
    [ObservableProperty] private string eggGroupsText = "—";
    [ObservableProperty] private string hatchStepsText = "—";
    [ObservableProperty] private string generationText = "—";
    [ObservableProperty] private string classText = "—";
    [ObservableProperty] private string totalStatsText = "—";
    [ObservableProperty] private string myNotes = string.Empty;
    [ObservableProperty] private string status = string.Empty;
    [ObservableProperty] private string currentSpriteImageUrl = string.Empty;
    [ObservableProperty] private string currentSpriteLabel = string.Empty;
    private int _currentSpriteIndex;
    private bool _querySearchRequested;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("pokemonId", out var value)) return;

        PokemonIdQuery = Convert.ToString(value) ?? "";
    }

    [RelayCommand]
    private async Task LoadNotes()
    {
        Notes.Clear();
        foreach (var n in await _db.GetNotesAsync()) Notes.Add(n);
        OnPropertyChanged(nameof(HasNoNotes));
        RebuildPcBox();
    }

    partial void OnSearchNameChanged(string value)
    {
        if (_suppressSuggestions) return;
        _ = UpdateSuggestionsAsync(value);
    }

    private async Task UpdateSuggestionsAsync(string query)
    {
        var q = query?.Trim() ?? string.Empty;
        if (q.Length == 0)
        {
            Suggestions.Clear();
            OnPropertyChanged(nameof(HasSuggestions));
            return;
        }
        try
        {
            var index = await _api.GetPokemonIndexAsync();
            if (!string.Equals(SearchName?.Trim(), q, StringComparison.Ordinal)) return;
            var matches = index
                .Where(e => e.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || e.Id.ToString().Contains(q, StringComparison.Ordinal))
                .OrderByDescending(e => e.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase) || e.Id.ToString().StartsWith(q, StringComparison.Ordinal))
                .ThenBy(e => e.Id)
                .Take(6)
                .ToList();
            Suggestions.Clear();
            foreach (var m in matches) Suggestions.Add(m);
            OnPropertyChanged(nameof(HasSuggestions));
        }
        catch { /* offline */ }
    }

    [RelayCommand]
    private async Task SelectSuggestion(PokemonIndexEntry? entry)
    {
        if (entry is null) return;
        _suppressSuggestions = true;
        SearchName = entry.Name;
        _suppressSuggestions = false;
        Suggestions.Clear();
        OnPropertyChanged(nameof(HasSuggestions));
        await Search();
    }

    [RelayCommand]
    private async Task Search()
    {
        Suggestions.Clear();
        OnPropertyChanged(nameof(HasSuggestions));
        if (string.IsNullOrWhiteSpace(SearchName))
        {
            Status = "Enter a Pokémon name or Pokédex number.";
            return;
        }

        PokemonId = 0;
        PokemonName = "";
        OfficialEntry = "";
        PokemonTypes.Clear();
        PokemonSprites.Clear();
        CurrentSpriteImageUrl = string.Empty;
        CurrentSpriteLabel = string.Empty;
        _currentSpriteIndex = 0;
        Stats.Clear();
        EvolutionStages.Clear();
        EvolutionLine = "";
        Habitat = "";
        ResetFacts();
        ResetProfileExtras();
        try
        {
            var species = await _api.GetSpeciesAsync(SearchName);
            var pokemon = await _api.GetPokemonAsync(species.Id);
            EvolutionChainDto? evolution = null;

            PokemonId = species.Id;
            PokemonName = PokeApiService.SanitizePixelText(species.Name);
            var englishEntry = species.FlavorTexts.FirstOrDefault(f => f.Language.Name == "en");
            OfficialEntry = PokeApiService.SanitizePixelText(englishEntry?.Text);
            foreach (var type in pokemon.Types ?? new List<PokemonTypeSlot>())
            {
                PokemonTypes.Add(new PokemonTypeBadge(type.Type.Name));
            }
            if (species.Id <= 493)
            {
                PokemonSprites.Add(new PokemonSpriteOption("DIAMOND / PEARL", GetGen4SpriteUrl("diamond-pearl", species.Id)));
                PokemonSprites.Add(new PokemonSpriteOption("PLATINUM", GetGen4SpriteUrl("platinum", species.Id)));
                PokemonSprites.Add(new PokemonSpriteOption("HEARTGOLD / SOULSILVER", GetGen4SpriteUrl("heartgold-soulsilver", species.Id)));
            }
            PokemonSprites.Add(new PokemonSpriteOption(
                "OFFICIAL ARTWORK",
                $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{species.Id}.png"));
            OnPropertyChanged(nameof(HasMultipleSprites));
            SetCurrentSprite();
            PopulateFacts(species, pokemon);

            if (species.EvolutionChain is { Url: { Length: > 0 } evolutionUrl })
            {
                try
                {
                    evolution = await _api.GetEvolutionChainAsync(evolutionUrl);
                }
                catch (HttpRequestException) { }
                catch (TaskCanceledException) { }
                catch (JsonException) { }
            }

            PopulateEvolution(evolution);
            Habitat = FormatName(species.Habitat?.Name, "Not classified");
            OnPropertyChanged(nameof(HabitatFontSize));
            UpdateHexStats();
            await PopulateLoreAsync(species);
            await PopulateMovesAsync(pokemon);
            Status = "";
        }
        catch (HttpRequestException) { Status = "Pokémon not found, or you're offline."; }
        catch (TaskCanceledException) { Status = "The PokéAPI request timed out."; }
        catch (JsonException) { Status = "PokéAPI returned invalid data."; }
    }

    [RelayCommand]
    private void NextSprite()
    {
        if (PokemonSprites.Count < 2) return;
        _currentSpriteIndex = (_currentSpriteIndex + 1) % PokemonSprites.Count;
        SetCurrentSprite();
    }

    private void SetCurrentSprite()
    {
        if (PokemonSprites.Count == 0)
        {
            CurrentSpriteImageUrl = string.Empty;
            CurrentSpriteLabel = string.Empty;
            return;
        }

        var sprite = PokemonSprites[_currentSpriteIndex % PokemonSprites.Count];
        CurrentSpriteImageUrl = sprite.ImageUrl;
        CurrentSpriteLabel = sprite.Label;
    }

    private static string GetGen4SpriteUrl(string version, int id)
        => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/versions/generation-iv/{version}/{id}.png";

    private void ResetFacts()
    {
        Genus = HeightText = WeightText = AbilitiesText = GenderText = CaptureRate = BaseHappiness = GrowthRate = EggGroupsText = HatchStepsText = GenerationText = ClassText = TotalStatsText = "—";
    }

    private void PopulateFacts(PokemonSpeciesDto species, PokemonDto pokemon)
    {
        Genus = PokeApiService.SanitizePixelText(species.Genera?.FirstOrDefault(g => string.Equals(g.Language?.Name, "en", StringComparison.OrdinalIgnoreCase))?.Genus ?? "—");
        HeightText = pokemon.Height is int height ? $"{height / 10.0:0.0} m" : "—";
        WeightText = pokemon.Weight is int weight ? $"{weight / 10.0:0.0} kg" : "—";
        var abilities = pokemon.Abilities?.Where(a => !string.IsNullOrWhiteSpace(a.Ability?.Name)).Select(a => FormatName(a.Ability!.Name, "—") + (a.IsHidden == true ? " (hidden)" : "")).ToList();
        AbilitiesText = abilities is { Count: > 0 } ? string.Join(", ", abilities) : "—";
        GenderText = species.GenderRate is -1 ? "Genderless" : species.GenderRate is int rate ? $"{100 - rate / 8.0:0.0}% ♂ / {rate / 8.0:0.0}% ♀" : "—";
        CaptureRate = species.CaptureRate is int capture ? capture.ToString() : "—";
        BaseHappiness = species.BaseHappiness is int happiness ? happiness.ToString() : "—";
        GrowthRate = FormatName(species.GrowthRate?.Name, "—");
        EggGroupsText = species.EggGroups is { Count: > 0 } groups ? string.Join(", ", groups.Select(g => FormatName(g.Name, "—"))) : "—";
        HatchStepsText = species.HatchCounter is int hatchCounter ? $"{(hatchCounter + 1) * 255:N0}" : "—";
        GenerationText = FormatGeneration(species.Generation?.Name);
        ClassText = species.IsBaby == true ? "Baby" : species.IsLegendary == true ? "Legendary" : species.IsMythical == true ? "Mythical" : "Standard";

        var stats = pokemon.Stats?.Where(s => s.Stat is not null && s.BaseStat is not null).Select(s =>
        {
            var value = s.BaseStat!.Value;
            return new PokemonStatRow(GetStatLabel(s.Stat!.Name), value, value / 255.0, GetStatColor(value));
        }).ToList() ?? new List<PokemonStatRow>();
        foreach (var stat in stats) Stats.Add(stat);
        TotalStatsText = stats.Count > 0 ? stats.Sum(s => s.Value).ToString() : "—";
    }

    private void PopulateEvolution(EvolutionChainDto? evolution)
    {
        if (evolution?.Chain is null)
        {
            EvolutionStages.Add(new EvolutionStage("No evolution data", "—", false));
            return;
        }

        AddEvolutionStages(evolution.Chain, null);
        if (EvolutionStages.Count == 0) EvolutionStages.Add(new EvolutionStage("No evolution data", "—", false));
    }

    private void AddEvolutionStages(EvolutionNode node, EvolutionNode? previous)
    {
        var name = FormatName(node.Species?.Name, "—");
        var requirements = node.EvolutionDetails?.Select(FormatEvolutionRequirement).Where(r => r != "—").ToList() ?? new List<string>();
        EvolutionStages.Add(new EvolutionStage(name, requirements.Count > 0 ? string.Join(" / ", requirements) : "—", string.Equals(node.Species?.Name, PokemonName, StringComparison.OrdinalIgnoreCase)));
        foreach (var child in node.EvolvesTo ?? new List<EvolutionNode>()) AddEvolutionStages(child, node);
    }

    private static string FormatEvolutionRequirement(EvolutionDetail detail)
    {
        if (detail.MinLevel is int level) return $"Lv. {level}";
        if (!string.IsNullOrWhiteSpace(detail.Item?.Name)) return FormatName(detail.Item.Name, "—");
        if (detail.MinHappiness is not null) return "Friendship";
        if (!string.IsNullOrWhiteSpace(detail.TimeOfDay)) return FormatName(detail.TimeOfDay, "—");
        if (!string.IsNullOrWhiteSpace(detail.KnownMove?.Name)) return $"Move: {FormatName(detail.KnownMove.Name, "—")}";
        if (!string.IsNullOrWhiteSpace(detail.HeldItem?.Name)) return $"Held: {FormatName(detail.HeldItem.Name, "—")}";
        return detail.Trigger?.Name is { Length: > 0 } trigger ? FormatName(trigger, "—") : "—";
    }

    private static string FormatName(string? value, string fallback)
        => string.IsNullOrWhiteSpace(value) ? fallback : string.Join(' ', value.Split('-').Select(part => part.Length == 0 ? part : char.ToUpperInvariant(part[0]) + part[1..]));

    private static string FormatGeneration(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "—";
        var roman = value.Split('-').LastOrDefault() switch { "i" => "I", "ii" => "II", "iii" => "III", "iv" => "IV", "v" => "V", "vi" => "VI", "vii" => "VII", "viii" => "VIII", "ix" => "IX", "x" => "X", _ => null };
        return roman is null ? FormatName(value, "—") : $"Generation {roman}";
    }

    private static string GetStatLabel(string? name) => name switch { "hp" => "HP", "attack" => "ATK", "defense" => "DEF", "special-attack" => "SP.ATK", "special-defense" => "SP.DEF", "speed" => "SPEED", _ => FormatName(name, "—") };
    private static string GetStatColor(int value) => value < 60 ? "#FF8585" : value < 100 ? "#FFB547" : "#71E7E0";

    [RelayCommand]
    private async Task Save()
    {
        if (PokemonId == 0) return;
        await _db.SaveNoteAsync(new LoreNote
        {
            PokemonId = PokemonId,
            PokemonName = PokemonName,
            OfficialEntry = OfficialEntry,
            MyNotes = MyNotes,
            SpriteUrl = LoreNote.DefaultSpriteUrl(PokemonId),
            LastEdited = DateTime.Now
        });
        MyNotes = "";
        await LoadNotes();
    }

    [RelayCommand]
    private async Task DeleteNote(LoreNote note)
    {
        await _db.DeleteNoteAsync(note);
        Notes.Remove(note);
        OnPropertyChanged(nameof(HasNoNotes));
        RebuildPcBox();
    }
}

public sealed class PokemonSpriteOption(string label, string imageUrl)
{
    public string Label { get; } = label;
    public string ImageUrl { get; } = imageUrl;
}

public sealed class PokemonStatRow(string label, int value, double barWidth, string color)
{
    public string Label { get; } = label;
    public int Value { get; } = value;
    public double BarWidth { get; } = barWidth;
    public Microsoft.Maui.Graphics.Color Color { get; } = Microsoft.Maui.Graphics.Color.FromArgb(color);
}

public sealed class EvolutionStage(string name, string requirementText, bool isCurrent)
{
    public string Name { get; } = name;
    public string RequirementText { get; } = requirementText;
    public bool IsCurrent { get; } = isCurrent;
    public Microsoft.Maui.Graphics.Color BackgroundColor { get; } = isCurrent
        ? Microsoft.Maui.Graphics.Color.FromArgb("#F8D030")
        : Microsoft.Maui.Graphics.Color.FromArgb("#D0E8F8");
    public Microsoft.Maui.Graphics.Color TextColor { get; } = Microsoft.Maui.Graphics.Color.FromArgb("#383848");
}

public sealed class PokemonTypeBadge
{
    private static readonly IReadOnlyDictionary<string, string> TypeColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["normal"] = "#8A8A72", ["fire"] = "#D9573B", ["water"] = "#477DD1",
        ["electric"] = "#D6A900", ["grass"] = "#58A64C", ["ice"] = "#55BFC8",
        ["fighting"] = "#B9473B", ["poison"] = "#9451A2", ["ground"] = "#B48C3D",
        ["flying"] = "#7B70C8", ["psychic"] = "#D94E79", ["bug"] = "#849B2D",
        ["rock"] = "#9B8145", ["ghost"] = "#65568E", ["dragon"] = "#6650C7",
        ["dark"] = "#554B45", ["steel"] = "#718A98", ["fairy"] = "#C76FA1"
    };

    public PokemonTypeBadge(string name)
    {
        Name = name;
        BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb(
            TypeColors.TryGetValue(name, out var color) ? color : "#64748B");
    }

    public string Name { get; }
    public string DisplayName => Name.ToUpperInvariant();
    public Microsoft.Maui.Graphics.Color BackgroundColor { get; }
    public Microsoft.Maui.Graphics.Color BorderColor => Microsoft.Maui.Graphics.Color.FromArgb("#F4F7FA");
}