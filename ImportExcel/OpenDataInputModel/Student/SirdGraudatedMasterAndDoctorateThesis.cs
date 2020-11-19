using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class SirdGraudatedMasterAndDoctorateThesisMaster : BaseInputModel
    {
        public string Year { get; set; }
        public  string GraudatedThesisMasterKey { get; set; }
        public int GraudatedThesisMasterSerialKey { get; set; }
        public string DataSource { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string CollegeName { get; set; }

        public string DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string EduSystemId { get; set; }

        public string EdusystemName { get; set; }

        public string Grouping { get; set; }

        public IReadOnlyCollection<SirdGraudatedMasterAndDoctorateThesisDetail> GraudatedMasterAndDoctorateThesisDetailList => _GraudatedMasterAndDoctorateThesisDetailList;

        private List<SirdGraudatedMasterAndDoctorateThesisDetail> _GraudatedMasterAndDoctorateThesisDetailList { get; set; }

        public SirdGraudatedMasterAndDoctorateThesisMaster()
        {
            _GraudatedMasterAndDoctorateThesisDetailList = new List<SirdGraudatedMasterAndDoctorateThesisDetail>();
        }

        public void AddThesisDetail(string dataType,string dataItem,string cellValue)
        {
            decimal graduateCount;
            bool alreadyCalc = false;
            if (cellValue.Contains("%"))
            {
                cellValue = cellValue.Substring(0, cellValue.IndexOf("%"));
                alreadyCalc = true;
            }

            decimal.TryParse(cellValue, out graduateCount);
            string[] percentCol = { "B","D","H"};
            if (!_GraudatedMasterAndDoctorateThesisDetailList.Any(x => x.DataType.Equals(dataType) && x.DataItem.Equals(dataItem)))
            {
                if(percentCol .Contains(dataItem))
                    graduateCount = alreadyCalc == true ? graduateCount : graduateCount *= 100;
                _GraudatedMasterAndDoctorateThesisDetailList.Add(new SirdGraudatedMasterAndDoctorateThesisDetail
                { DataType = dataType, DataItem = dataItem, Value = graduateCount });
            }
        }
    }

    public class SirdGraudatedMasterAndDoctorateThesisDetail 
    {
        public string GraudatedThesisDetailKey { get; set; }
        public int GraudatedThesisDetailSerialKey { get; set; }
        public  string GraudatedThesisMasterKey { get; set; }
        public string DataType { get; set; }
        public string DataItem { get; set; }
        public decimal Value { get; set; }
    }
}
