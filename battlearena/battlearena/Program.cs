

//character hero1 = new character();
//hero1.name = "arjun";
//character hero2 = new character();
//hero2.name = "maya";
//Console.WriteLine($"{hero1.name}-hp:{hero1.health}");
//Console.WriteLine($"{hero2.name}-hp:{hero2.health}");

//character hero1 = new character("arjun");
//Console.WriteLine($"{hero1.Name}joined! hp:{hero1.health}");

character hero = new character("ruchu");
hero.Takedamage(20);
Console.WriteLine(hero.health);