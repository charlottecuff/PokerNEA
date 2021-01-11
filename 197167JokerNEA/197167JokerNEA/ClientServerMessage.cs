using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace _197167JokerNEA
{
	class ClientServerMessage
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

		public AccountPlayer AccountPlayer { get; set; }
	}
}