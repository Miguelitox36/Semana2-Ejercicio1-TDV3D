using System;
using System.Collections.Generic;
using System.Linq;

public class MeleeEnemy : Character
{
    public MeleeEnemy(float health, float damage) : base(health, damage)
    {
        Console.WriteLine($"Melee Enemy created - Health: {health}, Damage: {damage}");
    }

    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);
        if (!IsAlive())
        {
            Console.WriteLine("Melee Enemy defeated!");
        }
    }
}
