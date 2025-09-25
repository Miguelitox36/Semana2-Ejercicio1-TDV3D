using System;
using System.Collections.Generic;
using System.Linq;

public class Game 
{
    private Player player;
    private List<Character> enemies;
    private int currentEnemyIndex = 0;

    public void StartGame()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("    WELCOME TO THE BATTLE GAME");
        Console.WriteLine("=====================================\n");
               
        CreatePlayer();
                
        CreateEnemies();

        Console.WriteLine($"\nPlayer vs {enemies.Count} enemies. Let the battle begin!\n");
                
        ControlGame();
    }

    private void CreatePlayer()
    {
        float playerHealth, playerDamage;

        do
        {
            Console.Write("Enter player health (1-100): ");
            while (!float.TryParse(Console.ReadLine(), out playerHealth) || playerHealth < 1 || playerHealth > 100)
            {
                Console.Write("Invalid input. Enter health (1-100): ");
            }

            Console.Write("Enter player damage (1-100): ");
            while (!float.TryParse(Console.ReadLine(), out playerDamage) || playerDamage < 1 || playerDamage > 100)
            {
                Console.Write("Invalid input. Enter damage (1-100): ");
            }

        } while (playerHealth < 1 || playerHealth > 100 || playerDamage < 1 || playerDamage > 100);

        player = new Player(playerHealth, playerDamage);
        Console.WriteLine();
    }

    private void CreateEnemies()
    {
        enemies = new List<Character>();
                
        enemies.Add(new MeleeEnemy(60f, 20f));
        enemies.Add(new RangedEnemy(40f, 30f, 4));
        enemies.Add(new MeleeEnemy(80f, 15f));
        enemies.Add(new RangedEnemy(35f, 25f, 3));

        Console.WriteLine($"\n{enemies.Count} enemies created\n");
    }

    public void ControlGame()
    {
        while (true)
        {            
            if (!player.IsAlive())
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine("           DEFEAT");
                Console.WriteLine("=====================================");
                Console.WriteLine("The player has been defeated. Game Over!");
                break;
            }

            if (!AreEnemiesAlive())
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine("           VICTORY");
                Console.WriteLine("=====================================");
                Console.WriteLine("All enemies have been defeated! You won!");
                break;
            }
                        
            PlayerTurn();
                        
            if (!AreEnemiesAlive()) continue;
                        
            EnemyTurn();

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    private void PlayerTurn()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("           PLAYER TURN");
        Console.WriteLine("=====================================");
        Console.WriteLine($"Player Health: {player.Health}");
        Console.WriteLine($"Player Damage: {player.Damage}\n");

        ShowAliveEnemies();

        int targetIndex;
        do
        {
            Console.Write("\nChoose enemy to attack (enter number): ");
            while (!int.TryParse(Console.ReadLine(), out targetIndex))
            {
                Console.Write("Invalid input. Enter a number: ");
            }

            targetIndex--;

            if (targetIndex < 0 || targetIndex >= enemies.Count)
            {
                Console.WriteLine("Invalid enemy number. Try again.");
                continue;
            }

            if (!enemies[targetIndex].IsAlive())
            {
                Console.WriteLine("This enemy is already dead. Choose another one.");
                continue;
            }

            break;

        } while (true);
                
        AttackEnemy(targetIndex);
    }

    private void ShowAliveEnemies()
    {
        Console.WriteLine("Available Enemies:");
        Console.WriteLine("------------------");

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].IsAlive())
            {
                string type = enemies[i] is MeleeEnemy ? "Melee" : "Ranged";
                string extraInfo = "";

                if (enemies[i] is RangedEnemy rangedEnemy)
                {
                    extraInfo = $" (Bullets: {rangedEnemy.BulletsLeft})";
                }

                Console.WriteLine($"{i + 1}. {type} Enemy - Health: {enemies[i].Health}{extraInfo}");
            }
            else
            {
                string type = enemies[i] is MeleeEnemy ? "Melee" : "Ranged";
                Console.WriteLine($"{i + 1}. {type} Enemy - DEAD");
            }
        }
    }

    private void AttackEnemy(int index)
    {
        float playerDamage = player.GetDamage();
        enemies[index].TakeDamage(playerDamage);

        string enemyType = enemies[index] is MeleeEnemy ? "Melee" : "Ranged";
        Console.WriteLine($"\nPlayer attacks {enemyType} Enemy #{index + 1} dealing {playerDamage} damage!");
    }

    private void EnemyTurn()
    {
        Console.WriteLine("\n=====================================");
        Console.WriteLine("           ENEMY TURN");
        Console.WriteLine("=====================================");

        List<Character> aliveEnemies = enemies.Where(e => e.IsAlive()).ToList();

        if (aliveEnemies.Count == 0) return;
                
        Character attackingEnemy = aliveEnemies[currentEnemyIndex % aliveEnemies.Count];
        float enemyDamage = attackingEnemy.GetDamage();

        string enemyType = attackingEnemy is MeleeEnemy ? "Melee" : "Ranged";

        if (enemyDamage > 0)
        {
            Console.WriteLine($"{enemyType} Enemy attacks!");
            player.TakeDamage(enemyDamage);
            Console.WriteLine($"Player took {enemyDamage} damage!");
        }
        else
        {
            Console.WriteLine($"{enemyType} Enemy tries to attack but has no bullets!");
        }

        currentEnemyIndex++;

        Console.WriteLine($"\nPlayer health after enemy attack: {player.Health}");
    }

    private bool AreEnemiesAlive()
    {
        return enemies.Any(enemy => enemy.IsAlive());
    }
}
