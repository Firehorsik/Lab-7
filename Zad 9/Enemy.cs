public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }
    public string AttackType { get; }
    public double DefenseOrFleeChance { get; }
    public int GoldReward { get; }
    public bool IsDefending { get; private set; }
    public bool HasFled { get; private set; }

    public Enemy(
        string name,
        int health,
        int damage,
        string attackType = "wręcz",
        double defenseOrFleeChance = 0.25,
        int goldReward = 15)
    {
        Name = name;
        Health = health >= 0 ? health : 0;
        Damage = damage >= 0 ? damage : 0;
        AttackType = attackType;
        DefenseOrFleeChance = Math.Clamp(defenseOrFleeChance, 0.0, 0.9);
        GoldReward = goldReward >= 0 ? goldReward : 0;
    }

    public bool IsAlive()
    {
        return Health > 0 && !HasFled;
    }

    public void StartDefense()
    {
        if (!IsAlive())
        {
            return;
        }

        IsDefending = true;
    }

    public void Flee()
    {
        if (!IsAlive())
        {
            return;
        }

        IsDefending = false;
        HasFled = true;
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive() || damage < 0)
        {
            return;
        }

        int effectiveDamage = IsDefending ? damage / 2 : damage;
        IsDefending = false;

        Health -= effectiveDamage;
        if (Health < 0)
        {
            Health = 0;
        }
    }
}