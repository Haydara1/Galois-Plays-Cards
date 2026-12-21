using CardsSimulator.Logic.Simulator;

class Program
{
    static void Main(string[] args)
    {
        Deck deck = new Deck(52);

        for(int i = 0; i <= 7; i++)
            deck.FaroShuffle();
        
        Console.WriteLine(deck.ToString());
    }
}
