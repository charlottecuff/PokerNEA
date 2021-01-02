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
			List<Card> flush = new List<Card>();
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ace));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Ten));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Five));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Seven));
			flush.Add(new Card(Card.CardSuit.Hearts, Card.CardValue.Two));
			if (HandRankings.FindRank(flush) != HandRankings.HandRanks.Flush)
				return false;

			if (HandRankings.FindRank(twoPairs) != HandRankings.HandRanks.TwoPairs)
				return false;
			return true;
		}
	}
}
