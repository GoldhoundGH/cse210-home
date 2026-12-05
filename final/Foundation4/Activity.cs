using System.Runtime.InteropServices;

public abstract class Activity
{
    private string _date;
    private double _time;
    private double _distance;
    private double _speed;
    private double _pace;
    private string _activity;
    // private string _summary;

    public Activity(string date, double time)
    {
        _date = date;
        _time = time;
    }
    public void SetActivity(string activity)
    {
        _activity = activity;
    }
    public void SetSpeed(double speed)
    {
        _speed = speed;
    }
    public double GetSpeed()
    {
        return _speed;
    }
    public string GetDate()
    {
        return _date;
    }

    public double GetTime()
    {
        return _time;
    }

    public void SetDistance(double distance)
    {
        _distance = distance;
    }
    public double GetDistance()
    {
        return _distance;
    }
    public void SetPace(double pace)
    {
        _pace = pace;
    }
    public double GetPace()
    {
        return _pace;
    }
    public string GetActivity()
    {
        return _activity;
    }

    public abstract void CalcDistance();
    public abstract void CalcSpeed();
    public void CalcPace() // unnecessary for this method to be abstract and overridden since all 3 child classes have the same code to calculate pace, as below
    {
        SetPace(Math.Round(GetTime() / GetDistance(), 2));
    }
    public string GetSummary()
    {
        return $"{GetDate()} {GetActivity()} ({GetTime()} min) - Distance: {GetDistance()} km, Speed: {GetSpeed()} kmph, Pace: {GetPace()} min per km";
    }
}