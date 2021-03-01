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
using System.Windows.Shapes;

namespace _197167JokerNEA
{
	/// <summary>
	/// Interaction logic for CasinoWindow.xaml
	/// </summary>
	public partial class CasinoWindow : Window
	{
		public CasinoWindow()
		{
			InitializeComponent();

		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			MainClientApp.Instance.JoinGame(MainClientApp.Instance.CurrentPlayer);
			this.Content = GameTable.Instance;
		}

	

		private void BuyMoreChipButton_Click(object sender, RoutedEventArgs e)
		{
			UserCardName_TextBox.Visibility = Visibility.Visible;
			UserCardNum_TextBox.Visibility = Visibility.Visible;
			UserExpiryDate_TextBox.Visibility = Visibility.Visible;
			UserCVV_TextBox.Visibility = Visibility.Visible;
			CardName_Lable.Visibility = Visibility.Visible;
			CardNum_Lable.Visibility = Visibility.Visible;
			ExpiryDate_Lable.Visibility = Visibility.Visible;
			CVV_Lable.Visibility = Visibility.Visible;
			ValidatePayment_Button.Visibility = Visibility.Visible;
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{

		}
	}
}
