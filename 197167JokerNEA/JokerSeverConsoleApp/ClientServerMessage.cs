using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _197167JokerNEA
{
	public class ClientServerMessage
	{

		public enum MessageType
		{
			UserJoinRequest,
			JoinRequestAccepted,
			GameStateUpdateNotification,
			RequestGameState,
			LatestGameState,
			RequestUserResponse,
			SendUserResponce,
			UserQuit,
			ServerQuit,
		}

		public MessageType Type { get; set; }
		

	}

	class UserJoinRequestMessage : ClientServerMessage
	{
		public UserJoinRequestMessage()
		{
			Type = ClientServerMessage.MessageType.UserJoinRequest;

		}

		public User User { get; set; }
	}

	class JoinRequestAcceptedMessage : ClientServerMessage
	{
		public JoinRequestAcceptedMessage()
		{
			Type = ClientServerMessage.MessageType.JoinRequestAccepted;

		}

		public int AccountNum { get; set; }
		
	}
}