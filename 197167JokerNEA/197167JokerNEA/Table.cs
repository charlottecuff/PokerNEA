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
		public List<Card> CommuntityCards { get; set; } = new List<Card>();
		public int DealerOffset { get; set; } = 0;
		//public AccountPlayer AccountPlayer { get; set; }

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
					result += seat.Player.WritePlayer();
				}
			}
			result += "Community Cards\n";
			foreach(var card in CommuntityCards)
			{
				result += "\t"+card.FullName()+"\n";
			}
			
			result += $"\npot = {CalcPot()}\n";
			 return result;
		}

		public void DealCommunityCards(Card card)
		{
			CommuntityCards.Add(card);
		}

		public List<Card> GetPlayerHand(int accountID)
		{
			List<Card> playerHand = new List<Card>();
			for(int i=0;i<Game.Instance.PlayersInGame();i++)
			{
				Player player = Game.Instance.GetPlayer(i);
				int ID = player.PlayerID;
				if (player!=null && accountID == player.PlayerID)
				{
					playerHand = Game.Instance.GetPlayer(i).cards;
					break;
				}
			}
			return playerHand;
			
		}

		public int CalcPot()
		{
			int pot = 0;
			for(int i=0;i<Game.Instance.table.NumSeats();i++)
			{
				if (Game.Instance.table.GetSeat(i).Player != null)
					pot +=Game.Instance.table.GetSeat(i).Player.Stake;
			}
			return pot;
		}


		public string WriteBestHands()
		{
			string result = "";

			foreach (var seat in seats)
			{
				if (!seat.IsEmpty())
				{
					List<Card> bestHand = HandRankings.FindBestHand(CommuntityCards, seat.Player.cards);
					HandRankings.HandRanks rank = HandRankings.FindRank(bestHand);
					result += seat.Player.Name() + " - Best Hand : " + HandRankings.RankToString(rank) + "\n";
					foreach (var card in bestHand)
					{
						result += "\t" + card.FullName() + "\n";
					}
				}
			}
			result += "Community Cards\n";
			foreach (var card in CommuntityCards)
			{
				result += "\t" + card.FullName() + "\n";
			}

			result += $"\npot = {CalcPot()}\n";
			return result;
		}
	}
}
