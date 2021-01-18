using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	
	public class Card :IComparable<Card>
	{
		public enum CardSuit { Hearts, Clubs, Diamonds, Spades}
		public enum CardValue { Two, Three, Four,Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King, Ace};

		public CardSuit Suit { get; set; }
		public CardValue Value { get; set; }
		

		static public List<Card> SortByValue(List<Card> cards)
		{
			cards.Sort();
			return cards;
		}
		
		static public List<Card> SortBySuit(List<Card> cards)
		{
			cards.Sort((x, y) => x.Suit.CompareTo(y.Suit));
			return cards;
		}

		public Card (CardSuit suit, CardValue value)
		{
			this.Value = value;
			this.Suit = suit;
		}


		public string FullName()
		{
			string fullname;
			return fullname = $"{this.Value} of {this.Suit}";
		}

		public string ImageName()
		{
			return  $"{this.Value}_of_{this.Suit}" + ".png";
		}

		public int CompareTo(Card other)
		{
			return other.Value.CompareTo(this.Value);
		}
	}
}
