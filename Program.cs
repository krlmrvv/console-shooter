
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

Player player = new Player(10, 5);

bool isInGame = true;

List<Bullet> bullets = new List<Bullet>();
List<Enemy> enemies = new List<Enemy>();

initializeEnemies(5);

Console.CursorVisible = false;

while (isInGame)
{
    if (Console.KeyAvailable)
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);

        switch (keyInfo.Key)
        {
            case ConsoleKey.LeftArrow:
                if (player.x > 0)
                    player.x--;
                player.direction = "LEFT";
                break;
            case ConsoleKey.RightArrow:
                if (player.x < Console.WindowWidth - 1)
                    player.x++;
                player.direction = "RIGHT";
                break;
            case ConsoleKey.UpArrow:
                if (player.y > 0)
                    player.y--;
                player.direction = "UP";
                break;
            case ConsoleKey.DownArrow:
                if (player.y < Console.WindowHeight - 1)
                    player.y++;
                player.direction = "DOWN";
                break;
            case ConsoleKey.Spacebar:
                createBullet();
                break;
            case ConsoleKey.Escape:
                isInGame = false;
                break;
        }
    }

    foreach (var bullet in bullets)
    {
        switch (bullet._direction)
        {
            case "LEFT":
                bullet.x--;
                break;
            case "RIGHT":
                bullet.x++;
                break;
            case "UP":
                bullet.y--;
                break;
            case "DOWN":
                bullet.y++;
                break;
        }
    }


    bullets.RemoveAll(b =>
        b.x < 0 || b.x >= Console.WindowWidth ||
        b.y < 0 || b.y >= Console.WindowHeight);


    List<Bullet> bulletsToRemove = new List<Bullet>();
    List<Enemy> enemiesToRemove = new List<Enemy>();

    foreach (var enemy in enemies)
    {
        foreach (var bullet in bullets)
        {
            if (bullet.x == enemy.x && bullet.y == enemy.y)
            {
                if (!enemiesToRemove.Contains(enemy))
                    enemiesToRemove.Add(enemy);
                if (!bulletsToRemove.Contains(bullet))
                    bulletsToRemove.Add(bullet);
            }
        }
    }


    foreach (var enemy in enemiesToRemove)
        enemies.Remove(enemy);
    foreach (var bullet in bulletsToRemove)
        bullets.Remove(bullet);


    Console.Clear();


    Console.SetCursorPosition(player.x, player.y);
    Console.Write(player.symbol);


    foreach (var bullet in bullets)
    {
        Console.SetCursorPosition(bullet.x, bullet.y);
        Console.Write('*');
    }

    foreach (var enemy in enemies)
    {
        Console.SetCursorPosition(enemy.x, enemy.y);
        Console.Write(enemy.symbol);
    }

    Thread.Sleep(50);
}

Console.CursorVisible = true;

void createBullet()
{
    Bullet newBullet = new(player.x, player.y, player.direction);
    bullets.Add(newBullet);
}

void spawnEnemy()
{
    Random rand = new Random();
    int enemyX = rand.Next(0, Console.WindowWidth);
    int enemyY = rand.Next(0, Console.WindowHeight);
    Enemy newEnemy = new(enemyX, enemyY);
    enemies.Add(newEnemy);
}

void initializeEnemies(int amount)
{
    for (int i = 0; i < amount; i++)
    {
        spawnEnemy();
    }
}