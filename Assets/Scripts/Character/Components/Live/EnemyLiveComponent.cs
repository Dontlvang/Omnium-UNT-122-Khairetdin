using System;
using UnityEngine;

public class EnemyLiveComponent : ILiveComponent
{
    public event Action OnDeath;
    public event Action<Character> OnCharacterDeath;

    private Character owner;
    private float health;

    public bool IsAlive => health > 0;
    public int MaxHealth => 10;

    public float Health
    {
        get => health;
        private set
        {
            health = value;
            if (health <= 0)
            {
                health = 0;
                SetDeath();
            }
        }
    }

    public void Initialize(Character selfCharacter)
    {
        owner = selfCharacter;
        health = MaxHealth; // важно: иначе 0 и враг "мертвый" сразу
    }

    public void GetDamage(float damage)
    {
        Health -= damage; // НЕ *1000, иначе враг умирает от любого касания
        Debug.Log($"Enemy got {damage}. HP: {Health}");
    }

    private void SetDeath()
    {
        OnCharacterDeath?.Invoke(owner);
        OnDeath?.Invoke();
    }
}