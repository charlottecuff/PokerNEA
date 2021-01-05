using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using _197167JokerNEA;

namespace JokerSeverConsoleApp
{
	class Program
	{
		static void Main(string[] args)
		{
			
			
			TcpListener listener = new TcpListener(System.Net.IPAddress.Any, 1302);
			listener.Start();
			while(true)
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
					foreach(byte b in buffer)
					{
						if(b!=0)
						{
							recive++;
						}
					}
					Console.ForegroundColor = ConsoleColor.Green;
					string request = Encoding.ASCII.GetString(buffer, 0, recive);
					ClientServerMessage clientServerMessage = new ClientServerMessage();
					clientServerMessage = JsonSerializer.Deserialize<ClientServerMessage>(request);
					ClientServerMessage.MessageType messageType = clientServerMessage.Type; 
					switch(messageType)
					{
						case ClientServerMessage.MessageType.UserJoinRequest:
							UserJoinRequestMessage userJoinRequestMessage = JsonSerializer.Deserialize<UserJoinRequestMessage>(request);
							Console.WriteLine("request recieved " + request);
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
					
					
				}catch(Exception e)
				{
					Console.WriteLine("Something went wrong :/");
					sw.WriteLine(e.ToString());
				}
			}

		}
	}
}
