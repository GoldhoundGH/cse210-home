public class Running : Activity
{
    public Running(string date, double time, double distance) : base (date, time)
    {
        SetDistance(distance);
        SetActivity("Running");
        CalcDistance();
        CalcSpeed();
        CalcPace();
    }
    public override void CalcSpeed()
    {
        SetSpeed(Math.Round(GetDistance() / GetTime() * 60, 2));
    }
    public override void CalcDistance()
    {
        SetDistance(GetDistance());
    }
}