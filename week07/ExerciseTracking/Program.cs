using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the ExerciseTracking Project.");

        Running running = new Running(new DateTime(2026, 12, 6), 30, 4.8);

        Cycling cycling = new Cycling(new DateTime(2026, 12, 6), 45, 20);

        Swimming swimming = new Swimming(new DateTime(2026, 12, 6), 30, 20);

        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}