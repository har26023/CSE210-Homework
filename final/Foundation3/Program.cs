using System;

class Program
{
    static void Main(string[] args)
    {
        Event meeting = new Event("Meeting with Mom", "Talk to mom about life.", "12/12/2026", "14:06", new Address("308 Negra Arroyo Ln", "Albuquerque", "NM", "US"));
        Reception reception = new Reception("Wedding Reception", "Wedding Reception at Pala Mesa Resort", "7/21/2017", "16:00", new Address("2001 Old Hwy 395", "Fallbrook", "CA", "US"), "gaben@lol.com");
        Lecture lecture = new Lecture("Jordan Peterson Lecture", "Lecture at Fox Theater in Riverside by Jordan B. Peterson", "4/16/2022", "18:00", new Address("3801 Mission Inn Avenue", "Riverside", "CA", "US"), "Jordan B. Peterson", 4000);
        OutdoorGathering outdoorGathering = new OutdoorGathering("311 Concert", "311 plays at Rady Theater in San Diego.", "7/12/2027", "19:00", new Address("222 Marina Park Way", "San Diego", "CA", "US"), "Sunny");
        List<Event> events = new List<Event>{meeting, reception, lecture, outdoorGathering};
        foreach (Event thing in events)
        {
            thing.StandardDisplay();
            Console.WriteLine();
            thing.FullDisplay();
            Console.WriteLine();
            thing.ShortDisplay();
            Console.WriteLine();
        }
    }
}