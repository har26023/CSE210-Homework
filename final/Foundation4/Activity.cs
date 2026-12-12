using System.Collections.Specialized;
using System.Reflection.Metadata.Ecma335;

class Activity
{
    private string _type;
    private string _date;
    private int _length;

    public Activity(string type, string date, int length)
    {
        _type = type;
        _date = date;
        _length = length;
    }

    public string Summary()
    {
        return $"{_date} {_type} ({_length}) - Distance: {Distance()} miles, Speed: {Speed()} mph, Pace: {Pace()} min per mile";
    }

    public virtual double Distance()
    {
        return 0.00;
    }

    public virtual double Speed()
    {
        return 0.00;
    }

    public virtual double Pace()
    {
        return 0.00;
    }

    public double GetLength()
    {
        return _length;
    }
}