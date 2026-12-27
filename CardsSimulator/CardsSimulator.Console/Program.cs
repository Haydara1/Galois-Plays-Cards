using CardsSimulator.Logic.Simulator;

class Program
{
    static void Main(string[] args)
    {
        Deck deck = new Deck(20);
        
        deck.UpperCut(10);

        Console.WriteLine(deck.ToString());

    }
}
