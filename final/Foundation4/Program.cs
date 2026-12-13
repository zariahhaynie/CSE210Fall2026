using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("December 12th", 30, 3);
        Cycling cycling = new Cycling("December 12th", 450000, 12);
        Swimming swimming = new Swimming("December 12th", 1, 20);

        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
        Console.Write("\nsummary... ");

for (int i = 0; i < 3; i++)
{
    Console.Write("|");
    Thread.Sleep(200);
    Console.Write("\b");

    Console.Write("/");
    Thread.Sleep(200);
    Console.Write("\b");

    Console.Write("-");
    Thread.Sleep(200);
    Console.Write("\b");

    Console.Write("\\");
    Thread.Sleep(200);
    Console.Write("\b");
    Console.WriteLine("DONE");
}
    }
}