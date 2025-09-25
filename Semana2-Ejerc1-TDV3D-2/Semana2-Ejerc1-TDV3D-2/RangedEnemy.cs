using System;
using System.Collections.Generic;
using System.Linq;

public class RangedEnemy : Character
{
    private int bullets;
    private int maxBullets;

    public RangedEnemy(float health, float damage, int bullets = 5) : base(health, damage)
    {
        this.bullets = bullets;
        this.maxBullets = bullets;
        Console.WriteLine($"Ranged Enemy created - Health: {health}, Damage: {damage}, Bullets: {bullets}");
    }

    public override float GetDamage()
    {
        if (bullets <= 0)
        {
            Console.WriteLine("Ranged Enemy out of bullets, cannot attack");
            return 0;
        }

        bullets--;
        Console.WriteLine($"Ranged Enemy shoots. Bullets remaining: {bullets}");
        return damage;
    }

    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);
        if (!IsAlive())
        {
            Console.WriteLine("Ranged Enemy defeated!");
        }
    }

    public int BulletsLeft => bullets;
    public bool HasBullets => bullets > 0;
}
