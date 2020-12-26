using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class Player
	{
		List<Card> cards = new List<Card>();
		string name = null;
		public int Stack { get; set; } = 100;

		public Player(string name)
		{
			this.name = name;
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
	}
}
