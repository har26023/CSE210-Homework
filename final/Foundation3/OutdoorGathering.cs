class OutdoorGathering : Event
{
    private string _weather;

    public OutdoorGathering(string title, string description, string date, string time, Address address, string weather) : base(title, description, date, time, address)
    {
        _weather = weather;
    }

    public override void ShortDisplay()
    {
        Console.WriteLine($"Event Type: Outdoor Gathering\nTitle: {GetTitle()}\nDate: {GetDate()}");
    }

    public override void FullDisplay()
    {
        StandardDisplay();
        Console.WriteLine($"Event Type: Outdoor Gathering\nWeather: {_weather}");
    }
}