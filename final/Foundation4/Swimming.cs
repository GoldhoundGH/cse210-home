public class Swimming : Activity
{
    private double _laps;
    public Swimming(string date, double time, double laps) : base(date, time)
    {
        _laps = laps;
        SetActivity("Swimming");
        CalcDistance();
        CalcSpeed();
        CalcPace();
    }
    public override void CalcDistance()
    {
        SetDistance(Math.Round(_laps * .05, 2));
    }
    public override void CalcSpeed()
    {
        SetSpeed(Math.Round(GetDistance() / GetTime() * 60, 2));
    }
}