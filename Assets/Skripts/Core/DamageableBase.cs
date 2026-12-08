using UnityEngine;
using UnityEngine.Serialization;

public abstract class DamageableBase : MonoBehaviour, IDamageable
{
    [FormerlySerializedAs("MaxHP")]
    [SerializeField] protected int maxHp = 1;
    protected int hp;

    public int Health => hp;
    public int MaxHealth => maxHp;
    public bool IsDead { get; private set; }

    protected virtual void Awake()
    {
        hp = maxHp;
    }

    public virtual void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) { return; }

        hp -= amount;
        if (hp <= 0)
        {
            hp = 0;
            IsDead = true;
            Die();
        }
        OnHealthChanged();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) { return; }

        hp += amount;
        if (hp > maxHp) { hp = maxHp; }
        OnHealthChanged();
    }

    public void SetMaxHealth(int value)
    {
        maxHp = Mathf.Max(1, value);
        hp = maxHp;
        IsDead = false;
        OnHealthChanged();
    }

    public void AddMaxHealth(int delta)
    {
        maxHp = Mathf.Max(1, maxHp + delta);
        if (hp > maxHp) { hp = maxHp; }
        OnHealthChanged();
    }

    protected abstract void Die();

    protected virtual void OnHealthChanged() { }
}
