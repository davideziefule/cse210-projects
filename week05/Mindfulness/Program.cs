// CREATIVITY AND EXCEEDING REQUIREMENTS:
//
// 1. Added session tracking to count completed activities.
// 2. Added total mindfulness time tracking.
// 3. Added persistent session history using a text file.
// 4. The program loads previous session records when it starts,
//    allowing users to track their progress across multiple runs.
//
// These features make the program more useful by helping users
// monitor their mindfulness habits and consistency.

using System;
using System.Collections.Generic;
using System.IO;

namespace Mindfulness;

class Program
{
    private static Dictionary<string, int> _sessionCounts =
        new Dictionary<string, int>();

    private static int _totalSessions = 0;
    private static int _totalDuration = 0;

    private static string _historyFile = "mindfulness_history.txt";

    static void Main(string[] args)
    {
        LoadHistory();

        int choice = 0;

        while (choice != 4)
        {
            Console.Clear();

            Console.WriteLine("Welcome to the Mindfulness Program!");
            Console.WriteLine();

            DisplayStatistics();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start Breathing Activity");
            Console.WriteLine("  2. Start Reflection Activity");
            Console.WriteLine("  3. Start Listing Activity");
            Console.WriteLine("  4. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine();
                Console.WriteLine("Invalid input. Please enter a number.");
                Console.WriteLine("Press Enter to continue.");
                Console.ReadLine();

                continue;
            }

            switch (choice)
            {
                case 1:
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();

                    RecordSession(
                        "Breathing Activity",
                        breathing.GetDuration()
                    );

                    break;

                case 2:
                    ReflectingActivity reflecting = new ReflectingActivity();
                    reflecting.Run();

                    RecordSession(
                        "Reflection Activity",
                        reflecting.GetDuration()
                    );

                    break;

                case 3:
                    ListingActivity listing = new ListingActivity();
                    listing.Run();

                    RecordSession(
                        "Listing Activity",
                        listing.GetDuration()
                    );

                    break;

                case 4:
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    Console.WriteLine("Remember to take time to care for yourself.");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Please select an option between 1 and 4.");
                    Console.WriteLine("Press Enter to continue.");
                    Console.ReadLine();
                    break;
            }

            if (choice >= 1 && choice <= 3)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }

    private static void RecordSession(string activityName, int duration)
    {
        if (!_sessionCounts.ContainsKey(activityName))
        {
            _sessionCounts[activityName] = 0;
        }

        _sessionCounts[activityName]++;
        _totalSessions++;
        _totalDuration += duration;

        string record =
            $"{activityName}|{duration}|{DateTime.Now:O}";

        try
        {
            File.AppendAllText(
                _historyFile,
                record + Environment.NewLine
            );

            Console.WriteLine();
            Console.WriteLine("Your session has been saved.");
        }
        catch (IOException)
        {
            Console.WriteLine();
            Console.WriteLine("Warning: Your session could not be saved to the history file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine();
            Console.WriteLine("Warning: Permission denied when saving session history.");
        }
    }

    private static void LoadHistory()
    {
        if (!File.Exists(_historyFile))
        {
            return;
        }

        try
        {
            string[] records = File.ReadAllLines(_historyFile);

            foreach (string record in records)
            {
                string[] parts = record.Split('|');

                if (parts.Length == 3 &&
                    int.TryParse(parts[1], out int duration) &&
                    duration > 0)
                {
                    string activityName = parts[0];

                    if (!_sessionCounts.ContainsKey(activityName))
                    {
                        _sessionCounts[activityName] = 0;
                    }

                    _sessionCounts[activityName]++;
                    _totalSessions++;
                    _totalDuration += duration;
                }
            }
        }
        catch (IOException)
        {
            Console.WriteLine("Warning: Could not load session history.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Warning: Permission denied when loading session history.");
        }
    }

    private static void DisplayStatistics()
    {
        Console.WriteLine("========== MINDFULNESS STATISTICS ==========");
        Console.WriteLine();

        Console.WriteLine(
            $"Breathing sessions: {GetSessionCount("Breathing Activity")}"
        );

        Console.WriteLine(
            $"Reflection sessions: {GetSessionCount("Reflection Activity")}"
        );

        Console.WriteLine(
            $"Listing sessions: {GetSessionCount("Listing Activity")}"
        );

        Console.WriteLine();

        Console.WriteLine($"Total completed sessions: {_totalSessions}");
        Console.WriteLine($"Total mindfulness time: {_totalDuration} seconds");

        Console.WriteLine("============================================");
    }

    private static int GetSessionCount(string activityName)
    {
        if (_sessionCounts.ContainsKey(activityName))
        {
            return _sessionCounts[activityName];
        }

        return 0;
    }
}
