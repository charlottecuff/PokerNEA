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
	/// Interaction logic for SignInWindow.xaml
	/// </summary>
	public partial class SignInWindow : Window
	{
		public SignInWindow()
		{
			InitializeComponent();
		}

		private void BackButton_Click(object sender, RoutedEventArgs e)
		{
			LogInWindow logIn = new LogInWindow();
			this.Hide();
			logIn.Show();
			this.Close();
		}

		private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{

		}

		
		private void ValidateUserButton_Click(object sender, RoutedEventArgs e)
		{
			CasinoWindow casinoWindow = new CasinoWindow();
			string username = UserNameTextBox.Text;
			string password = PasswordTextBox.Text;

			MainClientApp.Instance.LogIn(username, password);
			
			//casinoWindow.Show();
			//this.Hide();
			//this.Close();

		}

		private void UserNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{

		}
	}
}
