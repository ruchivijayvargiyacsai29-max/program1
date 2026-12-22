class character
{
    //public string Name;
    //public int health;

    //    public character(string name) 
    //{ Name = name; }
    public int health { get; private set; } = 100;
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        health -= damage;
    }
    }


