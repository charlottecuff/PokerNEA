using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using System.Timers;
using Timer = System.Threading.Timer;

namespace _197167JokerNEA
{
	class MainClientApp
	{
		private Timer mainLoopTimer = null;

		TcpClient client = null;
		NetworkStream stream = null;
		StreamReader sr = null;
		private static readonly MainClientApp instance = new MainClientApp();
		public static MainClientApp Instance
		{
			get
			{
				return instance;
			}
		}

		public MainClientApp()
		{
			
		}
		public bool ConnectToServer(AccountPlayer accountPlayer )
		{
			UserJoinRequestMessage message = new UserJoinRequestMessage();
			message.AccountPlayer = accountPlayer;
			client = new TcpClient("127.0.0.1", 1302);
			stream = client.GetStream();
			sr = new StreamReader(stream);

			FileLogger.Instance.Log("Connecting to server");
			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);

			bool connected = false;
			while (!connected)
			{
				try
				{
					FileLogger.Instance.Log("sending data to the server");
					stream.Write(sendData, 0, sendData.Length);
				}
				catch (Exception)
				{
					FileLogger.Instance.Log("Client Write Exception");
					stream.Close();
					client.Close();
					break;
				}

				try
				{
					string response = sr.ReadLine();
					FileLogger.Instance.Log("reply from server - " + response);
					connected = true;
				}
				catch (Exception)
				{
					FileLogger.Instance.Log("Client Read Exception");
					stream.Close();
					client.Close();
					break;
				}
				
				Thread.Sleep(1000);
			}
			if (connected)
			{
				mainLoopTimer = new Timer(MainClientApp.MainClientLoop, null, 2000, 500);
				return true;
			}
			return false;
		}
		private static void MainClientLoop(object sourcee)
		{
			MainClientApp.Instance.mainLoopTimer.Change(Timeout.Infinite, Timeout.Infinite);
			
			try
			{
				string response = MainClientApp.Instance.sr.ReadLine();
				FileLogger.Instance.Log("reply from server - " + response);
				MainClientApp.Instance.mainLoopTimer.Change(500, 500);
			}
			catch (Exception)
			{
				FileLogger.Instance.Log("Client Read Exception");
				MainClientApp.Instance.stream.Close();
				MainClientApp.Instance.client.Close();
			}
				
		}
		
	}
}

