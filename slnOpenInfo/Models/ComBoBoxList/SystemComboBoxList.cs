using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Models.ComBoBoxList
{
    public sealed class SystemComboBoxList
    {
        public static SelectList GetUniversityTypeList()
        {
            string[] allowedUniversityType = new[] { "Reg", "Tech", "Rel" };
            ISysComboBoxListService ComboBoxList = new SysComboBoxListService();
            var universityTypeList = ComboBoxList.GetDataTypeList("UNIVERSITY_TYPE").Where(x => allowedUniversityType.Contains(x.DATA_ID))
                .Select(c => new { c.DATA_ID, c.DATA_NAME }).ToList();
            return new SelectList(universityTypeList, "DATA_ID", "DATA_NAME");
        }

        public static SelectList GetBuildTypeList()
        {
            ISysComboBoxListService ComboBoxList = new SysComboBoxListService();
            var universityTypeList = ComboBoxList.GetDataTypeList("BUILD_TYPE")
                .Select(c => new { DATA_ID = c.DATA_ID.ToUpper(), DATA_NAME = c.DATA_NAME == "公立(含市立)" ? "公立" : c.DATA_NAME }).ToList();
            return new SelectList(universityTypeList, "DATA_ID", "DATA_NAME");
        }

        public static SelectList GetGenderList(bool isKeySameName = false)
        {
            ISysComboBoxListService ComboBoxList = new SysComboBoxListService();
            var universityTypeList = ComboBoxList.GetDataTypeList("GENDER").Select(c => new { c.DATA_ID, c.DATA_NAME }).ToList();
            return new SelectList(universityTypeList, isKeySameName ? "DATA_NAME" : "DATA_ID", "DATA_NAME");
        }

        public static SelectList GetCountyList()
        {
            HashSet<string> countyId = new HashSet<string>() { "N1", "N2", "N3", "N4", "N5", "N6", "N7", "M1", "M2", "M3", "M4", "S1", "S2", "S3", "S4" , "S5" , "E2" ,"E1", "E4" ,"O1","O2","O3"};
            ISysComboBoxListService ComboBoxList = new SysComboBoxListService();
            var countyList = ComboBoxList.GetDataTypeList("CITY").Where(x=> countyId.Contains(x.DATA_ID)).OrderBy(x=>x.SORTING_CODE)
                .Select(c => new { c.DATA_ID, c.DATA_NAME }).ToList();
            return new SelectList(countyList, "DATA_ID", "DATA_NAME");
        }

		public static SelectList GetAreaNationList()
		{
			List<AreaNationViewModel> AreaNationList;
			using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("OPENDATA_AREA_NATION__REPORT_VIEW"))
			{
				var q = (from a in db.OPENDATA_AREA_NATION__REPORT_VIEW select a).ToList();
				var query = (from area in db.OPENDATA_AREA_NATION__REPORT_VIEW
                             where !area.NATION_CHT_NAME.Contains("...")
                             select new AreaNationViewModel
							 {
								 AREA_ID = area.AREA_ID,
								 AREA_NAME = area.AREA_CHT_NAME,
							 }).Distinct().AsNoTracking();
				AreaNationList = query.ToList();
				db.Dispose();
			}
			return new SelectList(AreaNationList, "AREA_ID", "AREA_NAME");
		}

        public static SelectList GetPreparedByList()
        {
            var query = new Dictionary<string, string>()
            {
                { "In", "編制內" },
                { "Out", "編制外" },
            }.Select(X => new{ DATA_NAME = X.Value, DATA_ID = X.Key }).ToList();

            return new SelectList(query, "DATA_ID", "DATA_NAME");
            //return query;
        }

        public static SelectList GetAgeRangeList()
        {
            var query = new Dictionary<int, string>()
            {
                { 2500, "未滿25歲" },
                { 2530, "25歲至未滿30歲" },   { 3035, "30歲至未滿35歲" },
                { 3540, "35歲至未滿40歲" },   { 4045, "40歲至未滿45歲" },
                { 4550, "45歲至未滿50歲" },   { 5055, "50歲至未滿55歲" },
                { 5560, "55歲至未滿60歲" },   { 6065, "60歲至未滿65歲" },
                { 6500, "65歲以上" },
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }
        public static SelectList GetTimeTypeList()
        {
            var query = new Dictionary<string, string>()
            {
                { "日間", "日間" },
                { "夜間", "夜間" },
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }

        public static SelectList GetDegreeList()
        {
            var query = new Dictionary<string, string>()
            {
                { "D", "博士" },{ "M", "碩士" },
                { "B", "學士" }, { "B1", "副學士" },
                { "O", "其他" }
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }

        public static SelectList GetTeachTypeList()
        {
            var query = new Dictionary<string, string>()
            {
                { "Y", "具本職兼任教師" },{ "N", "未具本職兼任教師" },     
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }  
        public static SelectList GetStipendsTypeList()
        {
            var query = new Dictionary<string, string>()
            {
                { "P", "工讀助學金" },{ "L", "生活助學金" },     
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }
        public static SelectList GetStipendsMethodList()
        {
            var query = new Dictionary<string, string>()
            {
                { "A", "純助學型" },{ "L", "勞僱型" },{ "S", "附服務負擔型" }
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }
        public static SelectList GetMonthList()
        {
            var query = new Dictionary<int, string>()
            {
                { 1, "1個月" },{ 2, "2個月" },{ 3, "3個月" },
                { 4, "4個月" },{ 5, "5個月" },{ 6, "7個月" },
                { 8, "8個月" },{ 9, "9個月" },{ 10, "10個月" },
                { 11, "11個月" },{ 12, "12個月內" },
            }.ToList();

            return new SelectList(query, "Key", "Value");
        }
    }
}