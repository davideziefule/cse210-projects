
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Mindfulness;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private List<string> _remainingQuestions;
    private Random _random;

    public ReflectingActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless.",
            "Think of a time when you overcame a difficult challenge."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };

        _remainingQuestions = new List<string>(_questions);
        ShuffleQuestions();
    }

    private void ShuffleQuestions()
    {
        for (int i = _remainingQuestions.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);

            string temporary = _remainingQuestions[i];
            _remainingQuestions[i] = _remainingQuestions[j];
            _remainingQuestions[j] = temporary;
        }
    }

    private string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    private string GetNextQuestion()
    {
        if (_remainingQuestions.Count == 0)
        {
            _remainingQuestions = new List<string>(_questions);
            ShuffleQuestions();
        }

        string question = _remainingQuestions[0];
        _remainingQuestions.RemoveAt(0);

        return question;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();

        Console.WriteLine($"--- {GetRandomPrompt()} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");

        Console.ReadLine();

        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed.TotalSeconds < GetDuration())
        {
            double remaining = GetDuration() - stopwatch.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            Console.WriteLine();
            Console.WriteLine(GetNextQuestion());
            Console.WriteLine();

            double pauseDuration = Math.Min(5, remaining);

            ShowSpinnerFor(pauseDuration);
        }

        stopwatch.Stop();

        DisplayEndingMessage();
    }
}
