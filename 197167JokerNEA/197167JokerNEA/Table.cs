using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class Table
	{

		const int SEATS = 10;
		

		public Seat[] seats { get; set; } = new Seat[SEATS];
		public List<Card> communtityCards { get; set; } = new List<Card>();
		public int Pot { get; set; } = 0;
		public int DealerOffset { get; set; } = 0;

		public Table()
		{
			for(int i = 0; i < SEATS; i++)
			{
				seats[i] = new Seat();
			}
		}

		public Seat GetSeat(int i)
		{
			return seats[i];
		}

		public bool AddPlayer(Player player)
		{
			for(int i=0; i<SEATS;i++)
			{
				if (seats[i].IsEmpty())
				{
					seats[i].AddPlayer(player);
					return true;
				}
				
			}
			return false;
		}

		public int NumSeats()
		{
			return SEATS;	
		}

		public string WriteTable()
		{
			string result = "";
			
			foreach(var seat in seats)
			{
				if(seat.IsEmpty())
				{
					result += "empty seat\n";
				}
				else
				{
					result += seat.GetPlayer().WritePlayer();
				}
			}
			result += "Community Cards\n";
			foreach(var card in communtityCards)
			{
				result += "\t"+card.FullName()+"\n";
			}
			
			result += $"\npot = {Pot}\n";
			return result;
		}

		public void DealCommunityCards(Card card)
		{
			communtityCards.Add(card);
		}

		public string WriteBestHands()
		{
			string result = "";

			foreach (var seat in seats)
			{
				if (!seat.IsEmpty())
				{
					List<Card> bestHand = HandRankings.FindBestHand(communtityCards, seat.GetPlayer().cards);
					HandRankings.HandRanks rank = HandRankings.FindRank(bestHand);
					result += seat.GetPlayer().Name() + " - Best Hand : " + HandRankings.RankToString(rank) + "\n";
					foreach (var card in bestHand)
					{
						result += "\t" + card.FullName() + "\n";
					}
				}
			}
			result += "Community Cards\n";
			foreach (var card in communtityCards)
			{
				result += "\t" + card.FullName() + "\n";
			}

			result += $"\npot = {Pot}\n";
			return result;
		}
	}
}
