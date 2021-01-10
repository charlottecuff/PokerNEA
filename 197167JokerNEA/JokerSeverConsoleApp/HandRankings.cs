using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class HandRankings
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
				return HandRanks.StrightFlush;
			if (IsFourOfAKind(cards))
				return HandRanks.FourOfAKind;
			if (IsFullHouse(cards))
				return HandRanks.FullHouse;
			if (IsFlush(cards))
				return HandRanks.Flush;
			if (IsStright(cards))
				return HandRanks.Straight;
			if (IsThreeOfAKind(cards))
				return HandRanks.ThreeOfAKind;
			if (IsTwoPairs(cards))
				return HandRanks.TwoPairs;
			if (IsPair(cards))
				return HandRanks.Pair;
			return HandRanks.HighCard;
		}

		static public string RankToString(HandRanks rank)
		{
			string handRank = "";
			switch(rank)
			{
				case HandRanks.RoyalFlush:
					return "Royal Flush";
				case HandRanks.StrightFlush:
					return "Stright Flush";
				case HandRanks.FourOfAKind:
					return "Four of a kind";
				case HandRanks.FullHouse:
					return "Full House";
				case HandRanks.Flush:
					return "Flush";
				case HandRanks.Straight:
					return "Straight";
				case HandRanks.ThreeOfAKind:
					return "Three of a Kind";
				case HandRanks.TwoPairs:
					return "Two Pairs";
				case HandRanks.Pair:
					return "Pair";
				case HandRanks.HighCard:
					return "High Card";
				default:
					return "error";

			}
		}

		static public List<Card> FindBestHand(List<Card> communityCards,List<Card> playerCards)
		{
			HandRanks bestRank = FindRank(communityCards);
			List<Card> bestHand = new List<Card>(communityCards);
			
			for(int i=0; i <communityCards.Count();i++)
			{
				List<Card> checkHand = new List<Card>(communityCards);
				checkHand.RemoveAt(i);
				checkHand.Add(playerCards[0]);
				HandRanks checkRank = FindRank(checkHand);

				if (checkRank > bestRank )
				{
					bestRank = checkRank;
					bestHand = checkHand;
				}
			}

			for (int i = 0; i < communityCards.Count(); i++)
			{
				List<Card> checkHand = new List<Card>(communityCards);
				checkHand.RemoveAt(i);
				checkHand.Add(playerCards[1]);
				HandRanks checkRank = FindRank(checkHand);

				if (checkRank > bestRank)
				{
					bestRank = checkRank;
					bestHand = checkHand;
				}
			}

			for (int i = 0; i < communityCards.Count(); i++)
			{
				for (int j = i+1; j < communityCards.Count(); j++)
				{
					List<Card> checkHand = new List<Card>(communityCards);
					checkHand.RemoveAt(j);
					checkHand.RemoveAt(i);
					checkHand.Add(playerCards[0]);
					checkHand.Add(playerCards[1]);
					HandRanks checkRank = FindRank(checkHand);

					if (checkRank > bestRank)
					{
						bestRank = checkRank;
						bestHand = checkHand;
					}
				}
			}
			return bestHand;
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
			cards.Sort();
			int differenrtCardsCount = 0;
			for (int i = 1; i < cards.Count; i++)
			{
				if (cards[i].GetValue() != cards[i - 1].GetValue())
				{
					if (differenrtCardsCount == 0)
						differenrtCardsCount = 2;
					else
						differenrtCardsCount++;
				}		
				else
				{
					if (differenrtCardsCount == 0)
						differenrtCardsCount = 1;
				}
				
			}
			if (differenrtCardsCount == 3)
				return true;
			return false;
		}

		private static bool IsThreeOfAKind(List<Card> cards)
		{
			cards.Sort();
			int foundCount = 1;
			for (int i = 1; i < cards.Count; i++)
			{
				if (cards[i].GetValue() == cards[i - 1].GetValue())
				{
					foundCount++;
					if (foundCount == 3)
						return true;
				}
				else
				{
					foundCount = 1;
				}
			}
			
			return false;
		}

		private static bool IsStright(List<Card> cards)
		{
			cards.Sort();
			for (int i = 1; i < cards.Count; i++)
			{
				if(cards[i].GetValue() +1!= cards[i-1].GetValue())
				{
					return false;
				}
			}
			return true;
		}

		private static bool IsFlush(List<Card> cards)
		{
			cards = Card.SortBySuit(cards);
			for (int i = 1; i < cards.Count; i++)
			{
				if (cards[i].GetSuit()  != cards[i - 1].GetSuit())
				{
					return false;
				}
			}
			return false;
		}

		private static bool IsFullHouse(List<Card> cards)
		{
			cards.Sort();
			int foundCount = 0;
			int differenrtCardsCount = 1;
			for (int i = 1; i < cards.Count; i++)
			{
				if (cards[i].GetValue() == cards[i - 1].GetValue())
				{
					
						foundCount++;

				}
				else if(foundCount==1)
				{
					return false;
				}
				else
				{
					differenrtCardsCount++;
				}
			}
			if (differenrtCardsCount==2)
				return true;
			return false;
		}

		private static bool IsFourOfAKind(List<Card> cards)
		{
			cards.Sort();
			int foundCount = 0;
			int differentCardCount =1;
			for (int i = 1; i < cards.Count; i++)
			{
				if(cards[i].GetValue()  == cards[i - 1].GetValue())
				{
					if (foundCount == 0)
						foundCount = 2;
					else
						foundCount++;
					if (foundCount < 2)
						return false;
					differentCardCount++;
					if (differentCardCount == 2)
						return true;
				}
				else
				{
					differentCardCount = 1;
				}
				
			}
			
			return false;
		}

		private static bool IsStraightFlush(List<Card> cards)
		{
			//TODO isstraightflush
			return false;
		}

		private static bool IsRoyalFlush(List<Card> cards)
		{
			//TODO
			return false;
		}

	}
}
