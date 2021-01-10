using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class Seat
	{
		Player player = null;

		public void AddPlayer(Player player)
		{
			this.player = player;
		}

		public bool IsEmpty()
		{
			return this.player == null;
		}

		public Player GetPlayer()
		{
			return player;
		}

		public bool ActivePlayer()
		{
			if(IsEmpty())
			{
				return false;
			}
			else
			{
				return !GetPlayer().Folded();
			}
		}
	}

}
