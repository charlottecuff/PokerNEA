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
		private CardSuit suit ;
		private CardValue value;

		static public List<Card> SortByValue(List<Card> cards)
		{
			cards.Sort();
			return cards;
		}
		
		static public List<Card> SortBySuit(List<Card> cards)
		{
			cards.Sort((x, y) => x.suit.CompareTo(y.suit));
			return cards;
		}

		public Card (CardSuit suit, CardValue value)
		{
			this.value = value;
			this.suit = suit;
		}

	

		public CardValue GetValue()
		{
			return value;
		}

		

		public CardSuit GetSuit()
		{
			return suit;
		}

		public string FullName()
		{
			string fullname;
			return fullname = $"{this.value} of {this.suit}";
		}

		public string ImageName()
		{
			return FullName() + ".png";
		}

		public int CompareTo(Card other)
		{
			return other.value.CompareTo(this.value);
		}
	}
}
