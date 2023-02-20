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

		private void Button_Click_2(object sender, RoutedEventArgs e)
		{
			var path = @"\\140.125.235.232\OpenInfo\08_外部資料提供\線上\Link\研究";
			program.CreateList(path);
			path = @"\\140.125.235.232\OpenInfo\08_外部資料提供\線上\Link\校務";
			program.CreateList(path);
			path = @"\\140.125.235.232\OpenInfo\08_外部資料提供\線上\Link\財務";
			program.CreateList(path);
			path = @"\\140.125.235.232\OpenInfo\08_外部資料提供\線上\Link\教職";
			program.CreateList(path);
			path = @"\\140.125.235.232\OpenInfo\08_外部資料提供\線上\Link\學生";
			program.CreateList(path);

		}

		private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{

		}

		private void Button_Click_3(object sender, RoutedEventArgs e)
		{
   //         if ((bool)checkbox_all.IsChecked)            
			//	program.exportALLReport();
			//else
			//program.exportUniversityReport();


			MessageBox.Show("匯出完畢");
		}

        private void checkbox_stu1_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
			program.exportFirstStage();
        }
    }
}

	
