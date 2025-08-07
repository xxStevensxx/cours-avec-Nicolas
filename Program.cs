// See https://aka.ms/new-console-template for more information


class Program
{
     static void Main()
    {

        Wizard Gandalf = new Wizard("Gandalf", 80, "Wizard");
        Warriors Kratos = new Warriors("Kratos", 150, "Warrior");
        Archer GreenArrow = new Archer("Green-Arrow", 100, "Archer");

        List<Characters> listCharacters = new List<Characters>();


        listCharacters.Add(Gandalf);
        listCharacters.Add(Kratos);
        listCharacters.Add(GreenArrow);

        foreach (var chara in listCharacters)
        {
            chara.description();
        }


    }
}