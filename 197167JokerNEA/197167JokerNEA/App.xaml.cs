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

			bool testsValid = TestHarness.TestRankings();
			application.InitializeComponent();
			application.Run();
			
			FileLogger.Instance.Close();
		}
	}

	
}
