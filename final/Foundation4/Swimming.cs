class Swimming : Activity
{
    private int _laps;

    public Swimming(string type, string date, int length, int laps) : base(type, date, length)
    {
        _laps = laps;
    }

    public override double Distance()
    {
        return (_laps * 50.0 / 1000.0 * 0.62);
    }

    public override double Speed()
    {
        return ((Distance() / GetLength()) * 60);
    }

    public override double Pace()
    {
        return (60 / Speed());
    }
}