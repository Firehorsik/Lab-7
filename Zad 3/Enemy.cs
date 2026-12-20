public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
    }

    public void TakeDamage(int damage)
    {
        if(IsAlive() && damage >= 0)
        {
        Health -= damage;
        Console.WriteLine($"The enemy got hit for {damage} damage");
        }
        else
        {
            Console.WriteLine("The enemy can't get hit!");
        }

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
