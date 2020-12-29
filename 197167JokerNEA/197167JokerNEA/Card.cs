using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	
	public class Card
	{
		public enum CardSuit { Spades, Clubs, Hearts, Diamonds }
		public enum CardValue { Ace, Two, Three, Four,Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King };
		private CardSuit suit ;
		private CardValue value;

		public Card(CardSuit suit, CardValue value)
		{
			this.value = value;
			this.suit = suit;
		}

		public string FullName()
		{
			string fullname;
			return fullname = $"{this.value} of {this.suit}";
		}

		public CardValue GetValue()
		{
			return value;
		}

		public CardSuit GetSuit()
		{
			return suit;
		}

		public string ImageName()
		{
			return FullName() + ".png";
		}


	}
}
