public class Wizard : Characters 
{


    public Wizard(string name, int hp, string type) : base(name, hp, type) {}
    private int mana { get; set; }

    public void magicSpell()
    {
        Console.WriteLine($"{name} lance un sortilege");
    }

}