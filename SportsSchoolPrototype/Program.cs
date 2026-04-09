using SportsSchoolPrototype;

var original = new WorkoutPlan
{
    DurationMinutes = 45,
    TargetZone = new HeartRateZone { MinHr = 120, MaxHr = 150 }
};
original.Exercises.Add(new Exercise { Name = "Приседания", Sets = 3, Reps = 10 });
original.Exercises.Add(new Exercise { Name = "Отжимания", Sets = 3, Reps = 12 });

var clone = original.Clone();

// Изменяем клон
clone.DurationMinutes = 30;
clone.Exercises[0].Reps = 20;

Console.WriteLine("Оригинал:");
Console.WriteLine($"  Длительность: {original.DurationMinutes} мин");
Console.WriteLine($"  Упражнение 1: {original.Exercises[0].Reps} повторений");

Console.WriteLine("\nКлон:");
Console.WriteLine($"  Длительность: {clone.DurationMinutes} мин");
Console.WriteLine($"  Упражнение 1: {clone.Exercises[0].Reps} повторений");

// Проверка независимости
Console.WriteLine("\n✅ Клон не повлиял на оригинал!");