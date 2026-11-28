using System;
using System.Collections.Generic;
using System.Threading;

// Base class: everything the activities have in common lives here.
public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    private Random _random = new Random();

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = GetNumber();

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} Activity.");
        ShowSpinner(4);
    }

    // Shows a spinning line. "\b \b" erases the last character.
    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[i % 4]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;
        }
    }

    // Counts down, erasing each number before showing the next.
    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    // Picks a random item and removes it from the unused list so it is not
    // repeated. When the unused list is empty, it is refilled from the full list.
    protected string GetRandomItem(List<string> allItems, List<string> unusedItems)
    {
        if (unusedItems.Count == 0)
        {
            unusedItems.AddRange(allItems);
        }

        int index = _random.Next(unusedItems.Count);
        string item = unusedItems[index];
        unusedItems.RemoveAt(index);
        return item;
    }

    // Keeps asking until the user types a whole number greater than 0.
    private int GetNumber()
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
        {
            Console.Write("Please enter a whole number greater than 0: ");
        }
        return number;
    }
}