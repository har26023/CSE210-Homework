using System;

class Program
{
    static void Main(string[] args)
    {
        Video chubbyElectronFuze = new Video("America's Secret Weapon That Won WW2 - VT Fuze", "The Fat Electrician", "23:45", new List<Comment>
        {
            new Comment("aeonise", "World in WWII: \"Hey, is it better to make bigger explosions or more accurate ones?\"\nAmerica: sitting on nukes and VT fuses \"Unfortunately for you, I don't have to choose.\""),
            new Comment("OldSkuleNerd","Excited for this one.... Grandfather was a 5in and 3in naval gunner in WW2 and they were told they would be court martialed if they talked about it"),
            new Comment("Admiral.Snakbar","Germany's out there trying to create wonder weapons. Meanwhile the british are building floating tanks, Americans are weaponising christmas lights."),
            new Comment("davidlosey431","Admiral Lee famously, and against regulations, had a VT fuse turned into a cross section on his desk so he could examine it.")
        });
        Video chadSmithDrumeo = new Video("Red Hot Chili Peppers Grooves & Fills | Chad Smith", "Drumeo", "1:24:42", new List<Comment>
        {
            new Comment("commonoctopusmusic", "Sometimes a video like this needs to drop for you to remember why somebody is one of your all time favorite drummers. Chad's energy playing is like nobody else, and dude CLEARLY still loves everything he's doing."),
            new Comment("iwantmyvanback","Wow. There is so much emotion in Chads face when he hears the opening of Under the Bridge. There's nostalgia, and a lot of pain. He really is an artist"),
            new Comment("SwietyPatryk","1.5h long video with Chad Smith playing some iconic RHCP songs is an amazing gift. Thank you Drumeo."),
            new Comment("TCELL24","Chad is way funnier than Will Ferrell.")
        });
        Video fuzzyPadres = new Video("THE PADRES JUST SIGNED EVERYONE This is CRAZY..", "Fuzzy", "15:39", new List<Comment>
        {
            new Comment("OGTriple_OG", "Ruben Niebla is known for increasing velocity when it comes to these projects. He added 2-3 mphs to musgroves fastball after his TJ surgery and did the same with dylan cease and michael wacha when they got here. The way he added velo to cease is he told him to keep the glove closer to his chest so he has a more upright and compact delivery. If its not a mechanical issue, then he will play with your pitch sequencing or instill confidence. Its how he saved walker buehlers career last year and made snell a cy young despite snell walking everyone that year. Its small things like that that make niebla great."),
            new Comment("padres_glazer-23","As a padres fan, I'm so happy Christmas came early"),
            new Comment("StephsApex","Campy off the bench is actually insane lmao"),
            new Comment("CudaPlayz","This is by far the best chance for the Padres to finally beat LA for the division and hopefully beat em in the postseason! Go Padres!")
        });
        Video practicalNewOrleans = new Video("The Mind-Blowing Flaw That Flooded New Orleans", "Practical Engineering", "24:33", new List<Comment>
        {
            new Comment("LifeWithMatthew", "Fun fact, after Katrina the company I worked for at the time did a lot of the programming work for the additional pumps they installed to prevent this sort of flooding again.  Sometime after we were done there was another flood event and the pumps failed.  Not because we had failed int he programming, but because they had failed to do the required monthly testing of the system and the generators had no fuel to run."),
            new Comment("Buford_T_Justice","Don't feel bad Grady, I struggle with my garage storm surge simulations all the time..."),
            new Comment("mousefactors","Hazard creep makes me think of that Lord of Rings quotes \"legends turned into myths and things that should never have been forgotten were forgotten\""),
            new Comment("Machines.In.Action","Watching groundwater pressure become visible in the model made the failure click instantly. Great demonstration!.")
        });

        List<Video> videos = new List<Video>();
        videos.Add(chubbyElectronFuze);
        videos.Add(chadSmithDrumeo);
        videos.Add(fuzzyPadres);
        videos.Add(practicalNewOrleans);

        foreach (Video video in videos)
        {
            video.Print();
            Console.WriteLine();
        }
    }
}