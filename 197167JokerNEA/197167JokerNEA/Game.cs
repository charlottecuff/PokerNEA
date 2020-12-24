using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class Game
	{
		private List<Player> players = new List<Player>();
		Deck deck = new Deck();


		public void PlayGame()
		{
			deck.Shuffle();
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
			players.Add(player);
		}

		private void OpeningDeal()
		{
			// TODO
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

		

	}
}
