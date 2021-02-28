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

		static public bool CreateUserAccount(string username, string password, string email)
		{

			String pokerAccountsDBStr = @"Data Source = DESKTOP-1DH5IQB\CCSQL; Initial Catalog = Poker; Integrated Security =true;";

			using (SqlConnection pokerAccountsConn = new SqlConnection(pokerAccountsDBStr))
			{
				using (SqlCommand createUserAccount = new SqlCommand("INSERT INTO UserTable(Username, Password, Email)  VALUES (@val1, @val2, @val3,)", pokerAccountsConn))
				{
					createUserAccount.Parameters.AddWithValue("@Val1", username);
					createUserAccount.Parameters.AddWithValue("@Val2", password);
					createUserAccount.Parameters.AddWithValue("@Val3", email);

					try
					{
						pokerAccountsConn.Open();
						createUserAccount.ExecuteNonQuery();
						return true;
					}
					catch (SqlException ex)
					{
						string errorString = ex.ToString();
						return false;
					}
				}
			}
		}

		static public int GetUserID(string username, string password, string totalCoins)
		{
			return 0;
		}
	}
}
