using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class SchoolSystem
    {
        public string SchoolSystemKey { get; set; }

        /// <summary>
        /// 自定義學校PK
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        public string UniversityName { get; set; }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_ID;

        public string CUSTOMIEZ_COLLEGE_ID
        {
            get { return _CUSTOMIEZ_COLLEGE_ID; }
            set { _CUSTOMIEZ_COLLEGE_ID = value; }
        }

        public string CollegeName { get; set; }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        private string _CUSTOMIEZ_DEPARTMENT_ID;

        public string CUSTOMIEZ_DEPARTMENT_ID
        {
            get { return _CUSTOMIEZ_DEPARTMENT_ID; }
            set { _CUSTOMIEZ_DEPARTMENT_ID = value; }
        }

        public string DepartmentName { get; set; }

        #region 學制欄位

        /// <summary>
        /// 自定義學制PK
        /// </summary>
        private string _CUSTOMIEZ_SYSTEM_ID;

        public string CUSTOMIEZ_SYSTEM_ID
        {
            get { return _CUSTOMIEZ_SYSTEM_ID; }
            set { _CUSTOMIEZ_SYSTEM_ID = value; }
        }

        /// <summary>
        /// 學制代碼
        /// </summary>
        private string _System_id;

        public string System_id
        {
            get { return _System_id; }
            set { _System_id = value; }
        }

        /// <summary>
        /// 班別名稱
        /// </summary>
        private string _Class_Name;

        public string Class_Name
        {
            get { return _Class_Name; }
            set { _Class_Name = value; }
        }

        /// <summary>
        /// 學制名稱
        /// </summary>
        private string _System_Name;

        public string System_Name
        {
            get { return _System_Name; }
            set { _System_Name = value; }
        }

        /// <summary>
        /// 畢業學分
        /// </summary>
        private decimal _Required_Credit;

        public decimal Required_Credit
        {
            get { return _Required_Credit; }
            set { _Required_Credit = value; }
        }

        /// <summary>
        /// 修業年限
        /// </summary>
        private decimal _Required_Year;

        public decimal Required_Year
        {
            get { return _Required_Year; }
            set { _Required_Year = value; }
        }

        /// <summary>
        /// 最高修業年限
        /// </summary>
        private decimal _Max_Required_Year;

        public decimal Max_Required_Year
        {
            get { return _Max_Required_Year; }
            set { _Max_Required_Year = value; }
        }

        /// <summary>
        /// 總班級數
        /// </summary>
        private int _TotalClass;

        public int TotalClass
        {
            get { return _TotalClass; }
            set { _TotalClass = value; }
        }

        /// <summary>
        /// 學位
        /// </summary>
        private Degree _Level;

        public Degree Level
        {
            get { return _Level; }
            set { _Level = value; }
        }

        /// <summary>
        /// 是否停招
        /// </summary>
        private string _Stop;

        public string Stop
        {
            get { return _Stop; }
            set { _Stop = value; }
        }

        private string _Comment;

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        public string Additional { get; set; }
        public string SchoolSystemType { get; set; }

        public string ErrorMessage { get; set; }

        #endregion 學制欄位
    }
}
