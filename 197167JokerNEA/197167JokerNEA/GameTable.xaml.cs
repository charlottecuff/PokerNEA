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

		private bool initialized = false;

		private static readonly GameTable instance = new GameTable();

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
				initialized = true;
			}
		}

		public void UpdateTable()
		{
			List<Card> communityCards = Game.Instance.table.communtityCards;
			SetCommunityCard(1, communityCards[0]);
			SetCommunityCard(2, communityCards[1]);
			SetCommunityCard(3, communityCards[2]);
			SetCommunityCard(4, communityCards[3]);
			SetCommunityCard(5, communityCards[4]);
			//DisplayPlayerCards(1, card);
			//DisplayPlayerCards(2, card);
		}

		public void SetCommunityCard(int index, Card card)
		{
			string imageName = card.ImageName();
			switch (index)
			{
				case 1:
					communityCard1.Source = (ImageSource)Resources[imageName];
					break;
				case 2:
					communityCard2.Source = (ImageSource)Resources[imageName];
					break;
				case 3:
					communityCard3.Source = (ImageSource)Resources[imageName];
					break;
				case 4:
					communityCard4.Source = (ImageSource)Resources[imageName];
					break;
				case 5:
					communityCard5.Source = (ImageSource)Resources[imageName];
					break;

			}
		}
		public void DisplayPlayerCards(int index, Card card)
		{
			string imageName = card.ImageName();
			switch (index)
			{
				case 1:
					playerCard1.Source = (ImageSource)Resources[imageName];
					break;
				case 2:
					playerCard2.Source = (ImageSource)Resources[imageName];
					break;
			}
		}


		private void Button_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}
