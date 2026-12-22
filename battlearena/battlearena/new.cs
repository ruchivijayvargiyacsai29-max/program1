class warrior : character
{
    public warrior(string name) : base(name) { }
    public void heavyslash()
    {
        Console.WriteLine($"{Name}uses heavy slash");
    }
}