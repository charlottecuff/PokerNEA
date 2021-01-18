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
		
		public GameTable()
		{
			Card card = new Card(Card.CardSuit.Clubs, Card.CardValue.Ace);
			InitializeComponent();
			SetCard(1, card);
		}

		public void SetCard(int index, Card card)
		{


			//BitmapImage image = new BitmapImage();
			//for (int i = 0; i < index; i++)
			//{
			//card.ImageName();
			//image.BeginInit();
			//image.UriSource = new Uri($@"C:\Users\Charlotte\Documents\GitHub\PokerNEA\197167JokerNEA\197167JokerNEA\Resources\{card.ImageName()}",UriKind.Relative);
			Uri image = new Uri($@"C:\Users\Charlotte\Documents\GitHub\PokerNEA\197167JokerNEA\197167JokerNEA\Resources\{card.ImageName()}", UriKind.Relative);
			//image.EndInit();


			//MyCard1.Source = new BitmapImage(image);
			//}
			object myobject = Application.Current.Resources["AceOfHearts"];
			object myobject2 = Resources["AceOfHearts"];

			ImageSource thesource = (ImageSource)Application.Current.Resources["AceOfHearts"];

			ImageSource isource = (ImageSource)Resources["AceOfHearts"];
			MyCard1.Source = (ImageSource)Resources["AceOfHearts"];
		}


		private void Button_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}
