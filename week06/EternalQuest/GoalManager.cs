using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please enter a valid option (1-6).");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        string rank = GetRankForScore(_score);
        Console.WriteLine($"You have {_score} points. | Rank: {rank}");
    }

    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string typeChoice = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine()?.Trim() ?? "";

        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
            Console.WriteLine("Simple Goal created.");
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
            Console.WriteLine("Eternal Goal created.");
        }
        else if (typeChoice == "3")
        {
            int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadNonNegativeInt("What is the bonus for accomplishing it that many times? ");

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
            Console.WriteLine("Checklist Goal created.");
        }
        else
        {
            Console.WriteLine("Invalid goal type. Returning to main menu.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        ListGoalNames();
        int goalNumber = ReadIntInRange("Which goal did you accomplish? ", 1, _goals.Count);

        Goal selectedGoal = _goals[goalNumber - 1];
        int pointsEarned = selectedGoal.RecordEvent();

        if (pointsEarned > 0)
        {
            _score += pointsEarned;
            Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            Console.WriteLine($"You now have {_score} points.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(fileName))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {fileName}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine()?.Trim() ?? "";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("Invalid save file format.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(":", 2);
            if (parts.Length < 2)
            {
                continue;
            }

            string goalType = parts[0];
            string[] data = parts[1].Split(",");

            if (goalType == "SimpleGoal" && data.Length >= 4)
            {
                string name = data[0];
                string description = data[1];
                int points = int.Parse(data[2]);
                bool isComplete = bool.Parse(data[3]);
                loadedGoals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (goalType == "EternalGoal" && data.Length >= 3)
            {
                string name = data[0];
                string description = data[1];
                int points = int.Parse(data[2]);
                loadedGoals.Add(new EternalGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal" && data.Length >= 6)
            {
                string name = data[0];
                string description = data[1];
                int points = int.Parse(data[2]);
                int bonus = int.Parse(data[3]);
                int target = int.Parse(data[4]);
                int amountCompleted = int.Parse(data[5]);
                loadedGoals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine($"Loaded {_goals.Count} goals from {fileName}.");
    }

    private string GetRankForScore(int score)
    {
        if (score >= 5000) return "Eternal Champion";
        if (score >= 2500) return "Quest Keeper";
        if (score >= 1000) return "Seasoned Wayfarer";
        if (score >= 300) return "Initiate";
        return "Novice Seeker";
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a positive whole number.");
        }
    }

    private int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a zero or positive whole number.");
        }
    }

    private int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Please enter a number between {min} and {max}.");
        }
    }
}