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
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;



namespace _197167JokerNEA
{			
	/// <summary>
	/// Interaction logic for LogIn.xaml
	/// </summary>
	public partial class LogInWindow : Window
	{
		public object Main { get; private set; }

		public SignInWindow signInWindow = new SignInWindow();
		public SignUpWindow signUpWindow = new SignUpWindow();
		
		private static readonly LogInWindow instance = new LogInWindow();

		public static LogInWindow Instance
		{
			get
			{
				return instance;
			}
		}

		public LogInWindow()
		{
			InitializeComponent();
		}

		private void SignInButton_Click(object sender, RoutedEventArgs e)
		{
			MainClientApp.Instance.ConnectToServer(0);
			SignInWindow signInWindow = new SignInWindow();
			this.Hide();
			signInWindow.Show();
			this.Close();
			
		}

		private void SignUpButton_Click(object sender, RoutedEventArgs e)
		{
			MainClientApp.Instance.ConnectToServer(0);
			SignUpWindow signUpWindow = new SignUpWindow();
			this.Hide();
			signUpWindow.Show();
			this.Close();
		}

	
		private void GuestButton_Click(object sender, RoutedEventArgs e)
		{
			MainClientApp.Instance.ConnectToServer(0);
			CasinoWindow casinoWindow = new CasinoWindow();
			this.Hide();
			casinoWindow.Show();
			this.Close();
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			GameTable.Instance.Init();
			this.Content = GameTable.Instance;
		}

		private void Button_Click_2(object sender, RoutedEventArgs e)
		{
			this.Content = new TestPage();
		}
	}
}
