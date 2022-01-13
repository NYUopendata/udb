using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command
{
    public class BatchInsertStudyProgramingSituationCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }

        public IEnumerable<StudyProgramingSituation> Rows { get; set; }

        public BatchInsertStudyProgramingSituationCommand()
        {

        }

        public BatchInsertStudyProgramingSituationCommand(string[] keys, string dataSource, IEnumerable<StudyProgramingSituation> rows)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
        }
    }

    public class BatchInsertStudyProgramingSituationCommandHandler : IEventHandler<BatchInsertStudyProgramingSituationCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertStudyProgramingSituationCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("StudyProgramingKey");
            obj.Columns.Add("StudyProgramingSerialKey", typeof(int));
            obj.Columns.Add("PeriodKey");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("DepartmentId");
            obj.Columns.Add("DepartmentName");
            obj.Columns.Add("EduSystemId");
            obj.Columns.Add("DataItem");
            obj.Columns.Add("Count", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertStudyProgramingSituationCommand request)
        {
            var periods = request.Rows.Select(x => new { Year = x.Year, Semester = x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year.ToString(), period.Semester);
                request.Rows.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }
            request.Rows.ToList().ForEach(x => x.DataSource = request.DataSource);
            string[] keys = request.Keys.ToArray();
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS";
            int i = 0;
            foreach (var data in request.Rows)
            {
                foreach (var dataItem in data.DataItems)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["StudyProgramingKey"] = keys[i];
                    dr["StudyProgramingSerialKey"] = 1;
                    dr["PeriodKey"] = data.PeriodKey;
                    dr["DataSource"] = data.DataSource;
                    dr["UniversityKey"] = data.UniversityKey;
                    dr["DepartmentId"] = data.DepartmentId;
                    dr["DepartmentName"] = data.DepartmentName;
                    dr["EduSystemId"] = data.EduSystemId;
                    dr["DataItem"] = dataItem.DataType;
                    dr["Count"] = dataItem.Count;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            string Error = string.Empty;
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
