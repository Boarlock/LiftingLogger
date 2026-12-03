using Lifting.Core;
using SQLite;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Core")]

namespace Lifting.Data;

public sealed class Database(string path) {

    private readonly SQLiteAsyncConnection _db = new(path);

    public async Task InitializeAsync() {

        await _db.CreateTableAsync<SettingsRow>();
        await _db.CreateTableAsync<WorkoutRow>();
        await _db.CreateTableAsync<BlockRow>();
        await _db.CreateTableAsync<SetRow>();
    }

    public Task SaveWorkoutAsync(Workout workout)
        => _db.RunInTransactionAsync(db => {

            // Clear old children so removed blocks and sets don't linger
            db.Execute("DELETE FROM SetRow WHERE BlockId IN " +
                "(SELECT Id FROM BlockRow WHERE WorkoutId = ?)", workout.Id);
            db.Execute("DELETE FROM BlockRow WHERE WorkoutId = ?", workout.Id);

            db.InsertOrReplace(WorkoutRow.From(workout));

            foreach (var (block, i) in workout.Blocks.Select((b, i) => (b, i))) {

                db.Insert(BlockRow.From(block, i));

                foreach (var (set, j) in block.Sets.Select((s, j) => (s, j)))
                    db.Insert(SetRow.From(set, j));
            }
        });

    public async Task<Workout?> LoadWorkoutAsync(Guid id) {

        var row = await _db.FindAsync<WorkoutRow>(id);

        if (row is null)
            return null;

        Workout workout = row.ToWorkout();

        var blocks = await _db.Table<BlockRow>()
            .Where(b => b.WorkoutId == id)
            .OrderBy(b => b.Position)
            .ToListAsync();

        foreach (var blockRow in blocks) {

            Block block = blockRow.ToBlock(workout);
            workout.Attach(block);

            Guid blockId = blockRow.Id;
            var sets = await _db.Table<SetRow>()
                .Where(s => s.BlockId == blockId)
                .OrderBy(s => s.Position)
                .ToListAsync();

            foreach (var setRow in sets)
                block.Attach(setRow.ToSet(block));
        }

        return workout;
    }

    public async Task<WorkoutSummary?> GetHistoryAsync(Guid id) {

        var row = await _db.FindAsync<WorkoutRow>(id);

        if (row is null)
            return null;

        return row.ToWorkoutSummary();
    }

    public Task SaveSettingsAsync(Settings s)
        => _db.InsertOrReplaceAsync(SettingsRow.From(s));

    public async Task<Settings> LoadSettingsAsync()
        => (await _db.FindAsync<SettingsRow>(1))?.ToSettings() ?? new Settings();
}
