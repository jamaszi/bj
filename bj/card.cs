
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bj
{
    enum Suit
    {
        Hearts, Diamonds, Clubs, Spades
    }
    enum Rank
    {
        Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King, Ace
    }

    internal class card
    {
        public Rank Rank;
        public Suit Suit;

        public card()
        {
            Random r = new Random();
            int randomInt = r.Next(0, 13);
            Rank = (Rank)randomInt;
            randomInt = r.Next(0, 4);
            Suit = (Suit)randomInt;
        }
        public card(Rank rank, Suit suit)
        {
            Rank = rank;
            Suit = suit;
        }
        public override string ToString()
        {
            return Rank + " of " + Suit;
        }
    }
}
