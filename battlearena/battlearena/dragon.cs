using System.Xml.Linq;

class dragon : character, IFlyable
{
    public dragon(string name) : base(name) { }
    public override void attack()
    {
        Console.WriteLine($"{name}breathes fire");

    }
    public void fly()
    {
        Console.WriteLine($"{name}takes fly");

    }
}
