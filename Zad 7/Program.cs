int totalHP = 0;
int defeated = 0;
int i = 1;
int qpotions = 1;

Player player = new Player("Patryk", 220, 5);
Item potion = new Item("Potion", 30, 1, 23);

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

int a = int.Parse(Console.ReadLine());

while(a >= 1 && a <= 3)
switch(a)
{
    case 1:
        Console.Write("Którego przeciwnika chcesz zaatakować: ");
        int choose = int.Parse(Console.ReadLine());

        if(choose >= 1 && choose <= enemies.Count)
        {
            int tura = 1;
            Enemy target = enemies[choose - 1];
            Console.WriteLine($"Walka z {target.Name}");

            CheckStatus(target);

            Turn(tura, target);
        }
        else
        {
            Console.WriteLine("Zły numer");
        }
    break;
    case 2:
        //ShowEQ();
    break;
    case 3:
        qpotions = BuyPotion(potion);
    break;
    default:
        Console.WriteLine("Wrong Number!");
    break;
}



void CheckStatus(Enemy target)
{
    Console.WriteLine($"{player.Name}: {player.Health} HP");
    Console.WriteLine($"{target.Name}: {target.Health} HP");
}

void Turn(int turnLocal, Enemy target)
{
    while(target.IsAlive() && player.IsAlive())
    {        
        Console.WriteLine($"Tura {turnLocal}");
        target.TakeDamage(20);
        Console.WriteLine($"{target.Name}: {target.Health} HP");

        if(target.IsAlive())
        {
            player.TakeDamage(target.Damage);
            Console.WriteLine($"{player.Name}: {player.Health} HP");
            
        }

        Console.WriteLine($"End of turn {turnLocal}.");

        if(!target.IsAlive())
        {
            Console.WriteLine("Przeciwnik pokonany");
            defeated++;
        }
        
        if(!player.IsAlive())
        {
            Console.WriteLine("Nie żyjesz!");
        }
        turnLocal++;
    } 
}

int BuyPotion(Item potion)
{
    if(player.Gold >= potion.Price)
    {
        Console.WriteLine("You bought a potion!");
        qpotions++;
        Console.WriteLine($"Potions: {qpotions}");
        player.Gold -= potion.Price;
    }
    else
    {
        Console.WriteLine("You don't have enough money!");
    }

    return qpotions;
}