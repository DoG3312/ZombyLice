
public interface IDamageable
{
    int Health { get; }
    int MaxHealth { get; }
    bool IsDead { get; }

    void TakeDamage(int amount);
    void Heal(int amount);
}
