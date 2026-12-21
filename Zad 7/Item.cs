using System.ComponentModel;

class Item
{
    public string Name {get; set;}
    public int HealPoints {get; set;}
    public int Quantity {get; set;}
    public int Price {get; set;}

    public Item(string name, int quantity, int healpoints, int price)
    {
        Name = name;
        HealPoints = healpoints;
        Quantity = quantity;
        Price = price;
    }

    public void PotionInc()
    {
        Quantity++;
    }
}