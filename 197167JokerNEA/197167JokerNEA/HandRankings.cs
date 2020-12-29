using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class HandRankings
	{
		public enum HandRanks
		{
			HighCard,
			Pair,
			TwoPairs,
			ThreeOfAKind,
			Straight,
			Flush,
			FullHouse,
			FourOfAKind,
			StrightFlush,
			RoyalFlush
		}

		static public HandRanks FindRank(List<Card> cards)
		{
			if (IsRoyalFlush(cards))
				return HandRanks.RoyalFlush;
			if (IsStraightFlush(cards))
				return HandRanks.RoyalFlush;
			if (IsFourOfAKind(cards))
				return HandRanks.RoyalFlush;
			if (IsFullHouse(cards))
				return HandRanks.RoyalFlush;
			if (IsFlush(cards))
				return HandRanks.RoyalFlush;
			if (IsStright(cards))
				return HandRanks.RoyalFlush;
			if (IsThreeOfAKind(cards))
				return HandRanks.RoyalFlush;
			if (IsTwoPairs(cards))
				return HandRanks.RoyalFlush;
			if (IsPair(cards))
				return HandRanks.RoyalFlush;
			return HandRanks.HighCard;
		}

		private static bool IsPair(List<Card> cards)
		{
			for(int i=0;i<cards.Count;i++)
			{
				for(int j = i+1; j < cards.Count; j++)
				{
					if(cards[i].GetValue() == cards[j].GetValue())
					{
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsTwoPairs(List<Card> cards)
		{
			bool foundPair = false;

			
			for (int i = 0; i < cards.Count; i++)
			{
				for (int j = i + 1; j < cards.Count; j++)
				{
					if (cards[i].GetValue() == cards[j].GetValue())
					{
						foundPair = true;
						cards.RemoveAt(j);
						cards.RemoveAt(i);
						break;
					}
					
				}
			}
			if(!foundPair)
				return false;

			for (int i = 0; i < cards.Count; i++)
			{
				for (int j = i + 1; j < cards.Count; j++)
				{
					if (cards[i].GetValue() == cards[j].GetValue())
					{
						return true;
					}

				}
			}
			return false;
		}

		private static bool IsThreeOfAKind(List<Card> cards)
		{
			bool foundPair = false;
			Card.CardValue value = Card.CardValue.Ace;

			for (int i = 0; i < cards.Count; i++)
			{
				for (int j = i + 1; j < cards.Count; j++)
				{
					if (cards[i].GetValue() == cards[j].GetValue())
					{
						foundPair = true;
						value = cards[j].GetValue();
						cards.RemoveAt(j);
						cards.RemoveAt(i);
						break;
					}

				}
			}
			if (!foundPair)
				return false;
			for (int i = 0; i < cards.Count; i++)
			{
				if(cards[i].GetValue()== value)
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsStright(List<Card> cards)
		{
			//TODO
			return false;
		}

		private static bool IsFlush(List<Card> cards)
		{
			//TODO
			return false;
		}

		private static bool IsFullHouse(List<Card> cards)
		{
			//TODO
			return false;
		}

		private static bool IsFourOfAKind(List<Card> cards)
		{
			//TODO
			return false;
		}

		private static bool IsStraightFlush(List<Card> cards)
		{
			//TODO
			return false;
		}

		private static bool IsRoyalFlush(List<Card> cards)
		{
			//TODO
			return false;
		}

	}
}
