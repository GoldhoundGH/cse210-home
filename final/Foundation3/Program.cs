using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("15 Fox Dr","Kent","Montana","USA");
        Address address2 = new Address("2075 Politboro Ka","St. Petersburg","Initsiativa","Russia");
        Address address3 = new Address("Last-Stop Road","Middle-o-Nowhere","Sea of Tranquility","Moon");

        string desc1 = "A discourse on the culture, quirks, and society of the inhabitants of the moon.";
        Event event1 = new Lecture("Regarding Moon-men",desc1,"Sept 09, 1990","6:00 PM",address1,"Buzz Aldrin",180);

        string desc2 = "Meeting of representatives from around the globe in celebration of the lunar discovery.";
        Event event2 = new Reception("'Not Alone' Celebratory Union",desc2, "November 21, 1990","9:00 PM",address2,"not-alone,rspv@kremlin.ru");

        string desc3 = "Beautiful outdoor celebration of Earth-men and Moon-men cooperation held in the Sea of Tranquility. (Bring your own space suit - oxygen provided).";
        Event event3 = new Gathering("Binary Union Celebration",desc3,"June 4, 1991","<Lunar standard time not established yet>",address3,"Light meteors expected - bring whipple shields.");

        List<Event> events = new List<Event>(){event1,event2,event3};

        Console.WriteLine("Short Description:");
        foreach (Event ev in events)
        {
            ev.ShortDisplay();
        }
        Console.Write("Press enter to continue...");
        Console.ReadLine();
        

        Console.WriteLine("Standard Details:");
        foreach (Event ev in events)
        {
            ev.BasicDisplay();
        }
        Console.Write("Press enter to continue...");
        Console.ReadLine();

        Console.WriteLine("Full Details:");
        foreach (Event ev in events)
        {
            ev.FullDisplay();
        }

    }
}