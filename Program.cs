Character p1 = new warrior();
Character p2 = new mage();
p1.attack();
p2.attack();
class Character
{
    public virtual void attack() { Console.WriteLine("character attack"); }

}
class warrior : Character
{
    public override void attack() { Console.WriteLine("warrior attack with sword"); }

}
class mage : Character, IFlyable
{
    public override void attack() { Console.WriteLine("mage attack with magic"); }
    public void fly() { Console.WriteLine("I can Fly!!!!!!"); }

}
interface IFlyable { void fly(); }
