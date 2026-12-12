class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string title, string description, string date, string time, Address address, string speaker, int capacity) : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    public override void ShortDisplay()
    {
        Console.WriteLine($"Event Type: Lecture\nTitle: {GetTitle()}\nDate: {GetDate()}");
    }

    public override void FullDisplay()
    {
        StandardDisplay();
        Console.WriteLine($"Event Type: Lecture\nSpeaker: {_speaker}\nCapacity: {_capacity}");
    }
}