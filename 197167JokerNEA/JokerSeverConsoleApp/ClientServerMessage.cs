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
			ConnectToServer,
			ConnectionAccepted,
			UserJoinRequest,
			JoinRequestAccepted,
			GameStateUpdateNotification,
			RequestGameState,
			LatestGameState,
			RequestUserResponse,
			SendUserResponse,
			UserQuit,
			ServerQuit,
			CreateUserRequest,
			CreateUserResponse,
			LogInRequest,
			LogInResponse,
		}

		public MessageType Type { get; set; }
		

	}
	class ConnectToServerMessage : ClientServerMessage
	{
		public ConnectToServerMessage()
		{
			Type = ClientServerMessage.MessageType.ConnectToServer;

		}

		public int DeviceID { get; set; }
	}

	class ConnectionAcceptedMessage : ClientServerMessage
	{
		public ConnectionAcceptedMessage()
		{
			Type = ClientServerMessage.MessageType.ConnectionAccepted;

		}

		public int DeviceID { get; set; }
	}

	class UserJoinRequestMessage : ClientServerMessage
	{
		public UserJoinRequestMessage()
		{
			Type = ClientServerMessage.MessageType.UserJoinRequest;

		}

		public AccountPlayer AccountPlayer { get; set; }
	}

	class JoinRequestAcceptedMessage : ClientServerMessage
	{
		public JoinRequestAcceptedMessage()
		{
			Type = ClientServerMessage.MessageType.JoinRequestAccepted;

		}

		public int AccountNum { get; set; }
		
	}

	class GameStateUpdateNotificationMessage : ClientServerMessage
	{
		public GameStateUpdateNotificationMessage()
		{
			Type = ClientServerMessage.MessageType.GameStateUpdateNotification;

		}

		public int GameID { get; set; }

	}
	class RequestGameStateMessage : ClientServerMessage
	{
		public RequestGameStateMessage()
		{
			Type = ClientServerMessage.MessageType.RequestGameState;

		}

		public int GameID { get; set; }

	}
	class LatestGameStateMessage : ClientServerMessage
	{
		public LatestGameStateMessage()
		{
			Type = ClientServerMessage.MessageType.LatestGameState;

		}

		public int GameID { get; set; }

		public Player Winner { get; set; }

		public Table Table { get; set; }


	}

	class RequestUserResponseMessage : ClientServerMessage
	{
		public RequestUserResponseMessage()
		{
			Type = ClientServerMessage.MessageType.RequestUserResponse;

		}

		public int AccountNum { get; set; }

	}

	class CreateUserRequestMessage : ClientServerMessage
	{
		public CreateUserRequestMessage()
		{
			Type = ClientServerMessage.MessageType.CreateUserRequest;

		}

		public String Username { get; set; }
		public String Password { get; set; }
		public String Email { get; set; }

	}


	class SendUserResponseMessage : ClientServerMessage
	{
		public SendUserResponseMessage()
		{
			Type = ClientServerMessage.MessageType.SendUserResponse;

		}

		public Player.BetDecision BetDecision { get; set; }
		public int AccountNum { get; set; }
	}

	public class CreateUserResponseMessage : ClientServerMessage
	{
		public enum CreateUserResult
		{
			Success,
			UnKnowError,
			UsernameAlreadyExist,
			AccountAlreadyExist,
			PasswordToWeak,
			PasswordDontMatch
		}

		public CreateUserResponseMessage()
		{
			Type = ClientServerMessage.MessageType.CreateUserResponse;

		}

		public string Email { get; set; }

		public string Username { get; set; }

		public string Password { get; set; }

	}

	class LogInRequestMessage : ClientServerMessage
	{
		public LogInRequestMessage()
		{
			Type = ClientServerMessage.MessageType.LogInRequest;

		}

		public string  Username { get; set; }
		public string Password { get; set; }
	}

	public class LogInResponseMessage : ClientServerMessage
	{
		public enum LogInUserResult
		{
			Success,
			InvalidCredentials,
		}
		public LogInResponseMessage()
		{
			Type = ClientServerMessage.MessageType.LogInResponse;

		}

		public string Username { get; set; }
		public string Password { get; set; }
		public int Chips { get; set; }
		public int UserID { get; set; }
	}
}