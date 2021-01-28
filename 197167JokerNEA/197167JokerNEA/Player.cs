
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class Player
	{
		public List<Card> cards { get; set; } = new List<Card>();
		public string name { get; set; } = null;

		public int PlayerID { get; set; } 

		public bool folded { get; set; } = false;
		public int Stack { get; set; } = 100;
		public int Stake { get; set; } = 0;

		public Player(string name)
		{
			this.name = name;
		}
		public string Name()
		{
			return name;
		}
		public void DealCard(Card card)
		{
			cards.Add(card);
		}

		public int TakeBlind()
		{
			Stack = Stack - Game.BLIND;
			return Game.BLIND;
		}

		public bool Folded()
		{
			return folded;
		}

		public int TakeSmallBlind()
		{
			Stack = Stack - Game.SMALLBLIND;
			return Game.SMALLBLIND;
		}


		public string WritePlayer()
		{
			string result = name + "\n";
			result += $"\tSTACK= {Stack}\n";
			foreach (var card in cards)
				result += "\t" + card.FullName() + "\n";

			return result;
			
		}

		public int AskForBet()
		{
			Thread.Sleep(2000);
			var rnd = new Random();
			int decision = rnd.Next(0, 100);
			for(int i=0;i<Game.Instance.PlayersInGame();i++)
			{
				if (Game.Instance.table.GetSeat(i).Player.PlayerID > 0)
				{
					Game.Instance.NotifyPlayerTurn();
				}
			}
			if (decision < 10)
				return -1;//means fold
			if (decision > 80)
				return 2;//means raise
			return 0;//means call

		}

		public void Fold()
		{
			folded = true;
		}

		public void NewGame()
		{
			folded = false;
		}

		public int TakeBet(int betAmount)
		{
			Stack -= betAmount;
			Stake += betAmount;
			return betAmount;
		}

		public void playersRank()
		{
			//TODO : PLAYERS RANK
		}


	}
}
