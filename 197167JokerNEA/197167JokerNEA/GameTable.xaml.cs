using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _197167JokerNEA
{
	/// <summary>
	/// Interaction logic for GameTable.xaml
	/// </summary>
	public partial class GameTable : Page
	{
		private bool foldButtonClicked = false;
		private bool callOrCheckButtonClicked = false;
		private bool raiseButtonClicked = false;

		private static bool initialized = false;

		private static readonly GameTable instance = new GameTable();
		private System.Windows.Threading.Dispatcher GTDispatcher { get; set; }

		public static GameTable Instance
		{
			get
			{
				return instance;
			}
		}
		public GameTable()
		{
			Init();
			
		}

		public void Init()
		{
			if(!initialized)
			{
				InitializeComponent();
				GTDispatcher = System.Windows.Threading.Dispatcher.CurrentDispatcher;
				initialized = true;
			}
		}

		public void UpdateTable()
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				string potString = Game.Instance.table.CalcPot().ToString();
				PotTextBox.Text = $"{potString}";
				if (Game.Instance.table.GetSeat(2).Player != null && Game.Instance.table.GetSeat(2).Player.folded)
				{
					FoldButton.Visibility = Visibility.Hidden;
					CallButton.Visibility = Visibility.Hidden;
					RasieButton.Visibility = Visibility.Hidden;
				}
				DisplayPlayerInfo();
				DisplayFoldedPlayers();
				DisplayWinner();
				List<Card> communityCards = Game.Instance.table.CommuntityCards;
				List<Card> playerHand = Game.Instance.table.GetPlayerHand(MainClientApp.Instance.CurrentPlayer.AccountID);
				if (communityCards.Count() > 2)
				{
					SetCommunityCard(1, communityCards[0]);
					SetCommunityCard(2, communityCards[1]);
					SetCommunityCard(3, communityCards[2]);
				}
				else
				{
					SetCommunityCard(1, null);
					SetCommunityCard(2, null);
					SetCommunityCard(3, null);
				}
				if (communityCards.Count() >3)
				{
					SetCommunityCard(4, communityCards[3]);
				}
				else
				{
					SetCommunityCard(4, null);
				}
				if (communityCards.Count() >4)
				{
					SetCommunityCard(5, communityCards[4]);
				}
				else
				{
					SetCommunityCard(5, null);
				}
				
				if (Game.Instance.table.GetSeat(0).Player != null && Game.Instance.table.GetSeat(0).Player.cards.Count() > 1)
				{
					DisplayOtherPlayerCards(1, true);
				}
				else
				{
					DisplayOtherPlayerCards(1, false);
				}
				if (Game.Instance.table.GetSeat(1).Player != null && Game.Instance.table.GetSeat(1).Player.cards.Count() > 1)
				{
					DisplayOtherPlayerCards(2, true);
				}
				else
				{
					DisplayOtherPlayerCards(2, false);
				}
				if (Game.Instance.table.GetSeat(3).Player != null && Game.Instance.table.GetSeat(3).Player.cards.Count() > 1)
				{
					DisplayOtherPlayerCards(4, true);
				}	
				else
				{
					DisplayOtherPlayerCards(4, false);
				}
				if (Game.Instance.table.GetSeat(4).Player != null && Game.Instance.table.GetSeat(4).Player.cards.Count() > 1)
				{
					DisplayOtherPlayerCards(5, true);
				}	
				else
				{
					DisplayOtherPlayerCards(5, false);
				}
				
				if (Game.Instance.table.GetSeat(2).Player != null && Game.Instance.table.GetSeat(2).Player.cards.Count() > 0 && playerHand.Count > 0)
					DisplayUserCards(1, playerHand[0]);
				else
					DisplayUserCards(1,null);
				if (Game.Instance.table.GetSeat(2).Player != null && Game.Instance.table.GetSeat(2).Player.cards.Count() > 1 && playerHand.Count > 1)
					DisplayUserCards(2, playerHand[1]);
				else
					DisplayUserCards(2, null);
				
			});
			
		}

		public void SetCommunityCard(int index, Card card)
		{
			ImageSource isource = null;
			if (card !=null)
			{
				string imageName = card.ImageName();
				isource = (ImageSource)Resources[imageName];
			}


			switch (index)
			{
				case 1:
					communityCard1.Source = isource;
					break;
				case 2:
					communityCard2.Source = isource;
					break;
				case 3:
					communityCard3.Source = isource;
					break;
				case 4:
					communityCard4.Source = isource;
					break;
				case 5:
					communityCard5.Source = isource;
					break;
			}
		}
			
		public void DisplayUserCards(int index, Card card)
		{
			ImageSource cardImage = null;
			if (card != null)
				cardImage = (ImageSource)Resources[card.ImageName()];
			switch (index)
			{
				case 1:
					playerCard1.Source = cardImage;
					break;
				case 2:
					playerCard2.Source = cardImage;
					break;
			}
		}

		public void DisplayPlayerInfo()
		{
			if (Game.Instance.table.GetSeat(0).Player!=null)
				Player1Stats_Lable.Content = $"{Game.Instance.table.GetSeat(0).Player.name}\nStack: {Game.Instance.table.GetSeat(0).Player.Stack}\n Stake: {Game.Instance.table.GetSeat(0).Player.Stake}\n {Game.Instance.table.GetSeat(0).Player.LastDecision}";
			
			if (Game.Instance.table.GetSeat(1).Player != null)
				Player2Stats_Lable.Content = $"{Game.Instance.table.GetSeat(1).Player.name}\nStack: {Game.Instance.table.GetSeat(1).Player.Stack}\nStake: {Game.Instance.table.GetSeat(1).Player.Stake}\n {Game.Instance.table.GetSeat(1).Player.LastDecision}";

			if (Game.Instance.table.GetSeat(2).Player != null)
				Player3Stats_Lable.Content = $"{Game.Instance.table.GetSeat(2).Player.name}\nStack: {Game.Instance.table.GetSeat(2).Player.Stack}\nStake: {Game.Instance.table.GetSeat(2).Player.Stake}\n{Game.Instance.table.GetSeat(2).Player.LastDecision}";

			if (Game.Instance.table.GetSeat(3).Player != null)
				Player4Stats_Lable.Content = $"{Game.Instance.table.GetSeat(3).Player.name}\nStack: {Game.Instance.table.GetSeat(3).Player.Stack}\nStake: {Game.Instance.table.GetSeat(3).Player.Stake}\n{Game.Instance.table.GetSeat(3).Player.LastDecision}";

			if (Game.Instance.table.GetSeat(4).Player != null)
				Player5Stats_Lable.Content=$"{Game.Instance.table.GetSeat(4).Player.name}\nStack: {Game.Instance.table.GetSeat(4).Player.Stack}\nStake: {Game.Instance.table.GetSeat(4).Player.Stake}\n{Game.Instance.table.GetSeat(4).Player.LastDecision}";
		}

		public void DisplayFoldedPlayers()
		{
			if (Game.Instance.table.GetSeat(0).Player !=null && Game.Instance.table.GetSeat(0).Player.folded)
				Player1Stats_Lable.Content = $"{Game.Instance.table.GetSeat(0).Player.name}\nStack: {Game.Instance.table.GetSeat(0).Player.Stack}\n\nFOLDED";
			if (Game.Instance.table.GetSeat(1).Player != null && Game.Instance.table.GetSeat(1).Player.folded)
				Player2Stats_Lable.Content = $"{Game.Instance.table.GetSeat(1).Player.name}\nStack: {Game.Instance.table.GetSeat(1).Player.Stack}\n\nFOLDED";
			if (Game.Instance.table.GetSeat(2).Player != null && Game.Instance.table.GetSeat(2).Player.folded)
				Player3Stats_Lable.Content = $"{Game.Instance.table.GetSeat(2).Player.name}\nStack: {Game.Instance.table.GetSeat(2).Player.Stack}\n\nFOLDED";
			if (Game.Instance.table.GetSeat(3).Player != null && Game.Instance.table.GetSeat(3).Player.folded)
				Player4Stats_Lable.Content = $"{Game.Instance.table.GetSeat(3).Player.name}\nStack: {Game.Instance.table.GetSeat(3).Player.Stack}\n\nFOLDED";
			if (Game.Instance.table.GetSeat(4).Player != null&& Game.Instance.table.GetSeat(4).Player.folded)
				Player5Stats_Lable.Content = $"{Game.Instance.table.GetSeat(4).Player.name}\nStack: {Game.Instance.table.GetSeat(4).Player.Stack}\n\nFOLDED"; 
			
		}

		public void DisplayOtherPlayerCards(int index, bool visible)
		{
			Visibility visibility = Visibility.Hidden;
			if (visible)
				visibility = Visibility.Visible;
			Application.Current.Dispatcher.Invoke(() =>
			{
				switch (index)
				{
					case 1:
						Player1Card1.Visibility = visibility;
						Player1Card2.Visibility = visibility;
						break;
					case 2:
						Player2Card1.Visibility = visibility;
						Player2Card2.Visibility = visibility;
						break;
					case 4:
						Player4Card1.Visibility = visibility;
						Player4Card2.Visibility = visibility;
						break;
					case 5:
						Player5Card1.Visibility = visibility;
						Player5Card2.Visibility = visibility;
						break;

				}
			});
		}

		public void ShowPlayerTurn(string player)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				//.Source = (ImageSource)Resources["playerturnIcon.png"];
			});
		}

		public void ShowUserTurnButtons()
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				FoldButton.Visibility = Visibility.Visible;
				CallButton.Visibility = Visibility.Visible;
				RasieButton.Visibility = Visibility.Visible;
				
				foldButtonClicked = false;			
				callOrCheckButtonClicked = false;			
				raiseButtonClicked = false;
			});
			
			
		}

		public void PotTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			string potString = Game.Instance.table.CalcPot().ToString();
			PotTextBox.Text = $"{potString}";
		}

		private void FoldButton_Click(object sender, RoutedEventArgs e)
		{
			foldButtonClicked = true;
			FoldButton.Visibility = Visibility.Hidden;
			CallButton.Visibility = Visibility.Hidden;
			RasieButton.Visibility = Visibility.Hidden;
			MainClientApp.Instance.SendPlayerResponse(Player.BetDecision.Fold);
		}

		private void CallButton_Click(object sender, RoutedEventArgs e)
		{
			FoldButton.Visibility = Visibility.Hidden;
			CallButton.Visibility = Visibility.Hidden;
			RasieButton.Visibility = Visibility.Hidden;
			callOrCheckButtonClicked = true;
			MainClientApp.Instance.SendPlayerResponse(Player.BetDecision.Call);
		}

		private void RaiseButton_Click(object sender, RoutedEventArgs e)
		{
			FoldButton.Visibility = Visibility.Hidden;
			CallButton.Visibility = Visibility.Hidden;
			RasieButton.Visibility = Visibility.Hidden;
			raiseButtonClicked = true;
			MainClientApp.Instance.SendPlayerResponse(Player.BetDecision.Raise);
		}

		private void DisplayWinner()
		{
			
			if (Game.Instance.Winner != null)
			{
				 
				WinningPlayer_TextBox.Visibility = Visibility.Visible;
				WinningPlayer_TextBox.Text = $"{Game.Instance.Winner.name} is the winner!";
			}
			else
			{
				WinningPlayer_TextBox.Visibility = Visibility.Hidden;
			}
		}

		private void WinningPlayer_TextBox_TextChanged(object sender, TextChangedEventArgs e)
		{

		}
	}
}
