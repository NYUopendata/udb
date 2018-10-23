using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace IP_Web.Models
{
    //用於QueryController之ComplexQuery() 連動下拉表單
    public class DataRepository
    {
        public List<SelectListItem> GetAreaName()
        {
            string strSql = "Select DATA_NAME, DATA_ID from SSYS_COMBOBOX_LIST Where DATA_TYPE = 'AREA'";
            ConnDB connObj = new ConnDB();
            DataTable dt = connObj.GetDataReader(strSql, "");
            DataRow drNew = dt.NewRow();
            drNew["DATA_ID"] = " ";
            drNew["DATA_NAME"] = "請選擇";
            dt.Rows.InsertAt(drNew, 0);
            //將查詢結果轉換成IEnumerable格式
            var result = ConverToAreaClass(dt);

            return result.ToList();
        }

        public List<SelectListItem> GetCityNames(string area_Selected)
        {
            string strSql = "Select DATA_NAME, DATA_ID from SSYS_COMBOBOX_LIST Where DATA_TYPE = 'CITY' And DATA_ID Like '%" + area_Selected + "%'";
            ConnDB connObj = new ConnDB();
            DataTable dt = connObj.GetDataReader(strSql, "");
            DataRow drNew = dt.NewRow();
            drNew["DATA_ID"] = " ";
            drNew["DATA_NAME"] = "請選擇";
            dt.Rows.InsertAt(drNew, 0);
            //將查詢結果轉換成IEnumerable格式
            var result = ConverToCityClass(dt);

            return result.ToList();
        }

        public List<SelectListItem> GetDISCIPLINE()
        {
            BaseBag DISCIPLINE = new BaseBag(@"SELECT DISTINCT DISCIPLINE_NAME, DISCIPLINE_ID
FROM SYS_DEP_CODE
WHERE DISCIPLINE_NAME NOT IN ('其他') ORDER BY DISCIPLINE_ID
", "", "DISCIPLINE_ID", "DISCIPLINE_NAME", "請選擇");
            DISCIPLINE.Bind();
            var result = DISCIPLINE.FecthListItem();

            return result.ToList();
        }

        public List<SelectListItem> GetClassName(string DISCIPLINE_ID)
        {
            BaseBag ClassName = new BaseBag(@"SELECT DISTINCT CLASS_NAME, CLASS_ID FROM SYS_DEP_CODE WHERE DISCIPLINE_ID LIKE '" + DISCIPLINE_ID + "%' ORDER BY CLASS_ID", "", "CLASS_ID", "CLASS_NAME", "請選擇");
            ClassName.Bind();
            var result = ClassName.FecthListItem();

            return result.ToList();
        }

        public IEnumerable<SelectListItem> ConverToAreaClass(DataTable dataTable)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                yield return new SelectListItem
                {
                    Text = row["DATA_NAME"].ToString(),
                    Value = row["DATA_ID"].ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> ConverToCityClass(DataTable dataTable)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                yield return new SelectListItem
                {
                    Text = row["DATA_NAME"].ToString(),
                    Value = row["DATA_ID"].ToString()
                };
            }
        }
    }
}