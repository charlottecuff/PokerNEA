using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class Game
	{

		public Dealer dealer = null;	
		public Table table = new Table();
		
		public const int SMALLBLIND = 1;
		public const int BLIND = 2;

		public Game()
		{
			dealer = new Dealer(this);
			Debug.WriteLine("Game Constructor called");
		}

		public void PlayGame()
		{
			dealer.Shuffle();
			dealer.SmallBlind();
			dealer.Blind();
			dealer.OpeningDeal();
			dealer.RoundOfBets(1,BLIND);
			dealer.TheFlop();
			dealer.RoundOfBets(2,0);
			dealer.TheTurn();
			dealer.RoundOfBets(3,0);
			dealer.TheRiver();
			dealer.RoundOfBets(4,0);

		}
		public void AddPlayer(Player player)
		{
			table.AddPlayer(player);
		}



		public string WriteGame()
		{
			string result = "";
			result += table.WriteTable();

			result += table.WriteBestHands();
			result += "\ndeck:\n";

			result += dealer.deck.WriteDeck();
			return result;
		}

		public int PlayersInGame()
		{
			int playersActive = 0;
			for(int i = 0; i < table.NumSeats(); i++)
			{
				if(table.GetSeat(i).ActivePlayer())
				{
					playersActive++;
				}
			}
			return playersActive;
		}
	}
}
