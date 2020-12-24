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
		public Player(string name)
		{
			this.name = name;
		}

		public void DealCard(Card card)
		{
			cards.Add(card);
		}

		public string WritePlayer()
		{
			string result = name + "\n";
			foreach (var card in cards)
				result += "\t" + card.FullName();
			return result;
			
		}
	}
}
