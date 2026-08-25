namespace Code.Agent.Player.Modules
{
    public interface IDashCharger
    {
        bool CanDash { get; }
        void StartDashCooldown();
    }
}