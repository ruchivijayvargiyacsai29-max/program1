// code1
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


// code2
int[] prices = {38, 45, 876, 54};
Array.Sort(prices);
Array.Reverse(prices);

foreach (int price in prices)
{
    Console.Write($"{prices},");

    
}

var cities = new List<string> { "jaipur", "delhi", "mumbai" };
Console.WriteLine($"totalcities{cities.Count}");
foreach(string city in cities)
{
    Console.WriteLine($"-{city}");}
cities.Add("surat");
cities.Remove("delhi");
foreach (string city in cities)
{
    Console.WriteLine($"-{city}");
}

var StudentScore = new Dictionary<string, int>
{
    {"aarav",88},
    {"pinky",84} };
foreach(var entry in StudentScore)
{
    Console.WriteLine($"{entry.Key}:{entry.Value}");
}

}

