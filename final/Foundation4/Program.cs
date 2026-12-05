using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        activities.Add(new Swimming("July 5, 2026",32,12.5));
        activities.Add(new Biking("July 10, 2026",94,25));
        activities.Add(new Running("July 14, 2026",45,8));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}