using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace _197167JokerNEA
{
	public class Dealer
	{
		public Deck deck = new Deck();
		private Game game = null;

		public Dealer(Game game)
		{
			this.game = game;
		}


		public void Shuffle()
		{
			deck.Shuffle();
		}

		public void Blind()
		{
			int playerCount = 0;
			for (int i = 0; i < game.table.NumSeats(); i++)
			{
				int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
				if (game.table.GetSeat(seatIndex).ActivePlayer())
				{
					if (playerCount == 1)
					{
						game.table.GetSeat(seatIndex).Player.TakeBlind();
						return;
					}
					playerCount++;
				}
			}
		}

		public void SmallBlind()
		{
			for (int i = 0; i < game.table.NumSeats(); i++)
			{
				int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
				if (game.table.GetSeat(seatIndex).ActivePlayer())
				{
					game.table.GetSeat(seatIndex).Player.TakeSmallBlind();
					return;
				}
			}
		}

		public void OpeningDeal()
		{
			deck.Cut();
			for (int j = 0; j < game.table.NumSeats(); j++)
			{
				int seatIndex = (j + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
				if (game.table.GetSeat(seatIndex).ActivePlayer())
				{
					game.table.GetSeat(seatIndex).Player.DealCard(deck.DealCard());
					game.table.GetSeat(seatIndex).Player.DealCard(deck.DealCard());
					Thread.Sleep(2000);
					game.NotifyGameChanged();
				}
			}
		}

		public void DeclareWinner()
		{
			HandRankings.HandRanks bestHand = HandRankings.HandRanks.HighCard;
			Player winningPlayer = null;
			string gameResult;
			for(int i=0;i< Game.Instance.table.NumSeats();i++)
			{
				if(Game.Instance.table.GetSeat(i).ActivePlayer())
				{
					List<Card> bestPlayerHandRank = HandRankings.FindBestHand(Game.Instance.table.CommuntityCards, Game.Instance.table.GetSeat(i).Player.cards);
					HandRankings.HandRanks playerRank = HandRankings.FindRank(bestPlayerHandRank);
					if(playerRank>bestHand)
					{
						bestHand = playerRank;
						winningPlayer = Game.Instance.table.GetSeat(i).Player;

					}
				}
			}
			Game.Instance.Winner = winningPlayer;
			gameResult = $"{winningPlayer.name} has won the game!!!";
			FileLogger.Instance.Log(gameResult);
		}

		public void RoundOfBets(int round, int initialBet)
		{
			int currentBet = initialBet;
			if(round==1)
			{
				int playerCount = 0;
				int i = 0;

				do
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						Player.BetDecision betDecision = game.table.GetSeat(seatIndex).Player.AskForBet();
						switch (betDecision)
						{
							case Player.BetDecision.Fold: // Fold
								game.table.GetSeat(seatIndex).Player.Fold();
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has folded");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Call: // Call/check
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(1);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(0);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has called");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Raise: //Raise
								switch (playerCount)
								{
									case 0:    //smallblind player

										game.table.GetSeat(seatIndex).Player.TakeBet(3);

										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(2);

										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(4);
										break;
								}
								playerCount = 0;
								currentBet += 2;
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has raised. Current bet = " + currentBet.ToString() + "\n");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.AllIn:
								{
									int playerStack = game.table.GetSeat(seatIndex).Player.Stack;
									game.table.GetSeat(seatIndex).Player.TakeBet(playerStack);
									currentBet += playerStack;
									FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has gone all in!\n");
									Game.Instance.NotifyGameChanged();
									break;
								}
						}

						playerCount++;
					}
					i++;
				} while (playerCount < game.PlayersInGame());
			}
			else if (round ==2)
			{
				int playerCount = 0;
				for (int i = 0; i < game.table.NumSeats(); i++)
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						Player.BetDecision betDecision = game.table.GetSeat(seatIndex).Player.AskForBet();
						switch (betDecision)
						{
							case Player.BetDecision.Fold:
								game.table.GetSeat(seatIndex).Player.Fold();
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has folded");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Call:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(1);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(0);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has called");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Raise:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(3);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(4);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has raised");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.AllIn:
								{
									int playerStack = game.table.GetSeat(seatIndex).Player.Stack;
									game.table.GetSeat(seatIndex).Player.TakeBet(playerStack);
									currentBet += playerStack;
									FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has gone all in!\n");
									Game.Instance.NotifyGameChanged();
									break;
								}
						}
						playerCount++;
					}
				}
			}
			else if (round == 3)
			{
				int playerCount = 0;
				for (int i = 0; i < game.table.NumSeats(); i++)
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						Player.BetDecision betDecision = game.table.GetSeat(seatIndex).Player.AskForBet();
						switch (betDecision)
						{
							case Player.BetDecision.Fold:
								game.table.GetSeat(seatIndex).Player.Fold();
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has folded");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Call:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(1);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(0);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has called");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Raise:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(3);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(4);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has raised");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.AllIn:
								{
									int playerStack = game.table.GetSeat(seatIndex).Player.Stack;
									game.table.GetSeat(seatIndex).Player.TakeBet(playerStack);
									currentBet += playerStack;
									FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has gone all in!\n");
									Game.Instance.NotifyGameChanged();
									break;
								}
						}
						playerCount++;
					}
				}
			}
			else if (round ==4)
			{
				int playerCount = 0;
				for (int i = 0; i < game.table.NumSeats(); i++)
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						Player.BetDecision betDecision = game.table.GetSeat(seatIndex).Player.AskForBet();
						switch (betDecision)
						{
							case Player.BetDecision.Fold:
								game.table.GetSeat(seatIndex).Player.Fold();
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has folded");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Call:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(1);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(0);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has called");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.Raise:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.GetSeat(seatIndex).Player.TakeBet(3);
										break;
									case 1:    //blind player
										game.table.GetSeat(seatIndex).Player.TakeBet(2);
										break;
									default:   //other players
										game.table.GetSeat(seatIndex).Player.TakeBet(4);
										break;
								}
								FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has raised");
								Game.Instance.NotifyGameChanged();
								break;
							case Player.BetDecision.AllIn:
								{
									int playerStack = game.table.GetSeat(seatIndex).Player.Stack;
									game.table.GetSeat(seatIndex).Player.TakeBet(playerStack);
									currentBet += playerStack;
									FileLogger.Instance.Log(game.table.GetSeat(seatIndex).Player.Name() + " has gone all in!\n");
									Game.Instance.NotifyGameChanged();
									break;
								}
						}
						playerCount++;
					}
				}
			}
		}

		public void TheFlop()
		{
			deck.Burn();
			for(int i=0;i<3;i++)
				game.table.DealCommunityCards(deck.DealCard());
		}

		public void TheTurn()
		{
			deck.Burn();
			game.table.DealCommunityCards(deck.DealCard());
		}

		public void TheRiver()
		{
			deck.Burn();
			game.table.DealCommunityCards(deck.DealCard());
		}



	}
}
