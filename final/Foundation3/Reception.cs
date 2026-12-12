class Reception : Event
{
    private string _email;

    public Reception(string title, string description, string date, string time, Address address, string email) : base(title, description, date, time, address)
    {
        _email = email;
    }

    public override void ShortDisplay()
    {
        Console.WriteLine($"Event Type: Reception\nTitle: {GetTitle()}\nDate: {GetDate()}");
    }

    public override void FullDisplay()
    {
        StandardDisplay();
        Console.WriteLine($"Event Type: Reception\nEmail: {_email}");
    }
}