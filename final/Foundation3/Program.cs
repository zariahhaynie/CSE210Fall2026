using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("222 1st st, Rexburg, ID");
        Address address2 = new Address("333 2nd st, Rexburg, ID");
        Address address3 = new Address("444 3rd st, Rexburg, ID");

        Lecture lecture = new Lecture(
            "birthday party",
            "its your birthday.",
            "december 12th",
            "9 PM",
            address1,
            "Jane Doe",
            30);

        Reception reception = new Reception(
            "baby shower",
            "celebrate the new baby.",
            "December 15th",
            "6:00 PM",
            address2,
            "rsvp@gmail.com");

        Outdoor outdoor = new Outdoor(
            "Picnic",
            "eat yummy snacks with friends",
            "July 1st",
            "12:00 PM",
            address3,
            "Cloudy but warm");

        List<Event> events = new List<Event>();

        events.Add(lecture);
        events.Add(reception);
        events.Add(outdoor);

        foreach (Event e in events)
        {
            Console.WriteLine("Standard Details:");
            Console.WriteLine(e.GetDetails());
            Console.WriteLine();

            Console.WriteLine("Full Details:");
            Console.WriteLine(e.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("Short Description:");
            Console.WriteLine(e.GetShortDescription());
            Console.WriteLine();

        }
    }
}