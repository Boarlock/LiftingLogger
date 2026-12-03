using Lifting.Core;
using SQLite;

namespace Lifting.Data;

internal sealed class WorkoutRow {

    [PrimaryKey] public Guid Id { get; set; }
    [Indexed] public Guid? TemplateId { get; set; }
    public string? Name { get; set; }
    public TimeSpan Elapsed { get; set; }
    public TimeSpan StartedAt { get; set; }

    public static WorkoutRow From(Workout w) => new() {

        Id = w.Id,
        TemplateId = w.TemplateId,
        Name = w.CustomName,
        Elapsed = w.Elapsed,
        StartedAt = w.StartedAt
    };

    public Workout ToWorkout() {

        Workout workout = new() {

            Id = Id,
            TemplateId = TemplateId,
            Elapsed = Elapsed,
            StartedAt = StartedAt
        };

        workout.Rename(Name);
        return workout;
    }

    public WorkoutSummary ToWorkoutSummary() {

        return new WorkoutSummary {

            TemplateId = TemplateId ?? Id,
            Id = Id,
            Name = Name,
            StartedAt = StartedAt,
            Elapsed = Elapsed
        };
    }
}
