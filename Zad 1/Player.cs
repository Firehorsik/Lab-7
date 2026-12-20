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
        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        Health += amount;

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
