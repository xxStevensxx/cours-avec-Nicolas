public class Warriors : Characters {


    public Warriors(string name, int hp, string type) : base( name, hp, type) {}
    private int endurence { get; set; }

    public void slash() {
        Console.WriteLine($"{name} attaque à l'epée");
    }

}