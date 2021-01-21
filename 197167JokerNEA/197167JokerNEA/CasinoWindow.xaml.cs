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
			AccountPlayer user = new AccountPlayer();
			user.NickName = "ccuff24";
			user.AccountID = 12345;
			MainClientApp.Instance.ConnectToServer(user);
			this.Content = GameTable.Instance;
		}
	}
}
