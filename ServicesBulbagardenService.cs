using System.Net.Http;
using System.Text.Json;
using PokeNotebook.Models;

namespace PokeNotebook.Services;

public sealed partial class BulbagardenService
{
    private const string GenericEggFileName = "generic_egg.png";
    private const string GenericEggUrl = "https://archives.bulbagarden.net/media/upload/6/6f/Pok%C3%A9mon_Egg_HOME.png";
    private static readonly HttpClient HttpClient = new();

    public static string EggImageDirectory => Path.Combine(FileSystem.AppDataDirectory, "egg-images");

    public async Task<(string FileName, EggImageMode Mode)?> GetEggImageAsync(
        int speciesId,
        string speciesName,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(EggImageDirectory);

        var safeName = string.IsNullOrWhiteSpace(speciesName)
            ? speciesId.ToString()
            : speciesName.Trim().ToLowerInvariant();
        var speciesFileName = $"egg_{speciesId}_{safeName}.png";
        var speciesFilePath = Path.Combine(EggImageDirectory, speciesFileName);

        if (File.Exists(speciesFilePath))
            return (speciesFileName, EggImageMode.Specific);

        var genericFilePath = Path.Combine(EggImageDirectory, GenericEggFileName);
        if (File.Exists(genericFilePath))
            return (GenericEggFileName, EggImageMode.Generic);

        try
        {
            var bytes = await HttpClient.GetByteArrayAsync(GenericEggUrl, cancellationToken);
            if (bytes.Length > 0)
            {
                await File.WriteAllBytesAsync(genericFilePath, bytes, cancellationToken);
                return (GenericEggFileName, EggImageMode.Generic);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException)
        {
            // Fall through to null when offline or download fails.
        }

        return null;
    }
}
