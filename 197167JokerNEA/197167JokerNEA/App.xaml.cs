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
		[STAThread]
		public static void Main()
		{
			var application = new App();
			FileLogger fileLogger = new FileLogger("main");
			Game game = new Game();
			game.AddPlayer(new Player("Bob"));
			game.AddPlayer(new Player("Jim"));
			game.AddPlayer(new Player("Fred"));
			game.PlayGame();
			fileLogger.Log(game.WriteGame());
			application.InitializeComponent();
			application.Run();
			fileLogger.Close();
		}
	}

	
}
