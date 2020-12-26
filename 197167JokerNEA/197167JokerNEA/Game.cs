using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class Game
	{
		
		Deck deck = new Deck();
		Table table = new Table();
		
		public const int SMALLBLIND = 1;
		public const int BLIND = 2;

		public void PlayGame()
		{
			deck.Shuffle();
			SmallBlind();
			Blind();
			OpeningDeal();
			RoundOfBets(1);
			TheFlop();
			RoundOfBets(2);
			TheTurn();
			RoundOfBets(3);
			TheRiver();
		}
		public void AddPlayer(Player player)
		{
			table.AddPlayer(player);
		}

		public void Blind()
		{
			int playerCount = 0;	
			for (int i = 0; i < table.NumSeats(); i++)
			{
				int seatIndex = (i + table.DealerOffset) % table.NumSeats();//makes sure seatIndex loops round to beginning
				if (!table.GetSeat(seatIndex).IsEmpty())
				{
					if(playerCount ==1)
					{
						table.Pot += table.GetSeat(seatIndex).GetPlayer().TakeBlind();
						return;
					}
					playerCount++;
				}
			}
		}

		public void SmallBlind()
		{
			for (int i = 0; i < table.NumSeats(); i++)
			{
				int seatIndex = (i + table.DealerOffset) % table.NumSeats();//makes sure seatIndex loops round to beginning
				if (!table.GetSeat(seatIndex).IsEmpty())
				{
					table.Pot +=table.GetSeat(seatIndex).GetPlayer().TakeSmallBlind();
					return;
				}
			}
		}

		private void OpeningDeal()
		{
			deck.Cut();

			for(int i=0;i<table.NumSeats();i++)
			{
				int seatIndex = (i + table.DealerOffset)%table.NumSeats();//makes sure seatIndex loops round to beginning
				if(!table.GetSeat(seatIndex).IsEmpty())
				{
					table.GetSeat(seatIndex).GetPlayer().DealCard(deck.DealCard());
					table.GetSeat(seatIndex).GetPlayer().DealCard(deck.DealCard());
				}
			}
		}

		private void RoundOfBets(int round)
		{
			// TODO 
		}

		private void TheFlop()
		{
			// TODO
		}

		private void TheTurn()
		{
			// TODO
		}

		private void TheRiver()
		{
			// TODO
		}

		public string WriteGame()
		{
			string result = "";
			result += table.WriteTable();
			result += "\ndeck:\n";
			result += deck.WriteDeck();
			return result;
		}

	}
}
