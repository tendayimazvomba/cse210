using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        Activity activity = new Activity("Test", "This is a test of the Activity base class.");

        activity.DisplayStartingMessage();
        activity.DisplayEndingMessage();
    }
}