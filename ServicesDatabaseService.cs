using SQLite;
using PokeNotebook.Models;
namespace PokeNotebook.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    private async Task Init()
    {
        if (_db != null) return;
        var path = Path.Combine(FileSystem.AppDataDirectory, "pokenotebook.db3");
        _db = new SQLiteAsyncConnection(path);
        var db = _db;
        await db.CreateTableAsync<EggEntry>();   // creates the table if missing
        await AddMissingEggColumnsAsync();
        await db.CreateTableAsync<LoreNote>();
    }

    private async Task AddMissingEggColumnsAsync()
    {
        var db = _db ?? throw new InvalidOperationException("Database is not initialized.");
        var columns = (await db.QueryAsync<SqliteColumn>("PRAGMA table_info(EggEntry)")).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (!columns.Contains("EggSpeciesName")) await db.ExecuteAsync("ALTER TABLE EggEntry ADD COLUMN EggSpeciesName TEXT NULL");
        if (!columns.Contains("EggImageFile")) await db.ExecuteAsync("ALTER TABLE EggEntry ADD COLUMN EggImageFile TEXT NULL");
        if (!columns.Contains("EggImageMode")) await db.ExecuteAsync("ALTER TABLE EggEntry ADD COLUMN EggImageMode INTEGER NOT NULL DEFAULT 0");
        if (!columns.Contains("IsRevealed")) await db.ExecuteAsync("ALTER TABLE EggEntry ADD COLUMN IsRevealed INTEGER NOT NULL DEFAULT 0");
    }

    private sealed class SqliteColumn { public string Name { get; set; } = ""; }

    private SQLiteAsyncConnection GetDb()
        => _db ?? throw new InvalidOperationException("Database is not initialized.");

    // Eggs
    public async Task<List<EggEntry>> GetEggsAsync() { await Init(); return await GetDb().Table<EggEntry>().ToListAsync(); }
    public async Task SaveEggAsync(EggEntry e) { await Init(); var db = GetDb(); await (e.Id == 0 ? db.InsertAsync(e) : db.UpdateAsync(e)); }
    public async Task DeleteEggAsync(EggEntry e) { await Init(); await GetDb().DeleteAsync(e); }

    // Lore
    public async Task<List<LoreNote>> GetNotesAsync() { await Init(); return await GetDb().Table<LoreNote>().ToListAsync(); }
    public async Task SaveNoteAsync(LoreNote n) { await Init(); var db = GetDb(); await (n.Id == 0 ? db.InsertAsync(n) : db.UpdateAsync(n)); }
    public async Task DeleteNoteAsync(LoreNote n) { await Init(); await GetDb().DeleteAsync(n); }
}