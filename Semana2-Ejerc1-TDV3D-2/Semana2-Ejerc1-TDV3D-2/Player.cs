using System;
using System.Collections.Generic;
using System.Linq;

public class Player : Character
{
    public Player(float health, float damage) : base(health, damage)
    {
        Console.WriteLine($"Player created - Health: {health}, Damage: {damage}"); 
    }
}
