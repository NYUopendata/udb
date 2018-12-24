using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Models.ComBoBoxList
{
    public class SystemComboBoxList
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

        public static SelectList GetGenderList()
        {
            ISysComboBoxListService ComboBoxList = new SysComboBoxListService();
            var universityTypeList = ComboBoxList.GetDataTypeList("GENDER").Select(c => new { c.DATA_ID, c.DATA_NAME }).ToList();
            return new SelectList(universityTypeList, "DATA_ID", "DATA_NAME");
        }
    }
}