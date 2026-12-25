namespace HacHo
{
    /// <summary>Optional next to a FighterMotor: a fighter with his own weight who never slides off (a boss).</summary>
    public interface IBoatPassenger
    {
        float BoatWeight { get; }
    }
}
