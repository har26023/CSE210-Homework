class Running : Activity
{
    private double _distance;

    public Running(string type, string date, int length, double distance) : base(type, date, length)
    {
        _distance = distance;
    }

    public override double Distance()
    {
        return _distance;
    }

    public override double Speed()
    {
        return ((_distance / GetLength()) * 60);
    }

    public override double Pace()
    {
        return (GetLength() / _distance);
    }
}