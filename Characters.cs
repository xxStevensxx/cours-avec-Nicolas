public abstract class Characters
{

    protected string name { get; set;}
    protected int hp { get; set; }
    protected string type { get; set; }

        
    //constructeur par defaut
    //public Characters() {}

    //constructeur perso
    public Characters(string name, int hp, string type) {

        this.name = name;
        this.hp = hp;
        this.type = type;
    }


    public void description()
    {
        Console.WriteLine($"Nom: {name}, Hp: {hp}, type: {type}");
    }

    
}