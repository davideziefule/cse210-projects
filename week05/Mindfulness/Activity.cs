
using System;
using System.Diagnostics;
using System.Threading;

namespace Mindfulness;

public class Activity
{
    private string _activityName;
    private string _description;
    private int _duration;

    public Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
        _duration = 0;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();

        Console.WriteLine($"Welcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");

        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive number: ");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good job!");
        Console.WriteLine("You have done a great job completing this activity.");

        ShowSpinner(2);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_activityName}.");
        Console.WriteLine($"You spent {_duration} seconds on this activity.");

        ShowSpinner(3);
        Console.WriteLine();
    }

    public void ShowSpinner(int seconds)
    {
        ShowSpinnerFor(seconds);
    }

    public void ShowSpinnerFor(double seconds)
    {
        string[] animation = { "|", "/", "-", "\\" };

        Stopwatch stopwatch = Stopwatch.StartNew();
        int index = 0;

        while (stopwatch.Elapsed.TotalSeconds < seconds)
        {
            Console.Write(animation[index]);
            Thread.Sleep(250);
            Console.Write("\b \b");

            index = (index + 1) % animation.Length;
        }
    }

    public void ShowCountDown(int seconds)
    {
        ShowCountDownFor(seconds);
    }

    public void ShowCountDownFor(double seconds)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed.TotalSeconds < seconds)
        {
            double remaining = seconds - stopwatch.Elapsed.TotalSeconds;

            int number = (int)Math.Ceiling(remaining);

            Console.Write(number);

            int sleepTime = Math.Min(
                1000,
                Math.Max(1, (int)Math.Ceiling(remaining * 1000))
            );

            Thread.Sleep(sleepTime);

            Console.Write("\b \b");
        }
    }
}
