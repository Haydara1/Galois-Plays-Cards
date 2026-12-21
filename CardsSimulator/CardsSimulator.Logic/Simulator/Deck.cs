using System.Text;

namespace CardsSimulator.Logic.Simulator;

public class Deck : Shuffle
{
    /// <summary>
    /// Main constructor
    /// </summary>
    /// <param name="size"></param>
    public Deck(int size)
    {
        Deck = new List<int>(size);
        
        for(int i = 0; i < size; i++)
        {
            Deck.Add(i);
        }
    }
    
    /// <summary>
    /// Returns the number of cards in the deck.
    /// </summary>
    public int Count => Deck.Count;
    
    /// <summary>
    /// Returns the Deck.
    /// </summary>
    /// <returns></returns>
    public List<int> GetDeck()
    {
        return Deck;
    }


    public override string ToString()
    {
        StringBuilder s = new StringBuilder();
        
        s.Append("Deck: ");
        
        foreach (int item in Deck)
        {
            s.Append(item.ToString() + ", ");
        }
        
        return s.ToString();
    }
}