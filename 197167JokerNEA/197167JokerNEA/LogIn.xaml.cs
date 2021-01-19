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
	public partial class LogIn : Window
	{
		public object Main { get; private set; }

		public LogIn()
		{
			InitializeComponent();
		}

		private void SignInButton_Click(object sender, RoutedEventArgs e)
		{
			SignInWindow signInWindow = new SignInWindow();
			this.Hide();
			signInWindow.Show();
			this.Close();
			
		}

		private void SignUpButton_Click(object sender, RoutedEventArgs e)
		{
			SignInWindow signInWindow = new SignInWindow();
			this.Hide();
			signInWindow.Show();
			this.Close();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			AccountPlayer user = new AccountPlayer();
			user.NickName = "ccuff24";
			user.AccountID = 12345;
			MainClientApp.Instance.ConnectToServer(user);
			//while (true)
			//{
			//	FileLogger.Instance.Log("Connecting to server");
			//	string jsonString = JsonSerializer.Serialize(message);
			//	try
			//	{
			//		int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			//		byte[] sendData = new byte[byteCount];
			//		sendData = Encoding.ASCII.GetBytes(jsonString);

			//		stream.Write(sendData, 0, sendData.Length);
			//		FileLogger.Instance.Log("sending data to the server");
					

			//		StreamReader sr = new StreamReader(stream);
			//		string response = sr.ReadLine();
			//		FileLogger.Instance.Log(response);

			//		Thread.Sleep(1000);
			//	}
			//	catch (Exception)
			//	{
			//		FileLogger.Instance.Log("Client Exception");
			//		stream.Close();
			//		client.Close();
			//		break;
			//	}

			//}

		}

		private void GuestButton_Click(object sender, RoutedEventArgs e)
		{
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
