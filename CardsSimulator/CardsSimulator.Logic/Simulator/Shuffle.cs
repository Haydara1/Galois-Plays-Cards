namespace CardsSimulator.Logic.Simulator;

public abstract class Shuffle
{
    /// <summary>
    /// Deck attribute
    /// </summary>
    protected List<int> Deck;

    /// <summary>
    /// Constructor
    /// </summary>
    protected Shuffle()
    {
        Deck = new List<int>();
    }
    
    #region Cuts

    /// <summary>
    /// Perform an upper cut with a defined number
    /// </summary>
    /// <param name="k"></param>
    public void UpperCut(int k)
    {
        // Makes sure that the cut size is less than the number of cards.
         k %= Deck.Count;
         
         List<int> pack1 = Deck.Take(k).ToList();
         List<int> pack2 = Deck.Skip(k).ToList();
         
    
         // Merge the two packs in reverse order.
         Deck.Clear();
         Deck.AddRange(pack2);
         Deck.AddRange(pack1);
    }
    
    /// <summary>
    /// Perform a lower cut with a defined number
    /// </summary>
    /// <param name="k"></param>
    public void LowerCut(int k)
        => UpperCut(Deck.Count - k);


    /// <summary>
    /// Perform an upper cut with a random number
    /// </summary>
    public void RandomUpperCut()
    {
        // Get a random number
        Random r = new Random();
        int k = r.Next(0, Deck.Count);
        
        UpperCut(k);
    }

    /// <summary>
    /// Perform a lower cut with a random number
    /// </summary>
    public void RandomLowerCut()
    {
        // Get a random number
        Random r = new Random();
        int k = r.Next(0, Deck.Count);
        
        LowerCut(k);
    }
    
    #endregion
    
    
    #region Shuffles


    /// <summary>
    /// Perform a riffle shuffle.
    /// </summary>
    public void RiffleShuffle()
    {
        Random r = new Random();
        int k = (r.Next(Deck.Count) + r.Next(Deck.Count)) / 2; // More likely at the middle.
        
        // Divide the deck into two packs:
        List<int> pack1 = Deck.Take(k).ToList();
        List<int> pack2 = Deck.Skip(k).ToList();

        Deck.Clear();

        List<int>[] packs = { pack1, pack2 };
        
        while (pack1.Count > 0 || pack2.Count > 0)
        {
            List<int> pack = packs[r.Next(0, 2)];

            if (pack.Count == 0) continue;
            
            Deck.Add(pack[0]);
            pack.RemoveAt(0);
        }
    }

    
    /// <summary>
    /// Perform a Faro shuffle.
    /// </summary>
    public void FaroShuffle()
    {
        int deckHalf = Deck.Count / 2;
        
        // Divide the deck into two packs:
        List<int> pack1 = Deck.Take(deckHalf).ToList();
        List<int> pack2 = Deck.Skip(deckHalf).ToList();
        
        Deck.Clear();

        for (int i = 0; i < deckHalf; i++)
        {
            Deck.Add(pack1[i]);
            Deck.Add(pack2[i]);
        }
    }
    
    #endregion
    
    #region Ordering
    
    /// <summary>
    /// Sorts the deck in increasing order
    /// </summary>
    public void Sort()
        => Deck.Sort();
    
    /// <summary>
    /// Reverses the order of the cards
    /// </summary>
    public void ReverseOrder()
        => Deck.Reverse();

    /// <summary>
    /// Reverses the order on the first k-cards
    /// </summary>
    /// <param name="k"></param>
    public void ReverseUpperPack(int k)
    {
        k %= Deck.Count;
        
        List<int> pack1 = Deck.Take(k).Reverse().ToList();
        List<int> pack2 = Deck.Skip(k).ToList();
        
        Deck.Clear();
        
        Deck.AddRange(pack1);
        Deck.AddRange(pack2);
    }
    
    /// <summary>
    /// Reverses the order on the last k-cards
    /// </summary>
    /// <param name="k"></param>
    public void ReverseLowerPack(int k)
    {
        k %= Deck.Count;
        
        List<int> pack1 = Deck.Take(Deck.Count - k).Reverse().ToList();
        List<int> pack2 = Deck.Skip(Deck.Count - k).ToList();
        
        Deck.Clear();
        
        Deck.AddRange(pack1);
        Deck.AddRange(pack2);
    }
    
    #endregion
}