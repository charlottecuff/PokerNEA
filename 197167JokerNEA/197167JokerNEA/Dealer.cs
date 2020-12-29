using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	class Dealer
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
						game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBlind();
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
					game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeSmallBlind();
					return;
				}
			}
		}

		public void OpeningDeal()
		{
			deck.Cut();
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < game.table.NumSeats(); j++)
				{
					int seatIndex = (j + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						game.table.GetSeat(seatIndex).GetPlayer().DealCard(deck.DealCard());
					}
				}
				
			}
			
		}

		public void RoundOfBets(int round)
		{
			
			if(round==1)
			{
				int playerCount = 0;
				for (int i = 0; i < game.table.NumSeats(); i++)
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						int bet= game.table.GetSeat(seatIndex).GetPlayer().AskForBet();
						switch(bet)
						{
							case -1:
								game.table.GetSeat(seatIndex).GetPlayer().Fold();
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has folded");
								break;
							case 0:
								switch(playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(1);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(0);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has called");
								break;
							case 2:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(3);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(4);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has raised");
								break;
						}
						playerCount++;
					}
				}
			}
			else if (round ==2)
			{
				int playerCount = 0;
				for (int i = 0; i < game.table.NumSeats(); i++)
				{
					int seatIndex = (i + game.table.DealerOffset) % game.table.NumSeats();//makes sure seatIndex loops round to beginning
					if (game.table.GetSeat(seatIndex).ActivePlayer())
					{
						int bet = game.table.GetSeat(seatIndex).GetPlayer().AskForBet();
						switch (bet)
						{
							case -1:
								game.table.GetSeat(seatIndex).GetPlayer().Fold();
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has folded");
								break;
							case 0:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(1);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(0);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has called");
								break;
							case 2:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(3);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(4);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has raised");
								break;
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
						int bet = game.table.GetSeat(seatIndex).GetPlayer().AskForBet();
						switch (bet)
						{
							case -1:
								game.table.GetSeat(seatIndex).GetPlayer().Fold();
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has folded");
								break;
							case 0:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(1);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(0);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has called");
								break;
							case 2:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(3);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(4);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has raised");
								break;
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
						int bet = game.table.GetSeat(seatIndex).GetPlayer().AskForBet();
						switch (bet)
						{
							case -1:
								game.table.GetSeat(seatIndex).GetPlayer().Fold();
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has folded");
								break;
							case 0:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(1);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(0);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has called");
								break;
							case 2:
								switch (playerCount)
								{
									case 0:    //smallblind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(3);
										break;
									case 1:    //blind player
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(2);
										break;
									default:   //other players
										game.table.Pot += game.table.GetSeat(seatIndex).GetPlayer().TakeBet(4);
										break;
								}
								App.fileLogger.Log(game.table.GetSeat(seatIndex).GetPlayer().Name() + " has raised");
								break;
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
