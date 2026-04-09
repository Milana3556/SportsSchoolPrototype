using System.Collections.Generic;

namespace SportsSchoolPrototype;
public class WorkoutPlan : IMyCloneable<WorkoutPlan>
{
    public List<Exercise> Exercises { get; set; } = new();
    public int DurationMinutes { get; set; }
    public HeartRateZone TargetZone { get; set; } = new();

    public WorkoutPlan Clone()
    {
        var clone = new WorkoutPlan();
        clone.DurationMinutes = this.DurationMinutes;
        clone.TargetZone = this.TargetZone.Clone();

        foreach (var ex in this.Exercises)
            clone.Exercises.Add(ex.Clone());

        return clone;
    }
}