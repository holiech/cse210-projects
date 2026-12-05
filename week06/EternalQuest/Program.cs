using System;


class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        LevelSystem level = new LevelSystem();

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"Score: {manager.GetScore()}");
            Console.WriteLine(level.GetLevel(manager.GetScore()));

            Console.WriteLine();
            Console.WriteLine("1. Create Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Load");
            Console.WriteLine("6. Quit");

            Console.Write("Select: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.DisplayGoals();
                    Console.Write("Goal Number: ");
                    int goal = int.Parse(Console.ReadLine());
                    manager.RecordEvent(goal - 1);
                    break;

                case "4":
                    Console.Write("Filename: ");
                    manager.SaveGoals(Console.ReadLine());
                    break;

                case "5":
                    Console.Write("Filename: ");
                    manager.LoadGoals(Console.ReadLine());
                    break;

                case "6":
                    running = false;
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("1. Simple");
        Console.WriteLine("2. Eternal");
        Console.WriteLine("3. Checklist");
        Console.WriteLine("4. Negative");

        Console.Write("Type: ");
        string type = Console.ReadLine();

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            manager.AddGoal(
                new SimpleGoal(name, desc, points));
        }
        else if (type == "2")
        {
            manager.AddGoal(
                new EternalGoal(name, desc, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be completed? ");
            int target;

            while (!int.TryParse(Console.ReadLine(), out target))

            {
                Console.Write("Please enter a valid number: ");
            }


            Console.Write("Bonus points: ");
            int bonus;

            while (!int.TryParse(Console.ReadLine(), out bonus))
            {
                Console.Write("Please enter a valid number: ");
            }

            manager.AddGoal(
                new ChecklistGoal(name, desc,
                points, target, bonus));
        }
        else if (type == "4")
        {
            manager.AddGoal(
                new NegativeGoal(name, desc, points));
        }
    }
}