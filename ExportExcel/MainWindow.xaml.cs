using System.Windows;


namespace ExportExcel
{
	/// <summary>
	/// MainWindow.xaml 的互動邏輯
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		Program program = new Program();

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			program.Export_AuditList();
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			program.Export_Utf8();
		}
	}
}

	
