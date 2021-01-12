using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class Seat
	{
		public Player Player { get; set; } = null;

		public void AddPlayer(Player player)
		{
			this.Player = player;
		}

		public bool IsEmpty()
		{
			return this.Player == null;
		}

		public Player GetPlayer()
		{
			return Player;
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
