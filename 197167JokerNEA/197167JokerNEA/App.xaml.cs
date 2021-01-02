using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace _197167JokerNEA
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : Application
	{
		static public FileLogger fileLogger = new FileLogger("main");
		[STAThread]
		
		public static void Main()
		{
			var application = new App();

			bool testsValid = TestHarness.TestRankings();
			Game game = new Game();
			game.AddPlayer(new Player("James"));
			game.AddPlayer(new Player("Jim"));
			game.AddPlayer(new Player("Fred"));
			game.AddPlayer(new Player("Charlotte"));
			game.AddPlayer(new Player("Isobel"));
			game.AddPlayer(new Player("Erin"));
			game.PlayGame();
			fileLogger.Log(game.WriteGame());
			application.InitializeComponent();
			application.Run();
			fileLogger.Close();
		}
	}

	
}
