using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;

using IP_Web.Service.Teacher.OpenData;
using System.Reflection;
using System.Web;
using OpenInfoUnitTestProject;
using IP_Web.Service.Student.OpenData;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Finance.OpenData;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.School.OpenData;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;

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

		private HEIPEntities HeipDb = new HEIPEntities();
		private IPEntities IpDb = new IPEntities();

		private void Button_Click(object sender, RoutedEventArgs e)
		{		
			//製作假的HttpContext
			HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			StatStudentService service = new StatStudentService();

			//new StatUniversityStudentService();
			//var FilterData = new StatUniversityStudentService().FilterExecuting("").ToList();
			//ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true));



			
			foreach (var item in IpDb.QA_OPENDATA_STAT_FORM_CURRENT_STATUS)
			{
				var FilterData = new AccountingBalanceSheetService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);

			};

				

		
		}


		//public void Fun_Sch_To_ExcelFile(string path)
		//{
		//	Fun_Excel_for_GemBox_v2(path, tb_s1_1.Text, "學1-1.正式學籍在學學生數");
		//	Fun_Excel_for_GemBox_v2(path, tb_s2_1.Text, "學2-1.畢業生");
		//	Fun_Excel_for_GemBox_v2(path, tb_s3_1.Text, "學3-1.境外學位生數及其在學比率(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s5.Text, "學5.日間學制本國學生出國進修交流人數(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s7.Text, "學7.修讀輔系人次(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s8.Text, "學8.修讀雙主修人次(系所)");
		//	//Fun_Excel_for_GemBox_v2(path, tb_s10.Text, "缺");
		//	Fun_Excel_for_GemBox_v2(path, tb_s12_1.Text, "學 12-1.新生註冊率(系所) ");
		//	Fun_Excel_for_GemBox_v2(path, tb_s12_2.Text, "學 12-2.新生註冊率(校、學制班別)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s_12_3.Text, "學 12-3.新生註冊率(校)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s_13_1.Text, "學 13-1.休學人數(系所)");//缺
		//	Fun_Excel_for_GemBox_v2(path, tb_s_13_2.Text, "學 13-2.休學人數(校、學制班別)");
		//	Fun_Excel_for_GemBox_v2(path, tb_s_14_1.Text, "學 14-1.退學人數(系所)");//缺
		//	Fun_Excel_for_GemBox_v2(path, tb_s_14_2.Text, "學 14-2.退學人數(校、學制班別))");
		//	Fun_Excel_for_GemBox_v2(path, tb_t_1_1.Text, "教 1-1.專任教師數(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_t_2_1.Text, "教 2-1.兼任教師數(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_t_4_1.Text, "教 4-1.專任教師每週授課時數(系所)");
		//	Fun_Excel_for_GemBox_v2(path, tb_t_4_2.Text, "教 4-2.專任教師每週授課時數(校)");//缺
		//	Fun_Excel_for_GemBox_v2(path, tb_t_8.Text, "教 8.專、兼任輔導人員數(校)");

		//	Fun_Excel_for_GemBox_v2(path, tb_sur_02.Text, "研 2.學校承接各單位資助「產學合作」計畫經費");

		//	Fun_Excel_for_GemBox_v2(path, tb_sch_9.Text, "校 9.提供一年級學生住宿人數及其比率(校)");
		//	Fun_Excel_for_GemBox_v2(path, tb_sch_11.Text, "校 11.學校以「自籌經費」提供學生之助學金額(校)");
		//	Fun_Excel_for_GemBox_v2(path, tb_f1_1.Text, "財 1-1.公立學校可用資金、本年度現金增減情形(校))");
		//	//Fun_Excel_for_GemBox_v2(path, tb_f1_2.Text, "財 1-2.私立學校可用資金、本學年現金增減情形(校)");//缺
		//	Fun_Excel_for_GemBox_v2(path, tb_f2.Text, "財 2.學雜費收入佔總收入比率(校)");
		//	Fun_Excel_for_GemBox_v2(path, tb_f3.Text, "財 3.負債佔資產比率(校)");

		//	MessageBox.Show("各表冊跑單excel輸出 finish");
		//}

		//private void Fun_Excel_for_GemBox_v2(string path)
		//{
		//	Db db = new Db();

		//	#region 各表冊表頭陣列         
		//	string[] sField_Stu1_1 = { "學1-1", "學1-1.正式學籍在學學生數", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "在學學生數小計", "在學學生數男", "在學學生數女" };
		//	//學2-1.畢業生 學院/學群 108年才會公佈先註解
		//	//string[] sField_Stu2_1 = { "學2-1","學2-1.畢業生", "學年度", "設立別", "學校類別", "學校名稱", "學院/學群", "系所名稱", "學制班別", "畢業生人數小計", "畢業生人數男", "畢業生人數女", "畢業生取得輔系資格人數小計", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女", "畢業生取得雙主修資格人數小計", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女" };
		//	string[] sField_Stu2_1 = { "學2-1", "學2-1.畢業生", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "畢業生人數小計", "畢業生人數男", "畢業生人數女" };
		//	string[] sField_Stu3_1 = { "學3-1", "學3-1.境外學位生數", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "境外學位生數小計", "境外學位生數男", "境外學位生數女"/*, "境外學位生數比例" */};
		//	string[] sField_Stu5 = { "學5", "學5.日間學制本國學生出國進修交流人數及其比例", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "區域別", "至少1學期(修讀學分)以上人數小計", "至少1學期(修讀學分)以上人數男", "至少1學期(修讀學分)以上人數女", "未滿1學期(修讀學分)以下人數小計", "未滿1學期(修讀學分)以下人數男", "未滿1學期(修讀學分)以下人數女" };
		//	string[] sField_Stu7 = { "學7", "學7.修讀輔系人次", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "修讀輔系人次小計", "修讀輔系人次男", "修讀輔系人次女" };
		//	string[] sField_Stu8 = { "學8", "學8.修讀雙主修人次", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "修讀雙主修人次小計", "修讀雙主修人次男", "修讀雙主修人次女" };
		//	string[] sField_Stu12_1 = { "學12-1", "學12-1.新生註冊率-以「校、系」統計率", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間/進修", "學制班別", "新生註冊率", "系所招生特色說明", "招生特色說明資訊網", "備註" };
		//	string[] sField_Stu12_2 = { "學12-2", "學12-2.新生註冊率-以「校、學制」統計", "學年度", "設立別", "學校類別", "學校名稱", "日間/進修", "學制班別", "新生註冊率", "各學制招生特色說明" };
		//	string[] sField_Stu12_3 = { "學12-3", "學12-3.新生註冊率-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "新生註冊率", "全校招生特色說明" };
		//	string[] sField_Stu13_1 = { "學13-1", "學13-1.休學人數-以「校、系」統計", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "性別", "學制班別", "在學學生數", "學期內新辦理休學人數小計", "學期內新辦理休學人數因病", "學期內新辦理休學人數因經濟困難", "學期內新辦理休學人數因學業成績", "學期內新辦理休學人數因志趣不合", "學期內新辦理休學人數因工作需求", "學期內新辦理休學人數因懷孕", "學期內新辦理休學人數因育嬰", "學期內新辦理休學人數其他", "至學期底總休學人數小計", "至學期底總休學人數因病", "至學期底總休學人數因經濟困難", "至學期底總休學人數因學業成績", "至學期底總休學人數因志趣不合", "至學期底總休學人數因工作需求", "至學期底總休學人數因懷孕", "至學期底總休學人數因育嬰", "至學期底總休學人數其他" };
		//	string[] sField_Stu13_2 = { "學13-2", "學13-2.休學人數-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "性別", "學制班別", "在學學生數", "學期內新辦理休學人數小計", "學期內新辦理休學人數因病", "學期內新辦理休學人數因經濟困難", "學期內新辦理休學人數因學業成績", "學期內新辦理休學人數因志趣不合", "學期內新辦理休學人數因工作需求", "學期內新辦理休學人數因懷孕", "學期內新辦理休學人數因育嬰", "學期內新辦理休學人數其他", "至學期底總休學人數小計", "至學期底總休學人數因病", "至學期底總休學人數因經濟困難", "至學期底總休學人數因學業成績", "至學期底總休學人數因志趣不合", "至學期底總休學人數因工作需求", "至學期底總休學人數因懷孕", "至學期底總休學人數因育嬰", "至學期底總休學人數其他" };
		//	string[] sField_Stu14_1 = { "學14-1", "學14-1.退學人數-以「校、系」統計", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "性別", "學制班別", "在學學生數", "退學人數小計", "退學人數因學業成績", "退學人數因操行成績", "退學人數因志趣不合", "退學人數因逾期未註冊", "退學人數因休學逾期未復學", "退學人數因懷孕", "退學人數因育嬰", "退學人數因病", "退學人數因工作需求", "退學人數其他" };
		//	string[] sField_Stu14_2 = { "學14-2", "學14-2.退學人數-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "性別", "學制班別", "在學學生數", "退學人數小計", "退學人數因學業成績", "退學人數因操行成績", "退學人數因志趣不合", "退學人數因逾期未註冊", "退學人數因休學逾期未復學", "退學人數因懷孕", "退學人數因育嬰", "退學人數因病", "退學人數因工作需求", "退學人數其他" };
		//	string[] sField_Tea1_1 = { "教1-1", "教1-1.專任教師數-以「校、系」統計", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "專任教師數教師總數總計", "專任教師數教師總數男", "專任教師數教師總數女", "專任教師數教授男", "專任教師數教授女", "專任教師數副教授男", "專任教師數副教授女", "專任教師數助理教授男", "專任教師數助理教授女", "專任教師數講師男", "專任教師數講師女", "專任教師數其他教師男", "專任教師數其他教師女", "專任助理教授以上人數總計", "專任助理教授以上人數男", "專任助理教授以上人數女", "專任講師以上人數總計", "專任講師以上人數男", "專任講師以上人數女" };
		//	string[] sField_Tea2_1 = { "教2-1", "教2-1.兼任教師數-以「校、系」統計", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "兼任教師數教師總數總計", "兼任教師數教師總數男", "兼任教師數教師總數女", "兼任教師數教授男", "兼任教師數教授女", "兼任教師數副教授男", "兼任教師數副教授女", "兼任教師數助理教授男", "兼任教師數助理教授女", "兼任教師數講師男", "兼任教師數講師女", "兼任教師數其他教師男", "兼任教師數其他教師女", "兼任助理教授以上人數總計", "兼任助理教授以上人數男", "兼任助理教授以上人數女", "兼任講師以上人數總計", "兼任講師以上人數男", "兼任講師以上人數女" };
		//	string[] sField_Tea4_1 = { "教4-1", "教4-1.專任教師每週授課時數-以「校、系」統計", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "專任教師平均每週授課時數教授", "專任教師平均每週授課時數教授副教授", "專任教師平均每週授課時數教授助理教授", "專任教師平均每週授課時數教授講師", "專任教師平均每週授課時數教授其他教師"/*, "專任教師平均每週授課時數教授小計"*/ };
		//	string[] sField_Tea4_2 = { "教4-2", "教4-2.專任教師每週授課時數-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "專任教師平均每週授課時數教授", "專任教師平均每週授課時數教授副教授", "專任教師平均每週授課時數教授助理教授", "專任教師平均每週授課時數教授講師", "專任教師平均每週授課時數教授其他教師"/*, "專任教師平均每週授課時數教授小計" */};
		//	string[] sField_Tea8 = { "教8", "教8.專、兼任輔導人員數-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "輔導人員數專任", "輔導人員數兼任", "就業輔導人員數專任", "就業輔導人員數兼任" };
		//	//string[] sField_Sur2 = { "研2","研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額", "學年度", "設立別", "學校類別", "學校名稱", "專任教師數", "學校承接「產學合作」計畫經費小計", "學校承接「產學合作」計畫經費政府部門資助", "學校承接「產學合作」計畫經費企業部門資助", "學校承接「產學合作」計畫經費其他單位資助", "專任教師每師平均承接「產學合作」計畫經費" };
		//	string[] sField_Sur2 = { "研2", "研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額", "學年度", "設立別", "學校類別", "學校名稱", "專任教師數", "學校承接「產學合作」計畫經費小計", "學校承接「產學合作」計畫經費政府部門資助", "學校承接「產學合作」計畫經費企業部門資助", "學校承接「產學合作」計畫經費其他單位資助", "專任教師每師平均承接「產學合作」計畫經費" };
		//	string[] sField_Sch9 = { "校9", "校9.提供一年級學生住宿人數及其比率", "學年度", "設立別", "學校類別", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)", "一年級學生實際住宿情形自有宿舍住宿人數小計(B)", "一年級學生實際住宿情形自有宿舍住宿人數男", "一年級學生實際住宿情形自有宿舍住宿人數女", "一年級學生實際住宿情形學校租賃宿舍住宿人數小計(C)", "一年級學生實際住宿情形學校租賃宿舍住宿人數男", "一年級學生實際住宿情形學校租賃宿舍住宿人數女", "學校提供一年級學生住宿之比率D=(B+C)/A" };
		//	string[] sField_Sch11 = { "校11", "校11.學校以「自籌經費」提供學生之助學金額", "學年度", "設立別", "學校類別", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠", "工讀助學金", "研究生獎助學金" };
		//	string[] sField_Fin1_1 = { "財1-1", "財 1-1.公立學校可用資金、本年度現金增減情形(校)", "學年度", "設立別", "學校類別", "學校名稱", "公立學校可用資金", "業務活動之淨現金流入(出)", "投資活動之淨現金流入(出)", "融資活動之淨現金流入(出)", "小計" };
		//	string[] sField_Fin1_2 = { "財1-2", "財 1-2.私立學校可用資金、本學年現金增減情形(校)", "學年度", "設立別", "學校類別", "學校名稱", "私立學校可用資金", "業務活動之淨現金流入(出)", "投資活動之淨現金流入(出)", "融資活動之淨現金流入(出)", "小計" };
		//	string[] sField_Fin2 = { "財2", "財2.學雜費收入佔總收入比率-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "學雜費收入", "業務總收入(總收入)", "學雜費收入占總收入之比率" };
		//	string[] sField_Fin3 = { "財3", "財3.負債佔資產比率-以「校」統計", "學年度", "設立別", "學校類別", "學校名稱", "負債金額", "總資產金額", "負債占總資產比率" };

		//	var dic = new Dictionary<string[], string>();
		//	//表頭dic(string[] ,sql)
		//	dic.Add(sField_Stu1_1, tb_s1_1.Text);
		//	dic.Add(sField_Stu2_1, tb_s2_1.Text);
		//	dic.Add(sField_Stu3_1, tb_s3_1.Text);
		//	dic.Add(sField_Stu5, tb_s5.Text);
		//	dic.Add(sField_Stu7, tb_s7.Text);
		//	dic.Add(sField_Stu8, tb_s8.Text);
		//	dic.Add(sField_Stu12_1, tb_s12_1.Text);
		//	dic.Add(sField_Stu12_2, tb_s12_2.Text);
		//	dic.Add(sField_Stu12_3, tb_s_12_3.Text);
		//	dic.Add(sField_Stu13_1, tb_s_13_1.Text);
		//	dic.Add(sField_Stu13_2, tb_s_13_2.Text);
		//	dic.Add(sField_Stu14_1, tb_s_14_1.Text);
		//	dic.Add(sField_Stu14_2, tb_s_14_2.Text);
		//	dic.Add(sField_Tea1_1, tb_t_1_1.Text);
		//	dic.Add(sField_Tea2_1, tb_t_2_1.Text);
		//	dic.Add(sField_Tea4_1, tb_t_4_1.Text);
		//	dic.Add(sField_Tea4_2, tb_t_4_2.Text);
		//	dic.Add(sField_Tea8, tb_t_8.Text);
		//	dic.Add(sField_Sur2, tb_sur_02.Text);
		//	dic.Add(sField_Sch9, tb_sch_9.Text);
		//	dic.Add(sField_Sch11, tb_sch_11.Text);
		//	dic.Add(sField_Fin1_1, tb_f1_1.Text);
		//	//dic.Add(sField_Fin1_2, tb_f1_2.Text);
		//	dic.Add(sField_Fin2, tb_f2.Text);
		//	dic.Add(sField_Fin3, tb_f3.Text);
		//	#endregion

		//	string[] sSheet_Field;
		//	string sTableSql = "";


		//	//讀入校
		//	//string str_Sql_Sch = "select top(5) University_ID,University_Name from Tbl_Student_01 group by [University_ID],[University_Name]";
		//	//驗資料一校
		//	//string str_Sql_Sch = "select top(10) University_ID,UNIVERSITY_NAME from HEIP_DB.[HEIP].[dbo].OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW group by [UNIVERSITY_ID],[UNIVERSITY_NAME]";
		//	string str_Sql_Sch = "select University_ID,UNIVERSITY_NAME from HEIP_DB.[HEIP].[dbo].OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW group by [UNIVERSITY_ID],[UNIVERSITY_NAME]";
		//	string University_ID = "", University_Name = "", save_path = "";

		//	DataTable dt_sch = new DataTable();
		//	dt_sch = db.TableData(str_Sql_Sch).Tables[0];

		//	foreach (DataRow dr in dt_sch.Rows)
		//	{
		//		University_ID = dr["UNIVERSITY_ID"].ToString();
		//		University_Name = dr["UNIVERSITY_NAME"].ToString();

		//		SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");
		//		ExcelWorksheet obj_Worksheet;
		//		ExcelFile obj_Exel = new ExcelFile();

		//		foreach (var item in dic)
		//		{
		//			sSheet_Field = item.Key;
		//			sTableSql = item.Value;

		//			string str_Sql_Set = sTableSql + " where University_ID=" + "'" + University_ID + "'";

		//			//丟入表冊語法
		//			DataTable dt = new DataTable();
		//			dt = db.TableData(str_Sql_Set).Tables[0];

		//			//show table_defaultView
		//			this.dataGrid.ItemsSource = db.TableData(str_Sql_Set).Tables[0].DefaultView;

		//			//string[] sField_1_1 = { "學1-1.正式學籍在學學生數", "x", "x", "ss" };

		//			var ExcelField = sSheet_Field;

		//			//設定[工作表名稱]
		//			obj_Worksheet = obj_Exel.Worksheets.Add(ExcelField[0]);//陣列第一項為工作表名 ex.{ "學1-1", "x", "x", "ss" };

		//			//輸出至sheet
		//			obj_Worksheet.InsertDataTable(dt, new InsertDataTableOptions()
		//			{
		//				ColumnHeaders = false, //db表頭,對應title時會開啟
		//				StartRow = 2, //第一行
		//							  //StartColumn=1 //第一列
		//			});


		//			//foreach (DataRow drx in dt.Rows)
		//			//{
		//			//    object[] objData = drx.ItemArray;
		//			//    for (int i = 0; i < objData.Length; i++)
		//			//    {   
		//			//        var val = objData[i].ToString();

		//			//        if (val.GetType() !=typeof(string))
		//			//        {
		//			//            string formatDt = string.Format("{0:#,##0.#####}", val);
		//			//            val = formatDt;                              
		//			//            objData[i] = val.ToString();                             
		//			//        }
		//			//    }                      

		//			//}



		//			//財務面加,
		//			//string.Format("{0:#,##0.#####}", item.D_7_COUNT)

		//			for (int i = 2; i < ExcelField.Length; i++)
		//			{
		//				//設定表頭欄位名稱                   
		//				obj_Worksheet.Cells[1, i - 2].Value = ExcelField[i];

		//			}

		//			CellStyle style = new CellStyle();

		//			//設置邊框
		//			//style.Borders.SetBorders(MultipleBorders.Outside, Color.Black,);

		//			//obj_Worksheet.Cells.GetSubrange("A5", "I24").Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, LineStyle.Double);
		//			//obj_Worksheet.Cells.GetSubrange("A3", "G4").Style.Borders.SetBorders(MultipleBorders.Vertical | MultipleBorders.Top, Color.Black, LineStyle.Double);
		//			//obj_Worksheet.Cells.GetSubrange("A5", "H14").Style.Borders.SetBorders(MultipleBorders.Bottom | MultipleBorders.Right, Color.Black, LineStyle.Double);





		//			////表頭首欄儲存格                   
		//			//CellRange headrange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, dt.Columns.Count);
		//			//headrange.Value = ExcelField[1];
		//			//headrange.Merged = true;

		//			//表冊詳細名稱                   
		//			CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, dt.Columns.Count);
		//			trange.Value = ExcelField[1];
		//			trange.Merged = true;
		//			trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);



		//			//style
		//			//CellRange cr = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, iEnds_Row - 2);
		//			//cr = obj_Worksheet.Cells.GetSubrange("I2", "L8");

		//			//cr = obj_Exel.Worksheets[0].Cells.GetSubrange("F10:J16");




		//			#region 統計說明

		//			//統計說明
		//			int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0;

		//			//插入一列空白列
		//			//obj_Worksheet.Rows[iEnd_Row + 1].InsertEmpty(1);

		//			iStats_Row = dt.Rows.Count + 2;
		//			iEnds_Row = dt.Rows.Count + 2;


		//			string[] arStats_Items = new string[] {" "
		//											  , "統計說明："
		//											  , "1."
		//											  , "2."
		//											  , "4."
		//											  , "5."
		//											  , "6."};

		//			//丟Fun_Statistical 函式取得該表統計說明 ex.sSheet_Field[0]=學1-1
		//			arStats_Items = Fun_Statistical(sSheet_Field[0]);

		//			for (int i = 0; i < arStats_Items.Length; i++)
		//			{
		//				//列是變動值
		//				iStart_Row = iStats_Row + i;
		//				int iEnds_Colum = dt.Columns.Count;

		//				//合併儲存格                   
		//				CellRange range = obj_Worksheet.Cells.GetSubrangeAbsolute(iStart_Row, 0, iStart_Row, iEnds_Colum);
		//				range.Value = arStats_Items[i];
		//				range.Merged = true;
		//				range.Style.WrapText = true;

		//				range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);

		//			}
		//			#endregion

		//			#region 格式：自動欄寬
		//			//自動欄寬
		//			int columnCount = obj_Worksheet.CalculateMaxUsedColumns();

		//			for (int columnIndex = 0; columnIndex < columnCount; ++columnIndex)

		//				obj_Worksheet.Columns[columnIndex].AutoFit();
		//			#endregion


		//			#region 格式：單雙行顏色 、固定欄寬、凍結窗格
		//			//表格顯示單、雙行顏色
		//			for (int xlCol = 0; xlCol < dt.Columns.Count; xlCol++)
		//			{
		//				for (int xlRow = 0; xlRow < dt.Rows.Count + 1; xlRow++)
		//				{
		//					//外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
		//					obj_Worksheet.Cells[xlRow + 1, xlCol].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);

		//					//偶數行換色
		//					if (xlRow > 1 && xlRow % 2 == 0)
		//					{
		//						//obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetGradient(GradientShadingStyle.HorizontalHigh, SpreadsheetColor.FromName(ColorName.Blue), SpreadsheetColor.FromName(ColorName.Yellow));
		//						obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
		//					}

		//					//積數行換色
		//					else if (xlRow > 1 && xlRow % 2 != 0)
		//					{
		//						obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
		//					}

		//					else if (xlRow == 1)
		//					{
		//						obj_Worksheet.Cells[xlRow, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
		//					}

		//				}

		//				//凍結窗格Freeze or Split Panes
		//				obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", GemBox.Spreadsheet.PanePosition.BottomLeft);




		//				//固定欄寬
		//				int iColText = obj_Worksheet.Columns[xlCol].Width;
		//				int iColSize = 25 * 256;
		//				int iColLSize = 110 * 256;

		//				if (iColText > iColLSize)
		//				{
		//					obj_Worksheet.Columns[xlCol].Width = 110 * 256;
		//					obj_Worksheet.Columns[xlCol].Style.WrapText = true;
		//				}
		//				else if (iColText > iColSize && iColText < iColLSize)
		//				{
		//					obj_Worksheet.Columns[xlCol].Width = 25 * 256;
		//					obj_Worksheet.Columns[xlCol].Style.WrapText = true;
		//				}
		//				else
		//				{
		//					obj_Worksheet.Columns[xlCol].Style.WrapText = true;
		//					obj_Worksheet.Columns[xlCol].AutoFit();
		//				}
		//			}
		//			#endregion


		//			#region 處理財務面千分位問題、比率%數
		//			if (ExcelField[0].Contains("財"))
		//			{
		//				if (ExcelField[0] == "財2" || ExcelField[0] == "財3")
		//				{
		//					obj_Worksheet.Cells[2, 6].Style.NumberFormat = "#,##0.00###" + "\"%\"";
		//				}
		//				else
		//				{
		//					for (int ix = 3; ix < obj_Worksheet.Rows.Count; ix++)
		//					{
		//						obj_Worksheet.Columns[ix].Style.NumberFormat = "#,##0.00###";
		//						obj_Worksheet.Columns[ix].AutoFit();
		//					}
		//				}

		//			}
		//			else
		//			{
		//				for (int ix = 3; ix < obj_Worksheet.Rows.Count; ix++)
		//					obj_Worksheet.Columns[ix].Style.NumberFormat = "#,##0";

		//			}

		//			#endregion



		//			//  ExcelCell sourceCell = obj_Worksheet.Cells[ix, 0];

		//			//obj_Worksheet.Cells[ix, 2].Value = sourceCell.Value == null ? null : sourceCell.Value.ToString();
		//			// obj_Worksheet.Cells[2, 5].Value = sourceCell.Style.NumberFormat = "{0:#,##0.#####}";
		//			//obj_Worksheet.Columns[5].Style.NumberFormat = "#,##0.00";
		//			//obj_Worksheet.Columns[5].Style.NumberFormat = "0:#,##0.#####";

		//			//obj_Worksheet.Cells[ix, 4].Value = sourceCell.GetFormattedValue();

		//			//for (int xlRow = 0; xlRow < dt.Rows.Count + 1; xlRow++)
		//			//{
		//			//    for (int xxlCol = 0; xxlCol < dt.Columns.Count; xxlCol++)
		//			//    {

		//			//        if (ExcelField[0] == "研2")
		//			//        {

		//			//            Type Field_Type = obj_Worksheet.Cells[xlRow, xxlCol].Value.GetType();
		//			//            var Field_Value = obj_Worksheet.Cells[xlRow, xxlCol].Value;
		//			//            MessageBox.Show(xlRow + "," + xxlCol + "=" + Field_Value);
		//			//            if (Field_Type != typeof(string))
		//			//            {
		//			//                obj_Worksheet.Cells[xlRow, xxlCol].Value = string.Format("{0:#,##0.#####}", Field_Value);
		//			//            }
		//			//        }
		//			//    }
		//			//}                                            




		//			//save_path = path + @"\" + University_Name + @"\";
		//			save_path = path + @"\";
		//			System.IO.Directory.CreateDirectory(save_path);



		//			obj_Exel.Save(save_path + University_Name + ".xlsx");
		//			//

		//		}
		//		//MessageBox.Show("各表冊跑sheet輸出 finish");
		//	}
		//}		
	}

	public static class GenerateExcel
		{
			public static ExcelFile EntityToExcel<T>(this IEnumerable<T> enum_Object, string[] sheet_header, string[] columnList, string Table_Name, string[] Statistical,string University_Name)
			{
				var ExcelField = sheet_header;
				int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0; 
				var strLength = 0;

				GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
				ExcelFile obj_Exel = new ExcelFile();
				ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add(Table_Name);
				List<int> propertyIndices = new List<int>();
				for (int i = 1; i < ExcelField.Length; i++)
				{
					obj_Worksheet.Cells[1, i - 1].Value = ExcelField[i];
					///標題列顏色
					obj_Worksheet.Cells[1, i - 1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
					obj_Worksheet.Cells[1, i - 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
					propertyIndices.Add(i - 1);
				}
				///表冊詳細名稱合併欄位
				CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, columnList.Length - 1);
				trange.Value = ExcelField[0];
				trange.Merged = true;
				trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
				///凍結窗格
				obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);
				///標題列顏色
				//obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
				int currentRow = 2;


				Stopwatch s = new Stopwatch();
				s.Start();
				#region 資料列
			

				foreach (T tRow in enum_Object)
				{
				//PropertyInfo[] properties = tRow.GetType().GetProperties();
				int currentColumn = 0;
				try
					{
						foreach (string column in columnList)
						{
							obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = tRow.GetType().InvokeMember(column, BindingFlags.GetProperty, null, tRow, null);
							//外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
							obj_Worksheet.Cells[currentRow, currentColumn].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);


							Int64 cellValue;
							decimal dotcellValue;
							var cell = "";//20180427 加入改判斷cellvalue 值，因null異常

							if (obj_Worksheet.Cells[currentRow, currentColumn].Value is null)
							{
								cell = "";
							}
							else
							{
								cell = obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();

								//若為燈號欄位將cell值轉換顏色
								if (column.IndexOf("LIGHT") > 0)
								{
									var color = cell; //ex:color = "blue";								
									obj_Worksheet.Cells[currentRow, currentColumn].Value = "●";
									obj_Worksheet.Cells[currentRow, currentColumn].Style.Font.Color = Color.FromName(color);
								}
							}

							////自動欄寬
							//strLength = cell.Length;
							//if (strLength > 80)
							//{
							//	obj_Worksheet.Columns[currentColumn].AutoFit(strLength, obj_Worksheet.Rows[currentRow], obj_Worksheet.Rows[obj_Worksheet.Rows.Count]);
							//}


							if (Int64.TryParse(cell, out cellValue))
								obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
							//處理千分位
							else
							{
								if (decimal.TryParse(cell, out dotcellValue))
								{
									if (sheet_header[currentColumn + 1].Contains("千元"))
									{
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.000#####";
									}

									else if (sheet_header[0].Contains("國立學校財務相關比率") /*|| sheet_header[0].Contains("私立學校財務相關比率")*/)
									{
										if (sheet_header[currentColumn + 1].Contains("比率"))
										{
											obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";
											obj_Worksheet.Cells[currentRow, currentColumn].Value = obj_Worksheet.Cells[currentRow, currentColumn].Value + "%";
										}

									}

									else
									{
										if (dotcellValue.ToString().Contains(".00"))
										{
											obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = Convert.ToInt32(dotcellValue);
											obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
										}
										else
											obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";

										// var xxs =obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
									}

								}
							}
							//偶數行換色與積數行換色
							if (currentRow % 2 == 0)
							{
								obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
							}
							else
							{
								obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
							}
							//固定欄寬
							int iColText = obj_Worksheet.Columns[currentColumn].Width;
							int iColSize = 35 * 256;
							int iColLSize = 110 * 256;

							if (iColText > iColLSize)
							{
								obj_Worksheet.Columns[currentColumn].Width = 110 * 256;
								obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
							}
							else if (iColText > iColSize && iColText < iColLSize)
							{
								obj_Worksheet.Columns[currentColumn].Width = 35 * 256;
								obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
							}

							currentColumn++;

						}
					}
					catch (Exception ex)
					{
						var result = ex.Message.ToString();

					}

					currentRow++;
				}

				#endregion

				//int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
				//for (int i = 0; i < columnCount; i++)
				//    obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);
				s.Stop();
				var e = string.Format("Worksheet Create Row It takes {0}", s.Elapsed.ToString());
				Trace.WriteLine(e);
				s.Reset();
				iStats_Row = enum_Object.Count() + 2;
				iEnds_Row = enum_Object.Count() + 2;
				#region 統計說明
				string[] arStats_Items = Statistical;
				for (int i = 0; i < arStats_Items.Length; i++)
				{
					//列是變動值
					iStart_Row = iStats_Row + i;
					int iEnds_Colum = columnList.Length - 1;

					//合併儲存格                   
					CellRange range = obj_Worksheet.Cells.GetSubrangeAbsolute(iStart_Row, 0, iStart_Row, iEnds_Colum);
					range.Value = arStats_Items[i];
					range.Merged = true;

					//邊線
					range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
					range.Style.WrapText = true;

				}

			var path = @"H:\Export";
			var save_path = path + @"\"+ University_Name + @"\";
			
			System.IO.Directory.CreateDirectory(save_path);

			obj_Exel.Save(save_path + Table_Name + ".xlsx");
			#endregion
			return obj_Exel;

			
			}
		}
}
