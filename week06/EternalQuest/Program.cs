


using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");

        // Creative addition: The program includes a level system.
        // Users earn experience points and progress through achievement levels.

        GoalManager goalManager = new GoalManager();

        goalManager.Start();
    }
}
