Player player = new Player("Maciek", 100, 25);
Player player2 = new Player("Patryk", 220, 5);
Enemy goblin = new Enemy("Goblin", 30, 8);

int totalHP = 0;
int defeated = 0;
int i = 1;

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30, 8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork", 70, 15),
    new Enemy("Troll", 150, 22),
    new Enemy("Mimick", 80, 14)
};

Enemy  highestHP = enemies[0];
foreach (Enemy enemy in enemies)
{
    if(enemy.IsAlive())
    {
        Console.WriteLine($"{i}. {enemy.Name}: {enemy.Health} HP");
        totalHP += enemy.Health;
        if(enemy.Health > highestHP.Health)
        {
            highestHP = enemy;
        }
        i++;
    }
    if(!enemy.IsAlive())
    {
        defeated++;
    }
}

if(highestHP.IsAlive())
{
Console.WriteLine($"Najwięcej HP ma: {highestHP.Name}: {highestHP.Health} HP");
}
Console.WriteLine($"Pokonani przeciwnicy: {defeated}");
player.GetExp(150);
Console.WriteLine($"Maciek's EXP: {player.Experience}, Maciek's LEVEL: {player.Level}");
Console.WriteLine($"Maciek's Health: {player.Health}");
Console.WriteLine($"Patryk's Health: {player2.Health}");

Console.Write("Którego przeciwnika chcesz zaatakować: ");
int choose = int.Parse(Console.ReadLine());


if(choose >= 1 && choose <= enemies.Count)
{
    Enemy target = enemies[choose - 1];
    Console.WriteLine($"Walka z {target.Name}");
    while(target.IsAlive() && player.IsAlive())
    {
        target.TakeDamage(20);
        Console.WriteLine($"{target.Name} ma {target.Health} HP");

        if(target.IsAlive())
        {
            player.TakeDamage(target.Damage);
            Console.WriteLine($"{player.Name} ma {player.Health} HP");
        }
        else
        {
            Console.WriteLine("Przeciwnik nie żyje");
        }
        
        if(!player.IsAlive())
        {
            Console.WriteLine("Nie żyjesz!");
        }
    }
}
else
{
    Console.WriteLine("Zły numer");
}