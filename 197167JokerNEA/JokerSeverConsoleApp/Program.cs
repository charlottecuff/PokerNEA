using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;
using System.IO;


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
					string request = Encoding.ASCII.GetString(buffer, 0, recive);
					Console.ForegroundColor = ConsoleColor.Green;
					Console.WriteLine("request recieved " + request);
					sw.WriteLine("connect to the server...");
					sw.Flush();
				}catch(Exception e)
				{
					Console.WriteLine("Something went wrong :/");
					sw.WriteLine(e.ToString());
				}
			}

		}
	}
}
