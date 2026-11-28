
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Mindfulness;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private int _count;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",
            "What are some things you are grateful for?"
        };

        _count = 0;
    }

    private string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();

        Console.WriteLine($"--- {GetRandomPrompt()} ---");

        Console.WriteLine();
        Console.WriteLine("You may begin in:");

        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("Start listing your responses.");
        Console.WriteLine("Press Enter after each item.");
        Console.WriteLine();

        _count = 0;

        string currentItem = "";

        Stopwatch stopwatch = Stopwatch.StartNew();

        Console.Write("> ");

        while (stopwatch.Elapsed.TotalSeconds < GetDuration())
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(currentItem))
                    {
                        _count++;
                        Console.WriteLine();
                        Console.WriteLine($"Item {_count} recorded.");

                        currentItem = "";
                        Console.Write("> ");
                    }
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (currentItem.Length > 0)
                    {
                        currentItem = currentItem.Substring(
                            0,
                            currentItem.Length - 1
                        );

                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentItem += key.KeyChar;
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        stopwatch.Stop();

        if (!string.IsNullOrWhiteSpace(currentItem))
        {
            _count++;
        }

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine($"You listed {_count} items!");

        DisplayEndingMessage();
    }
}
