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

    internal class Card
    {
        public Rank Rank;
        public Suit Suit;

        public Card()
        {
            Random r = new Random();
            int randomInt = r.Next(0, 13);
            Rank = (Rank)randomInt;
            randomInt = r.Next(0, 4);
            Suit = (Suit)randomInt;
        }
        public Card(Rank rank, Suit suit)
        {
            Rank = rank;
            Suit = suit;
        }
        public override string ToString()
        {
            return Rank + " of " + Suit;
        }
        public string GetFileName()
        {
            string filename = "card_";
            switch (Rank)
            {
                case Rank.Ace:
                    filename += "A";
                    break;
                case Rank.Two:
                    filename += "2";
                    break;
                case Rank.Three:
                    filename += "3";
                    break;
                case Rank.Four:
                    filename += "4";
                    break;
                case Rank.Five:
                    filename += "5";
                    break;
                case Rank.Six:
                    filename += "6";
                    break;
                case Rank.Seven:
                    filename += "7";
                    break;
                case Rank.Eight:
                    filename += "8";
                    break;
                case Rank.Nine:
                    filename += "9";
                    break;
                case Rank.Ten:
                    filename += "10";
                    break;
                case Rank.Jack:
                    filename += "jack";
                    break;
                case Rank.Queen:
                    filename += "queen";
                    break;
                case Rank.King:
                    filename += "king";
                    break;
            }

            filename += "_";
            switch (Suit)
            {
                case Suit.Hearts:
                    filename += "hearts";
                    break;
                case Suit.Diamonds:
                    filename += "diamonds";
                    break;
                case Suit.Clubs:
                    filename += "clubs";
                    break;
                case Suit.Spades:
                    filename += "spades";
                    break;
            }

            filename += ".png";
            return filename;
        }
    }
}
