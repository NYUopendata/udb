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
	}
}