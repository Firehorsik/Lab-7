Player player = new Player("Maciek", 100, 25);
Player player2 = new Player("Patryk", 220, 5);
Enemy goblin = new Enemy("Goblin", 30, 8);

Console.WriteLine($"{player.Name} spotyka {goblin.Name}.");

goblin.TakeDamage(12);
Console.WriteLine($"{goblin.Name} ma {goblin.Health} HP.");


if (goblin.IsAlive())
{
    player.TakeDamage(goblin.Damage);
    Console.WriteLine($"{player.Name} ma {player.Health} HP.");
}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
}

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30, 8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork", 70, 15)
};

foreach (Enemy enemy in enemies)
{
    Console.WriteLine($"{enemy.Name}: {enemy.Health} HP");
}
//player.GetExp(150);
//Console.WriteLine($"EXP: {player.Experience}, LEVEL: {player.Level}");
Console.WriteLine($"Maciek's Health: {player.Health}");
Console.WriteLine($"Patryk's Health: {player2.Health}");
