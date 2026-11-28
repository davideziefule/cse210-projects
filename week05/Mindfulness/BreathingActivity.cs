
using System;
using System.Diagnostics;

namespace Mindfulness;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed.TotalSeconds < GetDuration())
        {
            double remaining = GetDuration() - stopwatch.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            double breathDuration = Math.Min(4, remaining);

            Console.WriteLine();
            Console.Write("Breathe in... ");
            ShowCountDownFor(breathDuration);

            remaining = GetDuration() - stopwatch.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            breathDuration = Math.Min(4, remaining);

            Console.WriteLine();
            Console.Write("Breathe out... ");
            ShowCountDownFor(breathDuration);
        }

        stopwatch.Stop();

        DisplayEndingMessage();
    }
}
