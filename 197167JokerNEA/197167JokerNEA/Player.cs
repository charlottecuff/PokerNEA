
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
		public enum BetDecision {Call, Raise, Fold, AllIn };
		public List<Card> cards { get; set; } = new List<Card>();

		public string name { get; set; } = null;
		public int PlayerID { get; set; } 
		public bool folded { get; set; } = false;
		public int Stack { get; set; } = 100;
		public int Stake { get; set; } = 0;
		public BetDecision LastDecision { get; set; }

		public bool responseReceived = false;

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
			Stack -= Game.BLIND;
			Stake += Game.BLIND;
			return Game.BLIND;
		}

		public bool Folded()
		{
			return folded;
		}

		public int TakeSmallBlind()
		{
			Stack -= Game.SMALLBLIND;
			Stake += Game.SMALLBLIND;
			return Game.SMALLBLIND;
		}

		public string WritePlayer()
		{
			string result;
			if (folded == true)
			{
				result = name + " folded\n";
			}
			else
			{
				result = name + "\n";
			}
			result += $"\tSTACK= {Stack}\n";
			foreach (var card in cards)
				result += "\t" + card.FullName() + "\n";

			return result;
			
		}

		public BetDecision AskForBet()
		{
			if (PlayerID > 0)
			{
				LastDecision = BetDecision.Fold;
				responseReceived = false;
				Game.Instance.NotifyPlayerTurn(PlayerID);
				int count = 0;
				do
				{
					Thread.Sleep(1000);
					count++;
				} while (responseReceived == false && count <10);
				
				return LastDecision;
			}
			Thread.Sleep(Dealer.SLEEP_TIME);
			if (Stack == 0)
				return BetDecision.Call;
			var rnd = new Random();
			int decision = rnd.Next(0, 100);

			LastDecision = BetDecision.Call;
			if (decision < 10)
				LastDecision = BetDecision.Fold;
			else if (decision > 97)
				LastDecision = BetDecision.AllIn;
			else if (decision > 80)
				LastDecision = BetDecision.Raise;

			return LastDecision;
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
