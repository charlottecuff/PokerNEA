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
			//Process p = new Process();
			//p.Start();
			User user = new User();
			user.FirstName = "charlotte";
			user.LastName = "cuff";
			user.NickName = "ccuff24";
			user.AccountID = 12345;
			UserJoinRequestMessage message = new UserJoinRequestMessage();
			message.User = user;
			TcpClient client = new TcpClient("127.0.0.1", 1302);
			NetworkStream stream = client.GetStream();

			while (true)
			{
				try
				{
					//MessageBox.Show("Connecting to server");
					string jsonString = JsonSerializer.Serialize(message);

					int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
					byte[] sendData = new byte[byteCount];
					sendData = Encoding.ASCII.GetBytes(jsonString);

					stream.Write(sendData, 0, sendData.Length);
					//MessageBox.Show("sending data to the server");

					StreamReader sr = new StreamReader(stream);
					string response = sr.ReadLine();
					//MessageBox.Show(response);

				Console.ReadKey();
					Thread.Sleep(1000);
				}
				catch (Exception)
				{
					stream.Close();
					client.Close();
					break;
				}

			}
			stream.Close();
			client.Close();

		}

		private void GuestButton_Click(object sender, RoutedEventArgs e)
		{
			CasinoWindow casinoWindow = new CasinoWindow();
			this.Hide();
			casinoWindow.Show();
			this.Close();
		}
	}
}
