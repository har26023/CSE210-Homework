using System;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("Running", "11/22/2012", 30, 6.00);
        Cycling cycling = new Cycling("Cycling", "6/12/1999", 120, 18.31);
        Swimming swimming = new Swimming("Swimming", "1/5/2025", 60, 20);
        List<Activity> activities = new List<Activity>{running, cycling, swimming};
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.Summary());
        }
    }
}