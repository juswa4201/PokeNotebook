using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeNotebook.Models;

namespace PokeNotebook.ViewModels;

/// <summary>Pixel-UI extensions: moves panel, stat hexagon, Gen 3 lore view and the PC box.</summary>
public partial class LoreNotebookViewModel
{
    public const int PcBoxSize = 30;
    public const int PcColumns = 6;
    public const double PcCellSize = 55;
    public const double PcBubbleWidth = 270;
    public const double PcBubbleHeight = 64;
    public static double PcBoxWidth => PcColumns * PcCellSize;
    public static double PcBoxHeight => PcBoxSize / PcColumns * PcCellSize;

    // ===== Showcase header =====
    public string DexNumberText => PokemonId > 0 ? $"No. {PokemonId:0000}" : "No. ----";
    public string GbaDexNumberText => PokemonId > 0 ? $"No.{PokemonId:000}" : "No.---";
    public string PokemonNameUpper => string.IsNullOrWhiteSpace(PokemonName) ? "-----" : PokemonName.ToUpperInvariant();
    public string GenusUpper => string.IsNullOrWhiteSpace(Genus) || Genus == "—" ? "UNKNOWN POKÉMON" : Genus.ToUpperInvariant();
    public string GenerationBadge => GenerationText.StartsWith("Generation ", StringComparison.Ordinal)
        ? "GEN " + GenerationText["Generation ".Length..]
        : "GEN ?";
    public bool HasPokemon => PokemonId > 0;

    partial void OnPokemonIdChanged(int value) => NotifyHeader();
    partial void OnPokemonNameChanged(string value) => NotifyHeader();
    partial void OnGenusChanged(string value) => NotifyHeader();
    partial void OnGenerationTextChanged(string value) => NotifyHeader();

    private void NotifyHeader()
    {
        OnPropertyChanged(nameof(DexNumberText));
        OnPropertyChanged(nameof(GbaDexNumberText));
        OnPropertyChanged(nameof(PokemonNameUpper));
        OnPropertyChanged(nameof(GenusUpper));
        OnPropertyChanged(nameof(GenerationBadge));
        OnPropertyChanged(nameof(HasPokemon));
    }

    // ===== Stat hexagon: HP, ATK, DEF, SPE, SP.DEF, SP.ATK =====
    [ObservableProperty] private IReadOnlyList<int> hexStatValues = new[] { 0, 0, 0, 0, 0, 0 };

    private void UpdateHexStats()
    {
        int Get(string label) => Stats.FirstOrDefault(s => s.Label == label)?.Value ?? 0;
        HexStatValues = new[] { Get("HP"), Get("ATK"), Get("DEF"), Get("SPEED"), Get("SP.DEF"), Get("SP.ATK") };
    }

    // ===== Gen 4 DS moves panel =====
    public ObservableCollection<MoveRow> Moves { get; } = new();

    private async Task PopulateMovesAsync(PokemonDto pokemon)
    {
        Moves.Clear();
        var slots = pokemon.Moves?.Where(m => m.Move is not null).Take(4).ToList() ?? new();
        foreach (var slot in slots)
        {
            try
            {
                var move = await _api.GetMoveAsync(string.IsNullOrWhiteSpace(slot.Move!.Url) ? slot.Move.Name : slot.Move.Url);
                Moves.Add(new MoveRow(FormatName(move.Name, "—"), move.Type?.Name ?? "normal", move.Pp ?? 0));
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
            {
                Moves.Add(new MoveRow(FormatName(slot.Move!.Name, "—"), "normal", 0));
            }
        }

        // Clean fallback moves when unavailable/offline.
        var fallback = new[] { new MoveRow("Tackle", "normal", 35), new MoveRow("Growl", "normal", 40), new MoveRow("Protect", "normal", 10), new MoveRow("Rest", "psychic", 5) };
        for (var i = Moves.Count; i < 4; i++) Moves.Add(fallback[i]);
    }

    // ===== Top folder tabs (PROFILE / FUN FACT / BACKGROUND) =====
    private static readonly string[] Gen3Versions = { "ruby", "sapphire", "emerald" };
    private static readonly string[] LaterVersions = { "diamond", "pearl", "platinum", "black", "white", "x", "y", "sun", "moon", "sword", "shield", "scarlet", "violet" };

    [ObservableProperty] private string activeTab = LoreTabs.Profile;
    [ObservableProperty] private string animeLore = string.Empty;
    [ObservableProperty] private string funFactLore = string.Empty;
    [ObservableProperty] private string backgroundLore = string.Empty;
    public LoreEntry Lore { get; private set; } = LoreEntry.Empty;
    public bool IsProfileTab => ActiveTab == LoreTabs.Profile;
    public bool IsFunFactTab => ActiveTab == LoreTabs.FunFact;
    public bool IsBackgroundTab => ActiveTab == LoreTabs.Background;
    public bool IsLoreTab => ActiveTab != LoreTabs.Profile;
    public string LoreTabTitle => ActiveTab == LoreTabs.FunFact ? "FUN FACT" : "BACKGROUND";
    public string LoreText => ActiveTab == LoreTabs.FunFact ? FunFactLore : BackgroundLore;
    public Color ProfileTabColor => Color.FromArgb(ActiveTab == LoreTabs.Profile ? "#F8E8B0" : "#B8C8A0");
    public Color FunFactTabColor => Color.FromArgb(ActiveTab == LoreTabs.FunFact ? "#F8E8B0" : "#B8C8A0");
    public Color BackgroundTabColor => Color.FromArgb(ActiveTab == LoreTabs.Background ? "#F8E8B0" : "#B8C8A0");

    partial void OnActiveTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsProfileTab));
        OnPropertyChanged(nameof(IsFunFactTab));
        OnPropertyChanged(nameof(IsBackgroundTab));
        OnPropertyChanged(nameof(IsLoreTab));
        OnPropertyChanged(nameof(LoreTabTitle));
        OnPropertyChanged(nameof(LoreText));
        OnPropertyChanged(nameof(ProfileTabColor));
        OnPropertyChanged(nameof(FunFactTabColor));
        OnPropertyChanged(nameof(BackgroundTabColor));
    }

    [RelayCommand] private void SelectTab(string tab) => ActiveTab = tab;

    private async Task PopulateLoreAsync(PokemonSpeciesDto species)
    {
        var english = species.FlavorTexts
            .Where(f => f.Language.Name == "en")
            .Select(f => (Version: f.Version?.Name ?? string.Empty, Text: Services.PokeApiService.SanitizePixelText(f.Text)))
            .Where(x => !string.IsNullOrWhiteSpace(x.Text))
            .ToList();

        var bg = english.FirstOrDefault(x => Gen3Versions.Contains(x.Version, StringComparer.OrdinalIgnoreCase)).Text
                 ?? english.FirstOrDefault().Text
                 ?? $"Little is known about the origins of {Services.PokeApiService.SanitizePixelText(species.Name)}.";

        var ff = english.FirstOrDefault(x => LaterVersions.Contains(x.Version, StringComparer.OrdinalIgnoreCase) && !string.Equals(x.Text, bg, StringComparison.OrdinalIgnoreCase)).Text
                 ?? english.LastOrDefault(x => !string.Equals(x.Text, bg, StringComparison.OrdinalIgnoreCase)).Text
                 ?? $"{Services.PokeApiService.SanitizePixelText(species.Name)} continues to fascinate Pokemon researchers.";

        BackgroundLore = bg;
        FunFactLore = ff;
        AnimeLore = await _api.GetAnimeLoreAsync(species.Id);
        SetLore(new LoreEntry(ff, bg));
    }

    private void SetLore(LoreEntry lore)
    {
        Lore = lore;
        OnPropertyChanged(nameof(Lore));
        OnPropertyChanged(nameof(LoreText));
    }

    private void ResetProfileExtras()
    {
        Moves.Clear();
        HexStatValues = new[] { 0, 0, 0, 0, 0, 0 };
        SetLore(LoreEntry.Empty);
        AnimeLore = string.Empty;
        FunFactLore = string.Empty;
        BackgroundLore = string.Empty;
    }

    // ===== Gen 3 PC Box =====
    private static readonly Color[] BoxHeaderColors =
    {
        Color.FromArgb("#A8D888"), // Forest
        Color.FromArgb("#90D0F0"), // Beach
        Color.FromArgb("#C8A890"), // Cave
        Color.FromArgb("#D8F0FF"), // Snow
        Color.FromArgb("#F0D890"), // Desert
        Color.FromArgb("#98A8E0")  // Sky
    };

    public ObservableCollection<PcBoxSlot> PcSlots { get; } = new();
    [ObservableProperty] private int boxIndex;
    [ObservableProperty] private int wallpaperIndex;
    [ObservableProperty] private PcBoxSlot? activeSlot;
    [ObservableProperty] private bool isActiveSlotPinned;
    public int BoxCount => Math.Max(1, (Notes.Count + PcBoxSize - 1) / PcBoxSize);
    public string BoxTitle => $"BOX {BoxIndex + 1:00} ({BoxIndex * PcBoxSize + 1:000}-{(BoxIndex + 1) * PcBoxSize:000})";
    public Color BoxHeaderColor => BoxHeaderColors[((WallpaperIndex % 6) + 6) % 6];
    public bool IsBubbleVisible => ActiveSlot?.Note is not null;
    public Rect BubbleBounds
    {
        get
        {
            if (ActiveSlot is null) return new Rect(0, 0, PcBubbleWidth, PcBubbleHeight);
            var col = ActiveSlot.Index % PcColumns;
            var row = ActiveSlot.Index / PcColumns;
            var x = Math.Clamp(col * PcCellSize + PcCellSize / 2 - PcBubbleWidth / 2, 0, PcBoxWidth - PcBubbleWidth);
            // Pop above the sprite; for the top rows pop below so it stays inside the box.
            var y = row >= 2 ? row * PcCellSize - PcBubbleHeight + 4 : (row + 1) * PcCellSize - 4;
            return new Rect(x, y, PcBubbleWidth, PcBubbleHeight);
        }
    }

    partial void OnBoxIndexChanged(int value)
    {
        WallpaperIndex = value % 6;
        OnPropertyChanged(nameof(BoxTitle));
        RebuildPcBox();
    }

    partial void OnWallpaperIndexChanged(int value) => OnPropertyChanged(nameof(BoxHeaderColor));

    [RelayCommand] private void CycleWallpaper() => WallpaperIndex = (WallpaperIndex + 1) % 6;

    partial void OnActiveSlotChanged(PcBoxSlot? oldValue, PcBoxSlot? newValue)
    {
        if (oldValue is not null) oldValue.IsHighlighted = false;
        if (newValue is not null) newValue.IsHighlighted = true;
        OnPropertyChanged(nameof(IsBubbleVisible));
        OnPropertyChanged(nameof(BubbleBounds));
    }

    private void RebuildPcBox()
    {
        if (BoxIndex >= BoxCount) { BoxIndex = BoxCount - 1; return; }
        ActiveSlot = null;
        IsActiveSlotPinned = false;
        PcSlots.Clear();
        var ordered = Notes.OrderBy(n => n.Id).ToList();
        for (var i = 0; i < PcBoxSize; i++)
        {
            var noteIndex = BoxIndex * PcBoxSize + i;
            var note = noteIndex < ordered.Count ? ordered[noteIndex] : null;
            PcSlots.Add(new PcBoxSlot(i, note));
        }
        OnPropertyChanged(nameof(BoxCount));
        OnPropertyChanged(nameof(BoxTitle));
    }

    [RelayCommand] private void PreviousBox() => BoxIndex = (BoxIndex - 1 + BoxCount) % BoxCount;
    [RelayCommand] private void NextBox() => BoxIndex = (BoxIndex + 1) % BoxCount;

    [RelayCommand]
    private void HoverSlot(PcBoxSlot? slot)
    {
        if (slot?.Note is null || IsActiveSlotPinned) return;
        ActiveSlot = slot;
    }

    [RelayCommand]
    private void UnhoverSlot(PcBoxSlot? slot)
    {
        if (IsActiveSlotPinned || !ReferenceEquals(ActiveSlot, slot)) return;
        ActiveSlot = null;
    }

    [RelayCommand]
    private void TapSlot(PcBoxSlot? slot)
    {
        if (slot?.Note is null) { ActiveSlot = null; IsActiveSlotPinned = false; return; }
        if (ReferenceEquals(ActiveSlot, slot) && IsActiveSlotPinned)
        {
            ActiveSlot = null;
            IsActiveSlotPinned = false;
            return;
        }
        ActiveSlot = slot;
        IsActiveSlotPinned = true;
    }

    [RelayCommand]
    private async Task ViewActiveSlot()
    {
        if (ActiveSlot?.Note is not { } note || note.PokemonId <= 0) return;
        ActiveSlot = null;
        IsActiveSlotPinned = false;
        _suppressSuggestions = true;
        SearchName = note.PokemonId.ToString();
        _suppressSuggestions = false;
        await Search();
    }

    [RelayCommand]
    private void CloseBubble()
    {
        ActiveSlot = null;
        IsActiveSlotPinned = false;
    }

    [RelayCommand]
    private async Task DeleteActiveSlot()
    {
        if (ActiveSlot?.Note is not { } note) return;
        await DeleteNote(note);
    }
}

public static class LoreTabs
{
    public const string Profile = "PROFILE";
    public const string FunFact = "FUN FACT";
    public const string Background = "BACKGROUND";
}

/// <summary>Lore payload shown in the Gen 3 Pokédex view. Replace the source with real lore data later.</summary>
public sealed record LoreEntry(string FunFact, string Background)
{
    public static LoreEntry Empty { get; } = new("Search for a Pokémon to read its fun fact.", "Search for a Pokémon to read its background.");
}

public sealed class MoveRow
{
    public MoveRow(string name, string type, int pp)
    {
        Name = name.ToUpperInvariant();
        Type = new PokemonTypeBadge(type);
        PpText = pp > 0 ? $"PP {pp}/{pp}" : "PP --/--";
    }

    public string Name { get; }
    public PokemonTypeBadge Type { get; }
    public string PpText { get; }
}

public partial class PcBoxSlot : ObservableObject
{
    public PcBoxSlot(int index, LoreNote? note)
    {
        Index = index;
        Note = note;
        var col = index % LoreNotebookViewModel.PcColumns;
        var row = index / LoreNotebookViewModel.PcColumns;
        Bounds = new Rect(col * LoreNotebookViewModel.PcCellSize, row * LoreNotebookViewModel.PcCellSize,
            LoreNotebookViewModel.PcCellSize, LoreNotebookViewModel.PcCellSize);
    }

    public int Index { get; }
    public LoreNote? Note { get; }
    public Rect Bounds { get; }
    public bool IsOccupied => Note is not null;
    public string SpriteUrl => Note?.ResolvedSpriteUrl ?? string.Empty;
    [ObservableProperty] private bool isHighlighted;
}
