using SQLite;
using CommunityToolkit.Mvvm.ComponentModel;
using PokeNotebook.Services;
namespace PokeNotebook.Models;

public class EggEntry : ObservableObject
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int PokemonId { get; set; }
    public string PokemonName { get; set; } = string.Empty;
    private int _stepsRequired;
    public int StepsRequired
    {
        get => _stepsRequired;
        set
        {
            if (SetProperty(ref _stepsRequired, value))
            {
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(IsComplete));
                OnPropertyChanged(nameof(StepsRemaining));
                OnPropertyChanged(nameof(StepsLabel));
                OnPropertyChanged(nameof(StageText));
                OnPropertyChanged(nameof(WalkButtonText));
                OnPropertyChanged(nameof(CanWalk));
                OnPropertyChanged(nameof(CanReveal));
                NotifyCrackState();
            }
        }
    }
    private int _stepsWalked;
    public int StepsWalked
    {
        get => _stepsWalked;
        set
        {
            if (SetProperty(ref _stepsWalked, value))
            {
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(IsComplete));
                OnPropertyChanged(nameof(StepsRemaining));
                OnPropertyChanged(nameof(StepsLabel));
                OnPropertyChanged(nameof(StageText));
                OnPropertyChanged(nameof(WalkButtonText));
                OnPropertyChanged(nameof(CanWalk));
                OnPropertyChanged(nameof(CanReveal));
                NotifyCrackState();
            }
        }
    }
    public DateTime DateObtained { get; set; }
    private bool _isHatched;
    public bool IsHatched
    {
        get => _isHatched;
        set
        {
            if (SetProperty(ref _isHatched, value))
            {
                OnPropertyChanged(nameof(IsComplete));
                OnPropertyChanged(nameof(IsNotRevealed));
                OnPropertyChanged(nameof(EggImageVisible));
                OnPropertyChanged(nameof(FallbackEggVisible));
                OnPropertyChanged(nameof(DisplayName));
                OnPropertyChanged(nameof(StepsLabel));
                OnPropertyChanged(nameof(StageText));
                OnPropertyChanged(nameof(WalkButtonText));
                OnPropertyChanged(nameof(CanWalk));
                OnPropertyChanged(nameof(CanReveal));
                NotifyCrackState();
            }
        }
    }
    private bool _isRevealed;
    public bool IsRevealed
    {
        get => _isRevealed;
        set
        {
            if (SetProperty(ref _isRevealed, value))
            {
                OnPropertyChanged(nameof(IsNotRevealed));
                OnPropertyChanged(nameof(EggImageVisible));
                OnPropertyChanged(nameof(FallbackEggVisible));
                OnPropertyChanged(nameof(DisplayName));
                OnPropertyChanged(nameof(StepsLabel));
                OnPropertyChanged(nameof(StageText));
                OnPropertyChanged(nameof(WalkButtonText));
                OnPropertyChanged(nameof(CanWalk));
                OnPropertyChanged(nameof(CanReveal));
                NotifyCrackState();
            }
        }
    }
    public string EggColorName { get; set; } = "white";
    public string? EggSpeciesName { get; set; }
    public string? EggImageFile { get; set; }
    public EggImageMode EggImageMode { get; set; }

    [Ignore] public double Progress => StepsRequired == 0 ? 1 : Math.Clamp((double)StepsWalked / StepsRequired, 0, 1);
    [Ignore] public bool IsComplete => StepsWalked >= StepsRequired;
    [Ignore] public int StepsRemaining => Math.Max(StepsRequired - StepsWalked, 0);
    [Ignore] public string StepsLabel => StepsWalked < StepsRequired
        ? $"{StepsRemaining:N0} steps to hatch"
        : IsRevealed ? "Hatched!" : "Ready to hatch!";
    [Ignore] public bool IsNotRevealed => !IsRevealed;
    [Ignore] public string StageText => IsRevealed ? string.Empty : IsComplete ? "READY TO HATCH" : Progress >= 0.75 ? "The egg is cracking!" : Progress >= 0.5 ? "Something is moving inside!" : Progress >= 0.25 ? "The egg feels warm." : "The egg is quiet...";
    [Ignore] public string DisplayName => IsRevealed ? PokemonName : "???";
    [Ignore] public string EggDisplayName => DisplayName;
    [Ignore] public string WalkButtonText => !IsComplete ? "+500 STEPS" : IsRevealed ? "DONE" : "HATCH";
    [Ignore] public bool CanWalk => !IsComplete;
    [Ignore] public bool CanReveal => IsComplete && IsNotRevealed;
    [Ignore] public string EggColorDisplayName => (string.IsNullOrWhiteSpace(EggColorName) ? "white" : EggColorName).ToUpperInvariant();
    [Ignore] public Microsoft.Maui.Graphics.Color EggAccentColor => EggColors.GetFor(EggColorName);
    [Ignore] public string EggImagePath => string.IsNullOrWhiteSpace(EggImageFile)
        ? string.Empty
        : Path.Combine(BulbagardenService.EggImageDirectory, EggImageFile);
    [Ignore] public string HatchedSpriteUrl => PokemonId <= 493
        ? $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/versions/generation-iv/diamond-pearl/{PokemonId}.png"
        : $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{PokemonId}.png";
    [Ignore] public string HatchedFallbackSpriteUrl => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{PokemonId}.png";
    [Ignore] public bool HasEggImage => !string.IsNullOrWhiteSpace(EggImageFile) && File.Exists(EggImagePath);
    [Ignore] public bool HasNoEggImage => !HasEggImage;
    [Ignore] public bool EggImageVisible => IsNotRevealed && HasEggImage;
    [Ignore] public bool FallbackEggVisible => IsNotRevealed && HasNoEggImage;
    [Ignore] public Microsoft.Maui.Graphics.Color? EggTintColor => EggImageMode == EggImageMode.Generic ? EggAccentColor : null;

    // ===== Progressive pixel cracks =====
    /// <summary>0 = intact, 1 = hairline, 2 = jagged, 3 = heavy branching, 4 = split/hatched.</summary>
    [Ignore] public int CrackStage => IsComplete ? 4 : Progress >= 0.75 ? 3 : Progress >= 0.5 ? 2 : Progress >= 0.25 ? 1 : 0;
    [Ignore] public int PercentComplete => (int)Math.Floor(Progress * 100);
    [Ignore] public bool ShowCrack1 => IsNotRevealed && CrackStage >= 1 && CrackStage < 4;
    [Ignore] public bool ShowCrack2 => IsNotRevealed && CrackStage >= 2 && CrackStage < 4;
    [Ignore] public bool ShowCrack3 => IsNotRevealed && CrackStage == 3;
    [Ignore] public bool ShowSplitShell => IsNotRevealed && CrackStage == 4;
    [Ignore] public bool ShowIntactEgg => !IsComplete;
    [Ignore] public string EggStageImage => CrackStage switch
    {
        1 => "egg_stage_1.png",
        2 => "egg_stage_2.png",
        3 => "egg_stage_3.png",
        _ => "egg_stage_0.png"
    };

    // ===== Thumbnail carousel indicator =====
    private bool _isSelected;
    [Ignore] public bool IsSelected
    {
        get => _isSelected;
        set { if (SetProperty(ref _isSelected, value)) OnPropertyChanged(nameof(ThumbnailBorderColor)); }
    }
    [Ignore] public Microsoft.Maui.Graphics.Color ThumbnailBorderColor => IsSelected
        ? Microsoft.Maui.Graphics.Color.FromArgb("#20C997")
        : Microsoft.Maui.Graphics.Color.FromArgb("#383848");
    [Ignore] public string ThumbnailSource => IsRevealed ? HatchedFallbackSpriteUrl : HasEggImage ? EggImagePath : "egg.jpg";

    private void NotifyCrackState()
    {
        OnPropertyChanged(nameof(CrackStage));
        OnPropertyChanged(nameof(PercentComplete));
        OnPropertyChanged(nameof(ShowCrack1));
        OnPropertyChanged(nameof(ShowCrack2));
        OnPropertyChanged(nameof(ShowCrack3));
        OnPropertyChanged(nameof(ShowSplitShell));
        OnPropertyChanged(nameof(ShowIntactEgg));
        OnPropertyChanged(nameof(EggStageImage));
        OnPropertyChanged(nameof(ThumbnailSource));
    }
}

public enum EggImageMode { Specific, Generic }
