Player player = new Player("Maciek", 110, 25);
player.AddItem(new Item("Mała mikstura", 30, 2));
player.AddItem(new Item("Duża mikstura", 65, 1));

Random rng = new Random();
int defeatedCount = 0;

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30, 8, "sztylet", 0.25, 15),
    new Enemy("Nietoperz", 20, 6, "ugryzienie", 0.35, 10),
    new Enemy("Ork", 65, 14, "topór", 0.30, 30),
    new Enemy("Szkielet", 40, 11, "kość", 0.20, 20),
    new Enemy("Troll", 85, 18, "maczuga", 0.40, 45)
};

while (player.IsAlive() && defeatedCount < enemies.Count)
{
    PrintArenaMenu(player, enemies, defeatedCount);
    Console.Write("Wybierz akcję: ");
    string? input = Console.ReadLine();

    if (!int.TryParse(input, out int action))
    {
        Console.WriteLine("Błąd: wpisz numer akcji (nie tekst).");
        continue;
    }

    switch (action)
    {
        case 1:
            Enemy? target = SelectAliveEnemy(enemies);
            if (target != null)
            {
                bool wonFight = FightTurnLoop(player, target, enemies, rng, playerDamage: 22);
                if (wonFight)
                {
                    defeatedCount++;
                }
            }
            break;

        case 2:
            ShowInventory(player);
            Console.Write("Wybierz numer przedmiotu (0 = anuluj): ");
            if (!int.TryParse(Console.ReadLine(), out int itemChoice))
            {
                Console.WriteLine("Błąd: podaj poprawny numer przedmiotu.");
                break;
            }
            if (itemChoice != 0)
            {
                player.UseItem(itemChoice - 1);
            }
            break;

        case 3:
            PrintEnemiesReport(enemies);
            break;

        case 4:
            Console.WriteLine("Opuszczasz arenę na własne życzenie.");
            PrintSummary(player, defeatedCount, enemies.Count, "Przerwano");
            return;

        default:
            Console.WriteLine("Błąd: wybierz akcję z zakresu 1-4.");
            break;
    }
}

string outcome = !player.IsAlive() ? "PORAŻKA" : "ZWYCIĘSTWO";
PrintSummary(player, defeatedCount, enemies.Count, outcome);

static void PrintArenaMenu(Player player, List<Enemy> enemies, int defeatedCount)
{
    Console.WriteLine($"\n=== MINI-ARENA | {player.Name}: {player.Health}/{player.MaxHealth} HP | Złoto: {player.Gold} | Pokonani: {defeatedCount}/{enemies.Count} ===");
    Console.WriteLine("1. Walcz z wybranym przeciwnikiem");
    Console.WriteLine("2. Użyj przedmiotu leczniczego");
    Console.WriteLine("3. Raport przeciwników");
    Console.WriteLine("4. Wyjdź z areny");
}

static Enemy? SelectAliveEnemy(List<Enemy> enemies)
{
    Console.WriteLine("--- Lista przeciwników ---");
    for (int i = 0; i < enemies.Count; i++)
    {
        Enemy e = enemies[i];
        string status = e.HasFled ? "UCIEKŁ" : (e.IsAlive() ? $"{e.Health} HP" : "POKONANY");
        Console.WriteLine($"{i + 1}. {e.Name} ({status}, dmg: {e.Damage}, złoto: {e.GoldReward})");
    }

    Console.Write("Podaj numer przeciwnika: ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Odrzucono: podaj numer, nie tekst.");
        return null;
    }

    if (choice < 1 || choice > enemies.Count)
    {
        Console.WriteLine($"Odrzucono: numer musi być między 1 a {enemies.Count}.");
        return null;
    }

    Enemy chosen = enemies[choice - 1];
    if (!chosen.IsAlive())
    {
        Console.WriteLine($"Odrzucono: {chosen.Name} jest już nieaktywny.");
        return null;
    }

    return chosen;
}

static bool FightTurnLoop(Player player, Enemy enemy, List<Enemy> enemies, Random rng, int playerDamage)
{
    int turn = 1;

    while (player.IsAlive() && enemy.IsAlive())
    {
        Console.WriteLine($"\n[Tura {turn}] {player.Name}: {player.Health}/{player.MaxHealth} HP | {enemy.Name}: {enemy.Health} HP");

        enemy.TakeDamage(playerDamage);
        Console.WriteLine($"{player.Name} zadaje {playerDamage} obrażeń ({enemy.Name} ma {enemy.Health} HP).");

        if (!enemy.IsAlive())
        {
            player.Gold += enemy.GoldReward;
            player.getExp(35);
            Console.WriteLine($"Pokonano {enemy.Name}! +{enemy.GoldReward} złota.");
            return true;
        }

        double roll = rng.NextDouble();
        if (enemy.Health <= 20 && roll < enemy.DefenseOrFleeChance * 0.5)
        {
            enemy.Flee();
            enemies.Remove(enemy);
            Console.WriteLine($"{enemy.Name} ucieka z areny!");
            return false;
        }

        if (roll < enemy.DefenseOrFleeChance)
        {
            enemy.StartDefense();
            Console.WriteLine($"{enemy.Name} przyjmuje postawę obronną.");
        }
        else
        {
            player.TakeDamage(enemy.Damage);
            Console.WriteLine($"{enemy.Name} atakuje ({enemy.AttackType}) za {enemy.Damage} obrażeń.");
        }

        turn++;
    }

    return false;
}

static void ShowInventory(Player player)
{
    if (player.Inventory.Count == 0)
    {
        Console.WriteLine("Ekwipunek jest pusty.");
        return;
    }

    for (int i = 0; i < player.Inventory.Count; i++)
    {
        Item item = player.Inventory[i];
        Console.WriteLine($"{i + 1}. {item.Name} (+{item.HealAmount} HP) x{item.Quantity}");
    }
}

static void PrintEnemiesReport(List<Enemy> enemies)
{
    int aliveSum = 0;
    int defeated = 0;
    Enemy? strongest = null;

    foreach (Enemy e in enemies)
    {
        if (e.IsAlive())
        {
            aliveSum += e.Health;
            if (strongest == null || e.Health > strongest.Health)
            {
                strongest = e;
            }
        }
        else if (!e.HasFled)
        {
            defeated++;
        }
    }

    Console.WriteLine($"Żywi: {enemies.Count(e => e.IsAlive())} | Suma HP żywych: {aliveSum} | Pokonani: {defeated}");
    if (strongest != null)
    {
        Console.WriteLine($"Najsilniejszy żywy: {strongest.Name} ({strongest.Health} HP)");
    }
}

static void PrintSummary(Player player, int defeatedCount, int totalEnemies, string outcome)
{
    Console.WriteLine("\n=== PODSUMOWANIE ARENY ===");
    Console.WriteLine($"Wynik: {outcome}");
    Console.WriteLine($"HP: {player.Health}/{player.MaxHealth}");
    Console.WriteLine($"Złoto: {player.Gold}");
    Console.WriteLine($"Liczba pokonanych przeciwników: {defeatedCount}/{totalEnemies}");
}