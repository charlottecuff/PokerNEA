using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class TestHarness
	{

		static public bool TestRankings()
		{
			List<Card> highCard = new List<Card>();
			highCard.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			highCard.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Two));
			highCard.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Three));
			highCard.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ten));
			highCard.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(highCard) != HandRankings.HandRanks.HighCard)
				return false;
			List<Card> pair = new List<Card>();
			pair.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			pair.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ace));
			pair.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			pair.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Eight));
			pair.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(pair) != HandRankings.HandRanks.Pair)
				return false;
			List<Card> twoPairs = new List<Card>();
			twoPairs.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			twoPairs.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ace));
			twoPairs.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			twoPairs.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ten));
			twoPairs.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(twoPairs) != HandRankings.HandRanks.TwoPairs)
				return false;
			List<Card> threeOfAKind = new List<Card>();
			threeOfAKind.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			threeOfAKind.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ace));
			threeOfAKind.Add(new Card(Card.CardSuit.Diamonds, Card.CardValue.Ace));
			threeOfAKind.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ten));
			threeOfAKind.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(threeOfAKind) != HandRankings.HandRanks.ThreeOfAKind)
				return false;
			List<Card> straight = new List<Card>();
			straight.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			straight.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Queen));
			straight.Add(new Card(Card.CardSuit.Diamonds, Card.CardValue.King));
			straight.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ten));
			straight.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(straight) != HandRankings.HandRanks.Straight)
				return false;
			List<Card> flush = new List<Card>();
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Five));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Two));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Jack));
			if (HandRankings.FindRank(flush) != HandRankings.HandRanks.Flush)
				return false;
			List<Card> fullHouse = new List<Card>();
			fullHouse.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			fullHouse.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ace));
			fullHouse.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			fullHouse.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ten));
			fullHouse.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ten));
			if (HandRankings.FindRank(fullHouse) != HandRankings.HandRanks.FullHouse)
				return false;
			List<Card> fourOfAKind = new List<Card>();
			fourOfAKind.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			fourOfAKind.Add(new Card(Card.CardSuit.Clubs, Card.CardValue.Ace));
			fourOfAKind.Add(new Card(Card.CardSuit.Diamonds, Card.CardValue.Ace));
			fourOfAKind.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Ace));
			fourOfAKind.Add(new Card(Card.CardSuit.Spades, Card.CardValue.Jack));
			if (HandRankings.FindRank(fourOfAKind) != HandRankings.HandRanks.FourOfAKind)
				return false;
			List<Card> straightFlush = new List<Card>();
			straightFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Two));
			straightFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Three));
			straightFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Four));
			straightFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Five));
			straightFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Six));
			if (HandRankings.FindRank(straightFlush) != HandRankings.HandRanks.StraightFlush)
				return false;
			List<Card> royalFlush = new List<Card>();
			royalFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			royalFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Queen));
			royalFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.King));
			royalFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			royalFlush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Jack));
			if (HandRankings.FindRank(royalFlush) != HandRankings.HandRanks.RoyalFlush)
				return false;

			return true;
		}
	}
}
