using System.Text.Json.Serialization;
namespace PokeNotebook.Models;

public class PokemonSpeciesDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("hatch_counter")] public int? HatchCounter { get; set; }
    [JsonPropertyName("flavor_text_entries")] public List<FlavorText> FlavorTexts { get; set; } = new();
    public NamedResource? Color { get; set; }
    [JsonPropertyName("evolves_from_species")] public NamedResource? EvolvesFromSpecies { get; set; }
    public NamedResource? Habitat { get; set; }
    [JsonPropertyName("evolution_chain")] public NamedResourceUrl? EvolutionChain { get; set; }
    public List<GenusEntry>? Genera { get; set; }
    [JsonPropertyName("gender_rate")] public int? GenderRate { get; set; }
    [JsonPropertyName("capture_rate")] public int? CaptureRate { get; set; }
    [JsonPropertyName("base_happiness")] public int? BaseHappiness { get; set; }
    [JsonPropertyName("growth_rate")] public NamedResource? GrowthRate { get; set; }
    [JsonPropertyName("egg_groups")] public List<NamedResource>? EggGroups { get; set; }
    [JsonPropertyName("is_baby")] public bool? IsBaby { get; set; }
    [JsonPropertyName("is_legendary")] public bool? IsLegendary { get; set; }
    [JsonPropertyName("is_mythical")] public bool? IsMythical { get; set; }
    public NamedResource? Generation { get; set; }
    public NamedResource? Shape { get; set; }
}
public class PokemonDto
{
    public int? Height { get; set; }
    public int? Weight { get; set; }
    [JsonPropertyName("base_experience")] public int? BaseExperience { get; set; }
    public List<PokemonTypeSlot>? Types { get; set; }
    public List<PokemonAbilitySlot>? Abilities { get; set; }
    public List<PokemonStatSlot>? Stats { get; set; }
    public List<PokemonMoveSlot>? Moves { get; set; }
}
public class PokemonMoveSlot
{
    public NamedResourceUrl? Move { get; set; }
}
public class MoveDto
{
    public string Name { get; set; } = string.Empty;
    public int? Pp { get; set; }
    public NamedResource? Type { get; set; }
}
public class PokemonTypeSlot
{
    public NamedResource Type { get; set; } = new();
}
public class EvolutionChainDto
{
    public EvolutionNode? Chain { get; set; }
}
public class EvolutionNode
{
    public NamedResource? Species { get; set; }
    [JsonPropertyName("evolves_to")] public List<EvolutionNode>? EvolvesTo { get; set; }
    [JsonPropertyName("evolution_details")] public List<EvolutionDetail>? EvolutionDetails { get; set; }
}
public class PokemonEncounterDto
{
    public NamedResource LocationArea { get; set; } = new();
}
public class FlavorText
{
    [JsonPropertyName("flavor_text")] public string Text { get; set; } = string.Empty;
    public NamedResource Language { get; set; } = new();
    public NamedResource? Version { get; set; }
}
public class NamedResource { public string Name { get; set; } = string.Empty; }
public class NamedResourceUrl : NamedResource { public string Url { get; set; } = string.Empty; }
public class GenusEntry
{
    public string? Genus { get; set; }
    public NamedResource? Language { get; set; }
}
public class PokemonAbilitySlot
{
    public NamedResource? Ability { get; set; }
    [JsonPropertyName("is_hidden")] public bool? IsHidden { get; set; }
}
public class PokemonStatSlot
{
    [JsonPropertyName("base_stat")] public int? BaseStat { get; set; }
    public NamedResource? Stat { get; set; }
}
public class EvolutionDetail
{
    [JsonPropertyName("min_level")] public int? MinLevel { get; set; }
    public NamedResource? Trigger { get; set; }
    public NamedResource? Item { get; set; }
    [JsonPropertyName("min_happiness")] public int? MinHappiness { get; set; }
    [JsonPropertyName("time_of_day")] public string? TimeOfDay { get; set; }
    [JsonPropertyName("known_move")] public NamedResource? KnownMove { get; set; }
    [JsonPropertyName("held_item")] public NamedResource? HeldItem { get; set; }
}
