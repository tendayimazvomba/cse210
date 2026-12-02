using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {

    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();

            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

            Console.Write("Breathe in...");
            ShowCountDown(Math.Min(4, remainingSeconds));

            Console.WriteLine();

            if (DateTime.Now >= endTime)
            {
                break;
            }

            remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

            Console.Write("Breathe out...");
            ShowCountDown(Math.Min(6, remainingSeconds));
            
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}