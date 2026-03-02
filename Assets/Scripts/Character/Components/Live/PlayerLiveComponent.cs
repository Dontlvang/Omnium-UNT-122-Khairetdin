using System;
using UnityEngine;

public class PlayerLiveComponent : ILiveComponent
{
    public event Action<Character> OnCharacterDeath;
    public event Action OnDeath;

    private Character owner;
    private float health;

    public bool IsAlive => health > 0;
    public int MaxHealth => 50;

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
        health = MaxHealth;
    }

    public void GetDamage(float damage)
    {
        Health -= damage;
        Debug.Log($"Player got {damage}. HP: {Health}");
    }

    private void SetDeath()
    {
        OnCharacterDeath?.Invoke(owner);
        OnDeath?.Invoke();
    }
}