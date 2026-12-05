public class Biking : Activity
{
    public Biking(string date, double time, double speed) : base (date, time)
    {
        SetSpeed(speed);
        SetActivity("Biking");
        CalcSpeed();
        CalcDistance();
        CalcPace();
    }

    public override void CalcSpeed()
    {
        SetSpeed(GetSpeed());
    }
    public override void CalcDistance()
    {
        SetDistance(Math.Round(GetSpeed() / 60 * GetTime(), 2));
    }
}