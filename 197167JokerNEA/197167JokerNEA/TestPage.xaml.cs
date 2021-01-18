using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _197167JokerNEA
{
	/// <summary>
	/// Interaction logic for TestPage.xaml
	/// </summary>
	public partial class TestPage : Page
	{
		public TestPage()
		{
			InitializeComponent();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			object myobject = Application.Current.Resources["AceOfClubs"];
			object myobject2 = Resources["AceOfClubs"];

			ImageSource thesource = (ImageSource)Application.Current.Resources["AceOfClubs"];

			ImageSource isource = (ImageSource)Resources["AceOfClubs"];
			int breakHere = 1;
			myCard.Source = (ImageSource)Resources["AceOfDiamonds"];

		}
	}
}
