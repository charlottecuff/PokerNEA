using System;
using System.Collections.Generic;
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
		}

		public void PlayGame()
		{
			dealer.Shuffle();
			dealer.SmallBlind();
			dealer.Blind();
			dealer.OpeningDeal();
			dealer.RoundOfBets(1);
			dealer.TheFlop();
			dealer.RoundOfBets(2);
			dealer.TheTurn();
			dealer.RoundOfBets(3);
			dealer.TheRiver();
		}
		public void AddPlayer(Player player)
		{
			table.AddPlayer(player);
		}



		public string WriteGame()
		{
			string result = "";
			result += table.WriteTable();
			result += "\ndeck:\n";
			result += dealer.deck.WriteDeck();
			return result;
		}

	}
}
