using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace _197167JokerNEA
{
	public class Game
	{
		public event GameChangedHandler GameChanged;
		public event PlayerTurnHandler PlayerTurn;
		public EventArgs e = null;
		public delegate void GameChangedHandler(Game game, EventArgs e);
		public delegate void PlayerTurnHandler(Game game, int playerID);
		public Dealer dealer = null;	
		public Table table = new Table();
		public int GameID { get; set; }
		public int CurrentBet { get; set; } = 0;
		public Player Winner { get; set; } = null;

		public const int SMALLBLIND = 1;
		public const int BLIND = 2;
	
		private static readonly Game instance = new Game();

		public static Game Instance
		{
			get
			{
				return instance;
			}
		}


		public Game()
		{
			dealer = new Dealer(this);
			Debug.WriteLine("Game Constructor called");
		}

		public void PlayGame()
		{
			do
			{
				dealer.Shuffle();
				GameChanged(this, e);
				dealer.SmallBlind();
				GameChanged(this, e);
				dealer.Blind();
				GameChanged(this, e);
				dealer.OpeningDeal();
				GameChanged(this, e);
				dealer.RoundOfBets(1, BLIND);
				GameChanged(this, e);
				dealer.TheFlop();
				GameChanged(this, e);
				dealer.RoundOfBets(2, 0);
				GameChanged(this, e);
				dealer.TheTurn();
				GameChanged(this, e);
				dealer.RoundOfBets(3, 0);
				GameChanged(this, e);
				dealer.TheRiver();
				GameChanged(this, e);
				dealer.RoundOfBets(4, 0);
				GameChanged(this, e);
				dealer.DeclareWinner();
				GameChanged(this, e);
				Thread.Sleep(5*(Dealer.SLEEP_TIME));
				RestartGame();
				GameChanged(this, e);
			} while (PlayersInGame() > 1);
			
		}

		public void RestartGame()
		{
			for (int i = 0; i < table.NumSeats(); i++)
			{
				if(table.GetSeat(i).Player!=null)
				{
					table.GetSeat(i).Player.cards.Clear();
					table.GetSeat(i).Player.folded = false;
					if (table.GetSeat(i).Player.Stack < 1)
					{
						if (table.GetSeat(i).Player.PlayerID == 0)
						{
							table.GetSeat(i).Player = null;

						}
					}
				}
				
			}
			Winner = null;
			table.CommuntityCards.Clear();
			dealer.deck.CreateDeck();
		}

		public void GivePlayerWinnings()
		{
			if(Winner != null)
			{
				for (int i = 0; i < table.NumSeats(); i++)
				{
					if (table.GetSeat(i).Player != null)
					{
						Winner.Stack += table.GetSeat(i).Player.Stake;
						table.GetSeat(i).Player.Stake = 0;
					}
				}
			}
		}

		public Player GetPlayer(int playerIndex)
		{
			int playersActive = 0;
			for (int i = 0; i < table.NumSeats(); i++)
			{
				
				if (table.GetSeat(i).ActivePlayer())
				{
					if (playerIndex == playersActive)
					{
						return table.GetSeat(i).Player;
					}
					playersActive++;
				}
				
			}
			return null;
		}

		public void NotifyGameChanged()
		{
			GameChanged(this, e);
		}
		public void NotifyPlayerTurn(int playerID)
		{
			PlayerTurn(this, playerID);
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

		public Player GetPlayerByAccountNum(int accountNum)
		{
			if (accountNum < 1)
				return null;
			for (int i = 0; i < table.NumSeats(); i++)
			{
				Player player = table.GetSeat(i).Player;
				if (player != null)
				{
					if (player.PlayerID == accountNum)
						return player;
				}
			}
			return null;
		}
	}
	public abstract class GameListener
	{

		public void Subscribe(Game game)
		{
			game.GameChanged += new Game.GameChangedHandler(GameChangedNotification);
			game.PlayerTurn += new Game.PlayerTurnHandler(PlayerTurnNotification);
		}

		private void GameChangedNotification(Game game, EventArgs e)
		{
			this.OnGameChanged();
		}

		private void PlayerTurnNotification(Game game, int playerID)
		{
			this.OnPlayerTurn(playerID);
		}

		public abstract void OnGameChanged();

		public abstract void OnPlayerTurn(int playerID);
	}
}
