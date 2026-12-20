public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set;}
    public int Gold { get; set; }
    public int Level {get; set;}
    public int Experience {get; set;}

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
        Experience = 0;
        Level = 1;
    }

    public void TakeDamage(int damage)
    {
        if(IsAlive() && damage >= 0)
        {
        Health -= damage;
        Console.WriteLine($"You got hit for {damage} damage");
        }
        else
        {
            Console.WriteLine($"You can't get damage!");
        }

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        if(IsAlive() && amount >= 0)
        {
        Health += amount;
        Console.WriteLine($"You healed yourself for {amount} points");
        }
        else
        {
            Console.WriteLine($"You can't heal!");
        }

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void GetExp(int amount)
    {
        if(amount >= 0)
        {
            Experience += amount;
        }
        while(Experience >= 100)
        {
            Experience -= 100;
            Level++;
            MaxHealth += 22;
            Health = MaxHealth;
        }
    }
}
