using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Command
{
    public class BatchInsertJointDualDegreeStudentCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }

        public IEnumerable<JointDualDegreeStudent> Rows { get; set; }

        public BatchInsertJointDualDegreeStudentCommand()
        {

        }

        public BatchInsertJointDualDegreeStudentCommand(string[] keys, string dataSource, IEnumerable<JointDualDegreeStudent> rows, string trxDate)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class BatchInsertJointDualDegreeStudentCommandHandler :
        IEventHandler<BatchInsertJointDualDegreeStudentCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertJointDualDegreeStudentCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable
            {
                TableName = "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS"
            };
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("JOINT_DUAL_KEY");
            obj.Columns.Add("JOINT_DUAL_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLAGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("EXTERNAL_DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("AREA");
            obj.Columns.Add("COOPERATION_NAME");
            obj.Columns.Add("COOPERATION_E_NAME");
            obj.Columns.Add("DEGREE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NATIVE_COUNT", typeof(int));
            obj.Columns.Add("OPPOSITE_COUNT", typeof(int));
            obj.Columns.Add("T_NATIVE_COUNT", typeof(int));
            obj.Columns.Add("T_OPPOSITE_COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertJointDualDegreeStudentCommand request)
        {
            string[] keys = request.Keys.ToArray();
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in request.Rows)
            {
                foreach (var item in data.Details)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["JOINT_DUAL_KEY"] = keys[i].Trim();
                    dr["JOINT_DUAL_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.Period.Key;
                    dr["DATA_SOURCE"] = request.DataSource;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["COLLAGE_NAME"] = data.College;
                    dr["ISCED_ID"] = data.Department.ISCED;
                    dr["EXTERNAL_DEPARTMENT_ID"] = data.Department.ISCED;
                    dr["DEPARTMENT_ID"] = data.Department.ISCED;
                    dr["DEPARTMENT_NAME"] = data.Department.Name;
                    dr["SYSTEM_ID"] = data.EduSystem.Key;
                    dr["AREA"] = data.Nation.Id;
                    dr["COOPERATION_NAME"] = data.CooperationUnit.ChtName;
                    dr["COOPERATION_E_NAME"] = data.CooperationUnit.EngName;
                    dr["DEGREE"] = data.Degree.Id;
                    dr["GENDER"] = item.Gender.Id;
                    dr["NATIVE_COUNT"] = item.NativeCount.Value;
                    dr["OPPOSITE_COUNT"] = item.OppositeCount.Value;
                    dr["T_NATIVE_COUNT"] = item.NativeEarnedCount.Value;
                    dr["T_OPPOSITE_COUNT"] = item.OppositeEarnedCount.Value;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.TrxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
