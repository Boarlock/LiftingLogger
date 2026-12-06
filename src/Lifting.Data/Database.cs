using Lifting.Core;
using SQLite;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Core")]

namespace Lifting.Data;

public static class Database {

    private static SQLiteAsyncConnection _db = null!;

    public static async Task InitializeAsync(string path) {

        _db = new SQLiteAsyncConnection(path);

        await _db.CreateTableAsync<SettingsRow>();
        await _db.CreateTableAsync<WorkoutRow>();
        await _db.CreateTableAsync<BlockRow>();
        await _db.CreateTableAsync<SetRow>();
    }

    public static async Task SaveWorkoutAsync(Workout workout) {

        var workoutRow = WorkoutRow.From(workout);
        var blockRows = workout.Blocks.Select((b, i) => BlockRow.From(b, i)).ToList();
        var setRows = workout.Blocks.SelectMany(b => b.Sets.Select((s, j) => SetRow.From(s, j))).ToList();

        await _db.RunInTransactionAsync(db => {

            db.Execute("DELETE FROM SetRow WHERE BlockId IN " +
                "(SELECT Id FROM BlockRow WHERE WorkoutId = ?)", workout.Id);
            db.Execute("DELETE FROM BlockRow WHERE WorkoutId = ?", workout.Id);

            db.InsertOrReplace(workoutRow);
            db.InsertAll(blockRows);
            db.InsertAll(setRows);
        });
    }

    public static async Task<Workout?> LoadWorkoutAsync(Guid id) {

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

    public static async Task<WorkoutSummary?> GetSummaryAsync(Guid id) {

        var workout = await LoadWorkoutAsync(id);

        if (workout is null)
            return null;

        Guid commonId = workout.TemplateId ?? workout.Id;

        var count = await (_db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM WorkoutRow WHERE TemplateId = ? OR Id = ?",
            commonId, commonId) is var c && c is not null
            ? c
            : Task.FromResult(1));

        return WorkoutSummary.From(workout, count);
    }

    public static async Task<List<RecentWorkoutEntry>> GetRecentWorkoutsAsync(int count) {

        var rows = await _db.Table<WorkoutRow>()
            .OrderByDescending(w => w.StartedAt)
            .Take(count)
            .ToListAsync();

        var summaries = new List<RecentWorkoutEntry>();

        foreach (var row in rows) {

            var workout = await LoadWorkoutAsync(row.Id);

            if (workout is not null)
                summaries.Add(new RecentWorkoutEntry(workout));
        }

        return summaries;
    }

    public static async Task SaveSettingsAsync(Settings s)
        => await _db.InsertOrReplaceAsync(SettingsRow.From(s));

    public static async Task<Settings> LoadSettingsAsync()
        => (await _db.FindAsync<SettingsRow>(1))?.ToSettings() ?? new Settings();
}
