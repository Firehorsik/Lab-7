public class Item
{
    public string Name { get; }
    public int HealAmount { get; }
    public int Quantity { get; private set; }

    public Item(string name, int healAmount, int quantity)
    {
        Name = name;
        HealAmount = healAmount >= 0 ? healAmount : 0;
        Quantity = quantity >= 0 ? quantity : 0;
    }

    // Decyzja projektowa: Quantity ma private set i metodę UseOne(), aby tylko sam przedmiot
    // pilnował, czy ma jeszcze sztuki do zużycia (brak ujemnych stanów).
    public bool UseOne()
    {
        if (Quantity <= 0)
        {
            return false;
        }

        Quantity--;
        return true;
    }

    public void AddQuantity(int amount)
    {
        if (amount > 0)
        {
            Quantity += amount;
        }
    }
}