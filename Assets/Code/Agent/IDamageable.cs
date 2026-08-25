namespace Code.Agent
{
    public interface IDamageable
    {
        void ApplyDamage(int value);
        void HealHp(int value);
    }
}