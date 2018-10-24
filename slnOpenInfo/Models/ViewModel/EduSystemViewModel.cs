using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
    //專門用來顯示頁面 OpenData_School_List.cshtml
    public class OpenData_School_List_ViewModel
    {
        public string UNIVERSITY_KIND { get; set; }
        public string UNIVERSITY_TYPE { get; set; }
        public IQueryable<UniversityListViewModel> School_List { get; set; }
        public IQueryable<Simple_Query_School_List> School_Department_List { get; set; }
    }

    //專門用來顯示頁面 Area_School_List.cshtml
    public class AreaSchoolViewModel
    {
        public string CITY_ID { get; set; }
        public string CITY_NAME { get; set; }
        public IQueryable<UniversityListViewModel> School_List { get; set; }
    }
    //專門用來顯示首頁「以地區查詢」的部份
    public class AreaCity
    {
        public string CITY_ID { get; set; }
        public string CITY_NAME { get; set; }        
    }

    //專門用來顯示頁面 EDU_SYSTEM.cshtml
    public class EduSystemViewModel
    {
        public string EDU_SYSTEM { get; set; }
        public string EDU_SYSTEM_NAME { get; set; }        
        public List<UniversityListViewModel> EduSystem_School_List { get; set; }
    }
    
    //專門用來顯示頁面 Discpline_List.cshtml
    public class DiscplineViewModel
    {
        public string ISCED_ID { get; set; }
        public string ISCED_NAME { get; set; }
        public string ISCED_LEVEL { get; set; }
        public string COMMENT { get; set; }
        public IQueryable<Discpline_List> Discpline_List { get; set; }
    }
    public class Discpline_List
    {
        public string ISCED_ID { get; set; }
        public string ISCED_NAME { get; set; }
        public string ISCED_LEVEL { get; set; }
        public string COMMENT { get; set; }
    }
    //simpleQuery
    public class Simple_Query_School_List
    {
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string UNIVERSITY_KIND { get; set; }
        public string UNIVERSITY_TYPE { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_NAME { get; set; }
    }

    //專門用來顯示頁面 EDU_SYOpenData_School_SumSTEM.cshtml
    public class OpenData_School_Sum
    {
        public string AREA_ID { get; set; }
        public string AREA_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string ISCED_ID { get; set; }
        public string ISCED_NAME { get; set; }
        //public string DEP_DET_TYPE { get; set; }        
        public string EDU_SYSTEM { get; set; }
        public string EDU_SYSTEM_NAME { get; set; }
        public string Parameter { get; set; }

    }

    public class Student_Sum: UniversityListViewModel
    {
        public string EDU_SYSTEM_NAME { get; set; }
        public int TOTAL { get; set; }
        public int MALE { get; set; }
        public int FEMALE { get; set; }

        public string COUNTY_NAME { get; set; }
    }

    public class Teacher_Sum : UniversityListViewModel
    {        
        public int TOTAL { get; set; }
        public int MALE { get; set; }
        public int FEMALE { get; set; }
    }
    
}