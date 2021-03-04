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
	/// Interaction logic for SignIn.xaml
	/// </summary>
	public partial class SignUpWindow : Window
	{
		public SignUpWindow()
		{
			InitializeComponent();
		}

		private void EmailSignUp_TextBox_TextChanged(object sender, TextChangedEventArgs e)
		{

		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			
			
		}

		private void VerifyAccountButton_Click(object sender, RoutedEventArgs e)
		{
			CasinoWindow casinoWindow = new CasinoWindow();
			string username = UsernameSignUp_TextBox.Text;
			string email = EmailSignUp_TextBox.Text;
			string password = "";
			if(Password_TextBox.Password == ConfirmPassword_TextBox.Password)
			{
				password = Password_TextBox.Password;
			}
			MainClientApp.Instance.CreateUser(username, password,email);
			casinoWindow.Show();
			this.Hide();
			this.Close();
		}
	}
}
