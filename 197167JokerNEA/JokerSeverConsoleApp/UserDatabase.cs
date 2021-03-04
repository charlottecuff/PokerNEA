using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _197167JokerNEA
{
	public class UserDatabase
	{
		private int AccountID { get; }
		private string UserName { get; }
		public string NickName { get; set; }
		private string Password { get; }
		private int TotalChips { get; }
		private int WinningPercentage { get; }
		private int NumOfGamesPlayed { get; }
		//this class will connect to the database at the start of the program.
		public UserDatabase(string username, string password)
		{
			this.UserName = username;
			this.Password = password;
		}
		public static void ReadAccountsDBTable()
		{
			String PokerDBStr = @"Data Source = DESKTOP-1DH5IQB\CCSQL; Initial Catalog = College Performance; Integrated Security =true;";
			DataTable accountsTable = new DataTable();
			using (SqlConnection PokerUsersConn = new SqlConnection(PokerDBStr))
			{
				using(SqlCommand retrieveAllUsers = new SqlCommand("SELECT (UserID, Passwords) FROM Accounts "))
				{
					PokerUsersConn.Open();
					SqlDataAdapter sda = new SqlDataAdapter();
				}
			}
		}

		static public bool CheckIfAccountExist(string userName, string password)
		{
			String pokerDBStr = @"Data Source = DESKTOP-1DH5IQB\CCSQL; Initial Catalog = poker; Integrated Security =true;";
			DataTable accountsTable = new DataTable();
			using(SqlConnection PokerUsersConn = new SqlConnection(pokerDBStr))
			{
				//using(SqlCommand )
				return false;
			}
		}

		public void UpdatePlayerStats()
		{

		}

		static public CreateUserResponseMessage.CreateUserResult CreateUserAccount(string username, string password, string email)
		{
			int count = 0;
			String pokerAccountsDBStr = @"Data Source = DESKTOP-1DH5IQB\CCSQL; Initial Catalog = Poker; Integrated Security =true;";
			using (SqlConnection pokerAccountsConn = new SqlConnection(pokerAccountsDBStr))
			{
				using (SqlCommand userCount = new SqlCommand("SELECT COUNT(*) FROM UserTable", pokerAccountsConn))
				{
					try
					{
						pokerAccountsConn.Open();
						count = (int)userCount.ExecuteScalar();
					
					}
					catch (SqlException ex)
					{
						string error_string = ex.ToString();
						return CreateUserResponseMessage.CreateUserResult.UnKnowError;
					}
				}
			}

			int userID = count + 1;

			

			using (SqlConnection pokerAccountsConn = new SqlConnection(pokerAccountsDBStr))
			{
				using (SqlCommand createUserAccount = new SqlCommand("INSERT INTO UserTable(UserID,Username, Password, Email, Chips)  VALUES (@val1, @val2, @val3,@val4, @val5)", pokerAccountsConn))
				{
					int chips = 500;
					createUserAccount.Parameters.AddWithValue("@Val1", userID);
					createUserAccount.Parameters.AddWithValue("@Val2", username);
					createUserAccount.Parameters.AddWithValue("@Val3", password);
					createUserAccount.Parameters.AddWithValue("@Val4", email);
					createUserAccount.Parameters.AddWithValue("@Val5", chips);
					try
					{
						pokerAccountsConn.Open();
						createUserAccount.ExecuteNonQuery();
						return CreateUserResponseMessage.CreateUserResult.Success;
					}
					catch (SqlException ex)
					{
						string errorString = ex.ToString();
						return CreateUserResponseMessage.CreateUserResult.UnKnowError;
					}
				}
			}
		}

		static public LogInResponseMessage.LogInUserResult LogInUser(string username, string password, ref int userID, ref int chips)
		{
			String pokerAccountsDBStr = @"Data Source = DESKTOP-1DH5IQB\CCSQL; Initial Catalog = Poker; Integrated Security =true;";
			DataTable userTable = new DataTable();
			using (SqlConnection pokerAccountConn = new SqlConnection(pokerAccountsDBStr))
			{
				using (SqlCommand listUsers = new SqlCommand("SELECT * FROM UserTable", pokerAccountConn))
				{
					pokerAccountConn.Open();
					SqlDataAdapter asd = new SqlDataAdapter(listUsers);
					asd.Fill(userTable);

					foreach (DataRow row in userTable.Rows)
					{
						string usernameInDB = Convert.ToString(row["Username"]);
						string passwordInDB = Convert.ToString(row["Password"]);
						if (username == usernameInDB &&
							password == passwordInDB)
						{
							userID = Convert.ToInt32(row["UserID"]);
							chips = Convert.ToInt32(row["Chips"]);
							return LogInResponseMessage.LogInUserResult.Success;
						}

					}
				}
			}

			return LogInResponseMessage.LogInUserResult.InvalidCredentials;
		}
	}
	
}
