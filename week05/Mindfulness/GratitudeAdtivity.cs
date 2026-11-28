using System;
using System.Collections.Generic;

public class GratitudeActivity : Activity
{
    private List<string> _prompts;
    private List<string> _unusedPrompts;

    public GratitudeActivity()
        : base("Gratitude",
               "This activity will help you focus on the good in your life by having you write down things you are grateful for, then reading them back to yourself.")
    {
        _unusedPrompts = new List<string>();
        _prompts = new List<string>
        {
            "What are small things that made you smile recently?",
            "Who has made your life better, and how?",
            "What opportunities do you have today that you are thankful for?",
            "What are comforts in your daily life that you often overlook?",
            "What challenges have taught you something you are grateful for?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Write down things you are grateful for in response to this prompt:");
        Console.WriteLine($"--- {GetRandomItem(_prompts, _unusedPrompts)} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        List<string> items = GetGratitudeList();
        DisplayGratitudeList(items);

        DisplayEndingMessage();
    }

    // Keeps reading lines until the time is up.
    public List<string> GetGratitudeList()
    {
        List<string> items = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (item != "")
            {
                items.Add(item);
            }
        }

        return items;
    }

    // Shows each item one at a time with a short pause.
    public void DisplayGratitudeList(List<string> items)
    {
        Console.WriteLine();
        Console.WriteLine("Take a moment to read what you are grateful for:");
        foreach (string item in items)
        {
            Console.WriteLine($"  * {item}");
            ShowSpinner(2);
        }
    }
}