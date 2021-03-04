using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;
using System.Timers;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using _197167JokerNEA;
using Timer = System.Threading.Timer;


namespace JokerSeverConsoleApp
{
	public class MainServerApp : GameListener
	{
		private TcpListener listener = null;
		private Timer startGameTimer = null;
		private TcpClient client = null;
		private NetworkStream stream = null;
		private StreamReader sr = null;
		private StreamWriter sw = null;
		

		private static readonly MainServerApp instance = new MainServerApp();

		public static MainServerApp Instance
		{
			get
			{
				Console.WriteLine("MainServerApp Instance");
				return instance;
			}
		}


		public MainServerApp()
		{
			
			listener = new TcpListener(System.Net.IPAddress.Any, 1302);
			listener.Start();
			client = listener.AcceptTcpClient();
			stream = client.GetStream();
			sr = new StreamReader(client.GetStream());
			sw = new StreamWriter(client.GetStream());
		}


		public void StartServer()
		{
			Subscribe(Game.Instance);
			Game.Instance.AddPlayer(new Player("Jim"));
			Game.Instance.AddPlayer(new Player("Erin"));
			while (true)
			{
				byte[] buffer = new byte[4096];
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("waiting for message...");
				try
				{
					stream.Read(buffer, 0, buffer.Length);
				}
				catch (Exception e)
				{
					Console.WriteLine("Read buffer execption");
					WriteStreamMessage(e.ToString());
					break;
				}
				int recive = 0;
				foreach (byte b in buffer)
				{
					if (b != 0)
					{
						recive++;
					}
				}
				Console.ForegroundColor = ConsoleColor.Green;
				string request = Encoding.ASCII.GetString(buffer, 0, recive);
				ClientServerMessage clientServerMessage = new ClientServerMessage();

				

				try
				{
					clientServerMessage = JsonSerializer.Deserialize<ClientServerMessage>(request);
					ClientServerMessage.MessageType messageType = clientServerMessage.Type;
					switch (messageType)
					{
						case ClientServerMessage.MessageType.CreateUserRequest:
							CreateUserRequestMessage createUserRequestMessage = JsonSerializer.Deserialize<CreateUserRequestMessage>(request);
							Console.WriteLine("request recieved " + request);
							Thread.Sleep(2000);
							CreateUserResponseMessage createUserResponseMessage = new CreateUserResponseMessage();
							createUserResponseMessage.Email = createUserRequestMessage.Email;
							createUserResponseMessage.Username = createUserRequestMessage.Username;
							createUserResponseMessage.Password = createUserRequestMessage.Password;
							string createUserResponseMessageJsonString = JsonSerializer.Serialize(createUserResponseMessage);
							WriteStreamMessage(createUserResponseMessageJsonString);
							UserDatabase.CreateUserAccount(createUserRequestMessage.Username, createUserRequestMessage.Password, createUserRequestMessage.Email);
							FileLogger.Instance.Log("CreateUserRequest: ");
							break;
						case ClientServerMessage.MessageType.LogInRequest:
							LogInRequestMessage logInRequestMessage = JsonSerializer.Deserialize<LogInRequestMessage>(request);
							Console.WriteLine("request recieved " + request);
							Thread.Sleep(2000);
							LogInResponseMessage logInResponseMessage = new LogInResponseMessage();
							logInResponseMessage.Username = logInRequestMessage.Username;
							logInResponseMessage.Password = logInRequestMessage.Password;
							int userID = 0;
							int chips = 0;
							
							UserDatabase.LogInUser(logInResponseMessage.Username, logInResponseMessage.Password, ref userID, ref chips);
							logInResponseMessage.Chips = chips;
							logInResponseMessage.UserID = userID;
							
							string logInResponseMessageJsonString = JsonSerializer.Serialize(logInResponseMessage);
							WriteStreamMessage(logInResponseMessageJsonString);
							FileLogger.Instance.Log("LogInRequest: ");
							break;
						case ClientServerMessage.MessageType.ConnectToServer:
							ConnectToServerMessage connectToServerMessage = JsonSerializer.Deserialize<ConnectToServerMessage>(request);
							Console.WriteLine("request recieved " + request);
							Thread.Sleep(2000);
							ConnectionAcceptedMessage connectionAcceptedMessage = new ConnectionAcceptedMessage();
							connectionAcceptedMessage.DeviceID = connectToServerMessage.DeviceID;
							string connectionAcceptedMessageJsonString = JsonSerializer.Serialize(connectionAcceptedMessage);
							WriteStreamMessage(connectionAcceptedMessageJsonString);
							FileLogger.Instance.Log("connected to the server...");
							break;
						case ClientServerMessage.MessageType.UserJoinRequest:
							UserJoinRequestMessage userJoinRequestMessage = JsonSerializer.Deserialize<UserJoinRequestMessage>(request);
							Console.WriteLine("request recieved " + request);
							Thread.Sleep(2000);
							JoinRequestAcceptedMessage joinRequestAcceptedMessage = new JoinRequestAcceptedMessage();
							joinRequestAcceptedMessage.AccountNum = userJoinRequestMessage.AccountPlayer.AccountID;
							string joinRequestAcceptionJsonString = JsonSerializer.Serialize(joinRequestAcceptedMessage);
							WriteStreamMessage(joinRequestAcceptionJsonString);
							FileLogger.Instance.Log("connected to the server...");
							Player player = new Player(userJoinRequestMessage.AccountPlayer.Username);
							player.PlayerID = userJoinRequestMessage.AccountPlayer.AccountID;
							player.Stack = userJoinRequestMessage.AccountPlayer.Chips;
							Game.Instance.AddPlayer(player);
							FileLogger.Instance.Log(player + " added to game\n");
							startGameTimer = new Timer(MainServerApp.StartGame,null,2000,1000);
							break;
						case ClientServerMessage.MessageType.SendUserResponse:
							SendUserResponseMessage sendUserResponseMessage = JsonSerializer.Deserialize<SendUserResponseMessage>(request);
							Console.WriteLine("SendUserResponse recieved " + request);
							
							Player foundPlayer = Game.Instance.GetPlayerByAccountNum(sendUserResponseMessage.AccountNum);
							if (foundPlayer != null)
							{
								foundPlayer.LastDecision = sendUserResponseMessage.BetDecision;
								foundPlayer.responseReceived = true;
							}
							break;
						default:
							break;
					}
				}
				catch (Exception e)
				{
					Console.WriteLine("Something went wrong :/" + e.Message);
					WriteStreamMessage(e.ToString());
					break;
				}
			}

			Console.WriteLine("Shutting Down");
		}
		private static void StartGame(object source)
		{
			MainServerApp.Instance.startGameTimer.Change(Timeout.Infinite, Timeout.Infinite);
			FileLogger.Instance.Log("start game");

			Game.Instance.AddPlayer(new Player("Isobel"));
			Game.Instance.AddPlayer(new Player("James"));
			Game.Instance.PlayGame();
			FileLogger.Instance.Log(Game.Instance.WriteGame());

		}

		public override void OnPlayerTurn(int playerID)
		{
			RequestUserResponseMessage requestUserResponseMessage = new RequestUserResponseMessage();
			requestUserResponseMessage.AccountNum = playerID;
			string jsonString = JsonSerializer.Serialize(requestUserResponseMessage);
			WriteStreamMessage(jsonString);
		}

		public override void OnGameChanged()
		{
			TableUpdate();
		}
		public void TableUpdate()
		{
			LatestGameStateMessage lastestGameMessage = new LatestGameStateMessage();
			lastestGameMessage.GameID = Game.Instance.GameID;
			lastestGameMessage.Table = Game.Instance.table;
			lastestGameMessage.Winner = Game.Instance.Winner;
			string tablestring = JsonSerializer.Serialize(Game.Instance.table);
			string jsonString = JsonSerializer.Serialize(lastestGameMessage);
			WriteStreamMessage(jsonString);
		}

		public void WriteStreamMessage(string message)
		{
			sw.WriteLine(message);
			sw.Flush();
		}
	}


}
