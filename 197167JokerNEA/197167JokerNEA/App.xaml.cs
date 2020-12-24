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
			Deck deck = new Deck();
			fileLogger.Log(deck.WriteDeck());
			deck.Shuffle();
			fileLogger.Log(deck.WriteDeck());
			application.InitializeComponent();
			application.Run();
			fileLogger.Close();
		}
	}

	
}
