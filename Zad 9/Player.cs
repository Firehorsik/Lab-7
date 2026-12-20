public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; }
    public int Experience { get; set; }
    public List<Item> Inventory { get; } = new List<Item>();

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth > 0 ? maxHealth : 1;
        Health = MaxHealth;
        Gold = gold >= 0 ? gold : 0;
        Level = 1;
    }

    // Decyzja projektowa: UseItem należy do Player, bo to gracz decyduje, czy może przyjąć
    // leczenie (IsAlive, Health < MaxHealth) i spina to z Item.UseOne() oraz Heal().
    public bool UseItem(int index)
    {
        if (index < 0 || index >= Inventory.Count)
        {
            Console.WriteLine("Odrzucono: niepoprawny numer przedmiotu.");
            return false;
        }

        Item item = Inventory[index];
        if (item.Quantity <= 0)
        {
            Console.WriteLine($"Odrzucono: brak sztuk przedmiotu {item.Name}.");
            return false;
        }

        if (!IsAlive() || Health >= MaxHealth)
        {
            Console.WriteLine($"Odrzucono: {Name} nie może teraz przyjąć leczenia.");
            return false;
        }

        if (!item.UseOne())
        {
            return false;
        }

        int before = Health;
        Heal(item.HealAmount);
        Console.WriteLine($"Użyto {item.Name}: HP {before} -> {Health}/{MaxHealth} (zostało: {item.Quantity}).");
        return true;
    }

    public void AddItem(Item item)
    {
        if (item == null || item.Quantity <= 0)
        {
            return;
        }

        Item? existing = Inventory.Find(i => i.Name == item.Name && i.HealAmount == item.HealAmount);
        if (existing != null)
        {
            existing.AddQuantity(item.Quantity);
        }
        else
        {
            Inventory.Add(item);
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive() && damage >= 0)
        {
            Health -= damage;
        }

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (IsAlive() && amount >= 0)
        {
            Health += amount;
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

    public int getExp(int amount)
    {
        if (amount >= 0)
        {
            Experience += amount;
        }

        while (Experience >= 100)
        {
            Experience -= 100;
            Level++;
            MaxHealth += 22;
            Health = MaxHealth;
        }

        return Experience;
    }
}