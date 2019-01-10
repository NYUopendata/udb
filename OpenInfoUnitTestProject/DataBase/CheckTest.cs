using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenData.Helpers;
using OpenInfoUnitTestProject.DataBase;

namespace Database.OpenInfoUnitTestProject
{
	public class CheckTest
	{
		public string checkdata()
		{
			//Bible Helperb = new Bible();

			//Helperb.funConnetDB("Check");

			var result="";
			
			string strSql = string.Format(@"select * from OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW");

			//DataTable dt = Helperb.GetDataSet(strSql).Tables[0];

			using (CheckDBDataContext obj =new CheckDBDataContext())
			{
				var data = (from a in obj.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
							select a).AsQueryable().ToList().Count();

				result = data.ToString();
			}

			//Helperb.QueryAsQueryable(strSql);



			//IEnumerable<DataRow> query =
			//from product in dt.AsEnumerable()
			//select product;

			//result = Helperb.ExecuteQuery(strSql);

			


			return result;
		}
	}
}
