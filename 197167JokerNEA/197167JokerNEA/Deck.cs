using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class Deck
	{
		private List<Card> deck = new List<Card> { };
		private Random rnd = new Random();

		public void CreateDeck()
		{
			deck.Clear();
			//found a short cut from stackoverflow 
			foreach(Card.CardSuit suit in Enum.GetValues(typeof(Card.CardSuit)))
			{
				foreach (Card.CardValue value in Enum.GetValues(typeof(Card.CardValue)))
				{
					deck.Add(new Card(suit,value));
				}
			}
		}

		public Deck()
		{
			CreateDeck();
		}

		public void Shuffle()
		{
			List<Card> shuffledCards = new List<Card>();
			while(deck.Count()>0)
			{
				int index = rnd.Next(0, deck.Count() - 1);
				shuffledCards.Add(deck[index]);
				deck.RemoveAt(index);
			}
			deck = shuffledCards;
			FileLogger.Instance.Log(shuffledCards.ToString());
		}

		public string WriteDeck()
		{
			string result = null;
			foreach(var card in deck)
			{
				 result += card.FullName() + "\n";
			}
			return result;
		}

		public void Cut()
		{
			int cutPoint = deck.Count() / 2 - 5 + rnd.Next(0, 10);
			List<Card> cutCards = new List<Card>();
			for(int i =cutPoint; i<deck.Count(); i++)
			{
				cutCards.Add(deck[i]);
			}
			for (int i = 0; i < cutPoint; i++)
			{
				cutCards.Add(deck[i]);
			}
			deck = cutCards;
		}

		public void Burn()
		{
			deck.RemoveAt(deck.Count() - 1);
		}

		public Card DealCard()
		{
			Card card = deck[deck.Count() - 1];
			deck.RemoveAt(deck.Count() - 1);
			return card;
		}



	}
}
