using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the ExerciseTracking Project.");

        List<Activity> activities = new List<Activity>();

        Running running = new Running(
            new DateTime(2026, 12, 1), 30, 5.0
        );

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 2), 45, 20.0
        );

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 3), 40, 30
        );

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
