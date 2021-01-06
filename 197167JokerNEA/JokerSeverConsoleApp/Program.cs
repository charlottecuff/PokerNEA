using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Timers;
using _197167JokerNEA;
using Timer = System.Timers.Timer;

namespace JokerSeverConsoleApp
{
	// State object for reading client data asynchronously  
	public class StateObject
	{
		// Size of receive buffer.  
		public const int BufferSize = 1024;

		// Receive buffer.  
		public byte[] buffer = new byte[BufferSize];

		// Received data string.
		public StringBuilder sb = new StringBuilder();

		// Client socket.
		public Socket workSocket = null;
	}

	public class AsynchronousSocketListener
	{
		// Thread signal.  
		public static ManualResetEvent allDone = new ManualResetEvent(false);

		public AsynchronousSocketListener()
		{
		}

		public static void StartListening()
		{
			// Establish the local endpoint for the socket.  
			// The DNS name of the computer  
			// running the listener is "host.contoso.com".  
			IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
			IPAddress ipAddress = ipHostInfo.AddressList[0];
			IPEndPoint localEndPoint = new IPEndPoint(ipAddress, 11000);

			// Create a TCP/IP socket.  
			Socket listener = new Socket(ipAddress.AddressFamily,
				SocketType.Stream, ProtocolType.Tcp);

			// Bind the socket to the local endpoint and listen for incoming connections.  
			try
			{
				listener.Bind(localEndPoint);
				listener.Listen(100);

				while (true)
				{
					// Set the event to nonsignaled state.  
					allDone.Reset();

					// Start an asynchronous socket to listen for connections.  
					Console.WriteLine("Waiting for a connection...");
					listener.BeginAccept(
						new AsyncCallback(AcceptCallback),
						listener);

					// Wait until a connection is made before continuing.  
					allDone.WaitOne();
				}

			}
			catch (Exception e)
			{
				Console.WriteLine(e.ToString());
			}

			Console.WriteLine("\nPress ENTER to continue...");
			Console.Read();

		}

		public static void AcceptCallback(IAsyncResult ar)
		{
			// Signal the main thread to continue.  
			allDone.Set();

			// Get the socket that handles the client request.  
			Socket listener = (Socket)ar.AsyncState;
			Socket handler = listener.EndAccept(ar);

			// Create the state object.  
			StateObject state = new StateObject();
			state.workSocket = handler;
			handler.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0,
				new AsyncCallback(ReadCallback), state);
		}

		public static void ReadCallback(IAsyncResult ar)
		{
			String content = String.Empty;

			// Retrieve the state object and the handler socket  
			// from the asynchronous state object.  
			StateObject state = (StateObject)ar.AsyncState;
			Socket handler = state.workSocket;

			// Read data from the client socket.
			int bytesRead = handler.EndReceive(ar);

			if (bytesRead > 0)
			{
				// There  might be more data, so store the data received so far.  
				state.sb.Append(Encoding.ASCII.GetString(
					state.buffer, 0, bytesRead));

				// Check for end-of-file tag. If it is not there, read
				// more data.  
				content = state.sb.ToString();
				if (content.IndexOf("<EOF>") > -1)
				{
					// All the data has been read from the
					// client. Display it on the console.  
					Console.WriteLine("Read {0} bytes from socket. \n Data : {1}",
						content.Length, content);
					// Echo the data back to the client.  
					Send(handler, content);
				}
				else
				{
					// Not all data received. Get more.  
					handler.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0,
					new AsyncCallback(ReadCallback), state);
				}
			}
		}
		private static void Send(Socket handler, String data)
		{
			// Convert the string data to byte data using ASCII encoding.  
			byte[] byteData = Encoding.ASCII.GetBytes(data);

			// Begin sending the data to the remote device.  
			handler.BeginSend(byteData, 0, byteData.Length, 0,
				new AsyncCallback(SendCallback), handler);
		}

		private static void SendCallback(IAsyncResult ar)
		{
			try
			{
				// Retrieve the socket from the state object.  
				Socket handler = (Socket)ar.AsyncState;

				// Complete sending the data to the remote device.  
				int bytesSent = handler.EndSend(ar);
				Console.WriteLine("Sent {0} bytes to client.", bytesSent);

				handler.Shutdown(SocketShutdown.Both);
				handler.Close();

			}
			catch (Exception e)
			{
				Console.WriteLine(e.ToString());
			}
		}

		static FileLogger fileLogger = new FileLogger("server");

		private static void StartGame(object source,ElapsedEventArgs e)
		{
			fileLogger.Log("start game");
		}

		class Program
		{
			static void Main(string[] args)
			{
				TcpListener listener = new TcpListener(System.Net.IPAddress.Any, 1302);
				Timer startGameTimer = new Timer(30000);
				startGameTimer.Elapsed+= StartGame;
				listener.Start();
				while (true)
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine("waiting for a connection...");
					TcpClient client = listener.AcceptTcpClient();
					NetworkStream stream = client.GetStream();
					StreamReader sr = new StreamReader(client.GetStream());
					StreamWriter sw = new StreamWriter(client.GetStream());
					try
					{
						byte[] buffer = new byte[1024];
						stream.Read(buffer, 0, buffer.Length);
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
						clientServerMessage = JsonSerializer.Deserialize<ClientServerMessage>(request);
						ClientServerMessage.MessageType messageType = clientServerMessage.Type;
						switch (messageType)
						{
							case ClientServerMessage.MessageType.UserJoinRequest:
								UserJoinRequestMessage userJoinRequestMessage = JsonSerializer.Deserialize<UserJoinRequestMessage>(request);
								Console.WriteLine("request recieved " + request);
								startGameTimer.Enabled = true;
								Thread.Sleep(5000);
								JoinRequestAcceptedMessage acceptedMessage = new JoinRequestAcceptedMessage();
								acceptedMessage.AccountNum = userJoinRequestMessage.User.AccountID;
								messageType = ClientServerMessage.MessageType.JoinRequestAccepted;
								string jsonString = JsonSerializer.Serialize(acceptedMessage);
								sw.WriteLine(jsonString);
								sw.WriteLine("connected to the server...");
								sw.Flush();
								break;
							default:
								break;
						}


					}
					catch (Exception e)
					{
						Console.WriteLine("Something went wrong :/");
						sw.WriteLine(e.ToString());
					}
				}

			}
		}


	}
}
