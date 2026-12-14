using System.Diagnostics;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeNotebook.Models;
using PokeNotebook.Services;
namespace PokeNotebook.ViewModels;

public partial class EggPlannerViewModel : ObservableObject
{
    private readonly PokeApiService _api;
    private readonly DatabaseService _db;
    private readonly BulbagardenService _bulbagarden;
    private bool _legacyImageBackfillAttempted;
    public EggPlannerViewModel(PokeApiService api, DatabaseService db, BulbagardenService bulbagarden) { _api = api; _db = db; _bulbagarden = bulbagarden; }

    public ObservableCollection<EggEntry> Eggs { get; } = new();
    public ObservableCollection<PokemonIndexEntry> Suggestions { get; } = new();
    public bool HasSuggestions => Suggestions.Count > 0;
    public bool HasNoEggs => Eggs.Count == 0;
    public event EventHandler<EggEntry>? EggTappedRequested;
    [ObservableProperty] private string searchName = string.Empty;
    [ObservableProperty] private string status = string.Empty;
    [ObservableProperty] private EggEntry? selectedEgg;
    private bool _suppressSuggestions;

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
        await AddEgg();
    }

    partial void OnSelectedEggChanged(EggEntry? oldValue, EggEntry? newValue)
    {
        if (oldValue is not null) oldValue.IsSelected = false;
        if (newValue is not null) newValue.IsSelected = true;
    }

    [RelayCommand]
    private void SelectEgg(EggEntry? egg)
    {
        if (egg is not null) SelectedEgg = egg;
    }

    [RelayCommand]
    private async Task LoadEggs()
    {
        Eggs.Clear();
        var eggs = await _db.GetEggsAsync();
        if (!_legacyImageBackfillAttempted)
        {
            _legacyImageBackfillAttempted = true;
            var changed = false;
            foreach (var egg in eggs.Where(e => string.IsNullOrWhiteSpace(e.EggImageFile)))
            {
                try
                {
                    var baseSpecies = await _api.GetSpeciesAsync(egg.EggSpeciesName ?? egg.PokemonName);
                    var image = await _bulbagarden.GetEggImageAsync(baseSpecies.Id, baseSpecies.Name);
                    if (image is not null)
                    {
                        egg.EggSpeciesName = baseSpecies.Name;
                        egg.EggImageFile = image.Value.FileName;
                        egg.EggImageMode = image.Value.Mode;
                        await _db.SaveEggAsync(egg);
                        Debug.WriteLine($"Egg image backfill: {egg.PokemonName}; path='{egg.EggImagePath}'; exists={egg.HasEggImage}");
                        changed = true;
                    }
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException)
                {
                    Debug.WriteLine($"Egg image backfill exception for {egg.PokemonName}: {ex}");
                }
            }
            if (changed) eggs = await _db.GetEggsAsync();
        }
        foreach (var egg in eggs)
        {
            Debug.WriteLine($"Egg image state: {egg.PokemonName}; path='{egg.EggImagePath}'; exists={egg.HasEggImage}");
            Eggs.Add(egg);
        }
        SelectedEgg = Eggs.FirstOrDefault();
        OnPropertyChanged(nameof(HasNoEggs));
    }

    [RelayCommand]
    private async Task AddEgg()
    {
        if (string.IsNullOrWhiteSpace(SearchName)) return;
        Suggestions.Clear();
        OnPropertyChanged(nameof(HasSuggestions));
        try
        {
            var s = await _api.GetSpeciesAsync(SearchName);
            var baseSpecies = s;
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (baseSpecies.EvolvesFromSpecies?.Name is { Length: > 0 } previousName && visited.Add(previousName))
                baseSpecies = await _api.GetSpeciesAsync(previousName);
            var image = await _bulbagarden.GetEggImageAsync(baseSpecies.Id, baseSpecies.Name);
            await _db.SaveEggAsync(new EggEntry
            {
                PokemonId = s.Id,
                PokemonName = s.Name,
                StepsRequired = ((s.HatchCounter ?? 0) + 1) * 255,
                EggSpeciesName = baseSpecies.Name,
                EggColorName = s.Color?.Name ?? "white",
                EggImageFile = image?.FileName,
                EggImageMode = image?.Mode ?? EggImageMode.Specific,
                DateObtained = DateTime.Now
            });
            SearchName = "";
            Status = "";
            await LoadEggs();
        }
        catch (HttpRequestException) { Status = "Pokémon not found, or you're offline."; }
    }

    [RelayCommand]
    private async Task Walk(EggEntry egg)   // +500 steps per tap
    {
        if (egg.IsComplete) return;
        egg.StepsWalked = Math.Min(egg.StepsWalked + 500, egg.StepsRequired);
        egg.IsHatched = egg.IsComplete;
        await _db.SaveEggAsync(egg);
    }

    [RelayCommand]
    private async Task OpenPokemon(EggEntry egg)
    {
        if (!egg.IsRevealed) return;
        await Shell.Current.GoToAsync($"//LoreNotebook?pokemonId={egg.PokemonId}");
    }

    [RelayCommand]
    private async Task RevealEgg(EggEntry egg)
    {
        if (!egg.IsComplete || egg.IsRevealed) return;
        egg.IsRevealed = true;
        await _db.SaveEggAsync(egg);
    }

    [RelayCommand]
    private async Task Remove(EggEntry egg)
    {
        await _db.DeleteEggAsync(egg);
        Eggs.Remove(egg);
        if (ReferenceEquals(SelectedEgg, egg)) SelectedEgg = Eggs.FirstOrDefault();
        OnPropertyChanged(nameof(HasNoEggs));
    }

    [RelayCommand]
    private Task EggTapped(EggEntry egg)
    {
        if (!egg.IsRevealed) return Task.CompletedTask;
        EggTappedRequested?.Invoke(this, egg);
        return Task.CompletedTask;
    }
}