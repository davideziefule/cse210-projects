using System;

// Exceeding Requirements / Creativity Notes:
// 1. Dynamic Quest Title / Rank Progression: Player rank updates automatically based on total score
//    (e.g., Novice Seeker -> Wayfarer -> Warden -> Keeper -> Eternal Champion).
// 2. Safe Input & File Validation: Handles invalid menu choices, numeric inputs, and missing/corrupt
//    save files gracefully without crashing.
// 3. Event Feedback & Bonus Alerts: Clearly displays points earned and bonus awards when a
//    ChecklistGoal reaches its target count.

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}