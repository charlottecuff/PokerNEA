using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Text.Json;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Media;
using System.Net;
using System.Timers;
using Timer = System.Threading.Timer;
using System.Windows;

namespace _197167JokerNEA
{
	class MainClientApp : GameListener
	{
		CasinoWindow casinoWindow = new CasinoWindow();
		private Timer mainLoopTimer = null;
		private bool connectedToServer = false;

		TcpClient client = null;
		NetworkStream stream = null;
		StreamReader sr = null;

		public AccountPlayer CurrentPlayer { get; set; }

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
			Subscribe(Game.Instance);
			CurrentPlayer = new AccountPlayer();
		}

		public void JoinGame(AccountPlayer currentPlayer)
		{
			UserJoinRequestMessage message = new UserJoinRequestMessage();
			message.AccountPlayer = currentPlayer;

			FileLogger.Instance.Log("Attempting to join the game:");
			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);

			try
			{
				FileLogger.Instance.Log("sending data to the server");
				stream.Write(sendData, 0, sendData.Length);
			}
			catch (Exception)
			{
				FileLogger.Instance.Log("Client Write Exception");
			}
		}

		public void CreateUser(string username, string password, string email)
		{
			CreateUserRequestMessage message = new CreateUserRequestMessage();
			message.Username = username;

			message.Email = email;

			//here i am hashing my password to protect it as it is being sent accross.
			byte[] data = System.Text.Encoding.ASCII.GetBytes(password);
			data = new System.Security.Cryptography.SHA256Managed().ComputeHash(data);
			String hashedPassword = System.Text.Encoding.ASCII.GetString(data);



			message.Password = hashedPassword;

			//here i am sending the users details to the server in JSON 
			FileLogger.Instance.Log("CreateUserRequest: ");
			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);

			try
			{
				FileLogger.Instance.Log("sending data to the server");
				stream.Write(sendData, 0, sendData.Length);
			}
			catch (Exception)
			{
				FileLogger.Instance.Log("Client Write Exception");
			}
		}

		public void LogIn(string username, string password)
		{
			LogInRequestMessage message = new LogInRequestMessage();
			message.Username = username;



			//here i am hashing my password to protect it as it is being sent accross.
			byte[] data = System.Text.Encoding.ASCII.GetBytes(password);
			data = new System.Security.Cryptography.SHA256Managed().ComputeHash(data);
			String hashedPassword = System.Text.Encoding.ASCII.GetString(data);


			byte[] data2 = System.Text.Encoding.ASCII.GetBytes("1");
			data2 = new System.Security.Cryptography.SHA256Managed().ComputeHash(data2);
			String hashedPassword2 = System.Text.Encoding.ASCII.GetString(data2);

			byte[] data3 = System.Text.Encoding.ASCII.GetBytes("1");
			data3 = new System.Security.Cryptography.SHA256Managed().ComputeHash(data3);
			String hashedPassword3 = System.Text.Encoding.ASCII.GetString(data3);


			message.Password = hashedPassword;

			//here i am sending the users details to the server in JSON 
			FileLogger.Instance.Log("LogInRequest: ");
			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);

			try
			{
				FileLogger.Instance.Log("sending data to the server");
				stream.Write(sendData, 0, sendData.Length);
			}
			catch (Exception)
			{
				FileLogger.Instance.Log("Client Write Exception");
			}
		}

		public bool ConnectToServer(int userDeviceID)
		{
			if (connectedToServer)
				return true;
			ConnectToServerMessage message = new ConnectToServerMessage();
			message.DeviceID = userDeviceID;

			client = new TcpClient("127.0.0.1", 1302);
			stream = client.GetStream();
			sr = new StreamReader(stream);

			FileLogger.Instance.Log("Connecting to server");
			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);


			while (!connectedToServer)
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
					FileLogger.Instance.Log("reply from server");
					connectedToServer = true;
					ClientServerMessage clientServerMessage = new ClientServerMessage();
					clientServerMessage = JsonSerializer.Deserialize<ClientServerMessage>(response);
					ClientServerMessage.MessageType messageType = clientServerMessage.Type;

					switch (messageType)
					{
						case ClientServerMessage.MessageType.LogInResponse:
							FileLogger.Instance.Log("LogInResponseMessage.MessageType.LogInResponse : " + response);

							break;
						case ClientServerMessage.MessageType.ConnectionAccepted:
							FileLogger.Instance.Log("ClientServerMessage.MessageType.ConnectionAccepted : " + response);
							break;
						case ClientServerMessage.MessageType.JoinRequestAccepted:
							FileLogger.Instance.Log("ClientServerMessage.MessageType.JoinRequestAccepted : " + response);
							break;
						case ClientServerMessage.MessageType.LatestGameState:
							FileLogger.Instance.Log("ClientServerMessage.MessageType.LatestGameState : " + response);
							break;
					}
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
			if (connectedToServer)
			{
				mainLoopTimer = new Timer(MainClientApp.MainClientLoop, null, 500, 500);
				return true;
			}
			return false;
		}


		private static void MainClientLoop(object sourcee)
		{
			MainClientApp.Instance.mainLoopTimer.Change(Timeout.Infinite, Timeout.Infinite);
			string response = "";
			try
			{
				response = MainClientApp.Instance.sr.ReadLine();
			}
			catch (Exception)
			{
				FileLogger.Instance.Log("Client Read Exception");
				MainClientApp.Instance.mainLoopTimer.Change(500, 500);
				return;
			}

			FileLogger.Instance.Log("reply from server");
			ClientServerMessage clientServerMessage = new ClientServerMessage();
			try
			{
				clientServerMessage = JsonSerializer.Deserialize<ClientServerMessage>(response);
				ClientServerMessage.MessageType messageType = clientServerMessage.Type;

				switch (messageType)
				{
					case ClientServerMessage.MessageType.LogInResponse:
						FileLogger.Instance.Log("LogInResponseMessage.MessageType.LogInResponse : " + response);
						LogInResponseMessage logInResponseMessage = JsonSerializer.Deserialize<LogInResponseMessage>(response);
						MainClientApp.Instance.CurrentPlayer.AccountID = logInResponseMessage.UserID;
						MainClientApp.Instance.CurrentPlayer.Username = logInResponseMessage.Username;
						MainClientApp.Instance.CurrentPlayer.Chips = logInResponseMessage.Chips;
						Application.Current.Dispatcher.Invoke(() =>
						{
							LogInWindow.Instance.signInWindow.Close();
							MainClientApp.Instance.casinoWindow.Show();
							MainClientApp.Instance.casinoWindow.UpdateWindow();
						});
						
						break;
					case ClientServerMessage.MessageType.LatestGameState:
						FileLogger.Instance.Log("ClientServerMessage.MessageType.LatestGameState : " + response);
						LatestGameStateMessage latestGameStateMessage = JsonSerializer.Deserialize<LatestGameStateMessage>(response);
						Game.Instance.table = latestGameStateMessage.Table;
						Game.Instance.GameID = latestGameStateMessage.GameID;
						Game.Instance.Winner = latestGameStateMessage.Winner;
						if (latestGameStateMessage.Winner != null)
						{
							int breakHere = 1;
						}
						Game.Instance.NotifyGameChanged();
						break;
					case ClientServerMessage.MessageType.RequestUserResponse:
						FileLogger.Instance.Log("ClientServerMessage.MessageType.RequestUserResponse : " + response);
						RequestUserResponseMessage requestUserResponseMessage = JsonSerializer.Deserialize<RequestUserResponseMessage>(response);
						int userID = requestUserResponseMessage.AccountNum;
						if (MainClientApp.Instance.CurrentPlayer.AccountID == requestUserResponseMessage.AccountNum)
						{
							Game.Instance.NotifyPlayerTurn();
						}
						break;
				}
				MainClientApp.Instance.mainLoopTimer.Change(500, 500);
			}
			catch (Exception e)
			{
				FileLogger.Instance.Log("Processing Server Message Exception");
				MainClientApp.Instance.mainLoopTimer.Change(500, 500);
				return;
			}

		}
		
			
		public override void OnGameChanged()
		{
			
			FileLogger.Instance.Log(Game.Instance.table.WriteTable());

			GameTable.Instance.UpdateTable();
		}
		public override void OnPlayerTurn()
		{
			FileLogger.Instance.Log("void MainClientApp OnPlayerTurn()\n");
			GameTable.Instance.ShowUserTurnButtons();
		}

		public void SendPlayerResponse(Player.BetDecision betDecision)
		{
			SendUserResponseMessage message = new SendUserResponseMessage();
			message.BetDecision = betDecision;
			message.AccountNum = CurrentPlayer.AccountID;

			string jsonString = JsonSerializer.Serialize(message);
			int byteCount = Encoding.ASCII.GetByteCount(jsonString + 1);
			byte[] sendData = new byte[byteCount];
			sendData = Encoding.ASCII.GetBytes(jsonString);
			stream.Write(sendData, 0, sendData.Length);
		}
	}
}

