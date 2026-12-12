class Address
{
    private string _line;
    private string _city;
    private string _state;
    private string _country;

    public Address(string line, string city, string state, string country)
    {
        _line = line;
        _city = city;
        _state = state;
        _country = country;
    }

    public string Display()
    {
        return $"{_line}, {_city}, {_state}, {_country}";
    }
}