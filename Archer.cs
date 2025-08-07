public class Archer : Characters
{
    public Archer(string name, int hp, string type) : base( name, hp, type) { }
    private int arrows { get; set;}

    public void shoot()
    {
        Console.WriteLine($"{name} vise sa cible et tire à l'arc");
    }
}