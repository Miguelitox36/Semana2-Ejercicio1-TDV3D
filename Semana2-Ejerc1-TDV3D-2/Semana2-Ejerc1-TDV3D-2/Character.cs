using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Character
{
    protected float health;
    protected float damage;

    public Character(float health, float damage)
    {
        this.health = health;
        this.damage = damage;
    }
        
    public virtual void TakeDamage(float amount)
    {
        health -= amount;
        if (health < 0) health = 0;
        Console.WriteLine($"{GetType().Name} took {amount} damage. Health remaining: {health}");
    }
        
    public virtual float GetDamage()
    {
        return damage;
    }
        
    public virtual bool IsAlive()
    {
        return health > 0;
    }
    
    public float Health => health;
    public float Damage => damage;
}
