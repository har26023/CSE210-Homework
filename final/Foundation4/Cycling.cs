class Cycling : Activity
{
    private double _speed;

    public Cycling(string type, string date, int length, double speed) : base(type, date, length)
    {
        _speed = speed;
    }

    public override double Distance()
    {
        return (_speed * (GetLength() / 60.0));
    }

    public override double Speed()
    {
        return _speed;
    }

    public override double Pace()
    {
        return (GetLength() / Distance());
    }
}