using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.AggregateModel;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.AggregateModel;
using IP_Web.Domain.Research.Kernal.Event;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Commands
{
    public class BatchInsertTeacherTeachingRatioCommand
    {
        public BatchInsertTeacherTeachingRatioCommand(TeacherTeachingRatioReport report)
        {
            Report = report;
        }

        public TeacherTeachingRatioReport Report { get; }
    }

    public class BatchInsertTeacherTeachingRatioCommandHandler
      : IEventHandler<BatchInsertTeacherTeachingRatioCommand>
    {
        private Agent_Conn _agentRepository;

        public BatchInsertTeacherTeachingRatioCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        private DataTable _ratio()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("rpt_seq", typeof(int));
            obj.TableName = "sird_regular_adjunct_teacher_ratio";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("id");
            obj.Columns.Add("period_key");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("full_time_teacher_teaching_ratio", typeof(decimal));
            obj.Columns.Add("part_time_teacher_teaching_ratio", typeof(decimal));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        private DataTable _alloaction()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("rpt_seq", typeof(int));
            obj.TableName = "sird_regular_course_teaching_allocation";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("teacher_course_id");
            obj.Columns.Add("teacher_type");
            obj.Columns.Add("course_type");
            obj.Columns.Add("allocation", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Handle(BatchInsertTeacherTeachingRatioCommand request)
        {
            DataTable ratio = _ratio();
            DataTable allocation = _alloaction();
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = ratio.NewRow();
                dr["serial_number"] = data.SerialNumber.Value;
                dr["id"] = data.Id;
                dr["period_key"] = data.Period.Key;
                dr["data_source"] = request.Report.DataSource.Value;
                dr["university_key"] = data.University.Key;
                dr["full_time_teacher_teaching_ratio"] = data.FullTimeTeacherTeachingRatio.Value;
                dr["part_time_teacher_teaching_ratio"] = data.PartTimeTeacherTeachingRatio.Value;
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = request.Report.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                ratio.Rows.Add(dr);
                foreach (var details in data.CourseTeachingAllocations)
                {
                    DataRow child = allocation.NewRow();
                    child["serial_number"] = data.SerialNumber.Value;
                    child["teacher_course_id"] = data.Id;
                    child["teacher_type"] = details.EmploymentType.Id;
                    child["course_type"] = details.CourseType.ToString();
                    child["allocation"] = details.Allocation.Value;
                    child["ACTIVE"] = Public.YN.N.ToString();
                    child["TRX_DATE"] = request.Report.TrxDate;
                    child["TRX_USER_KEY"] = "Robot";
                    child["TRX_USER_SERIAL_KEY"] = 1;
                    allocation.Rows.Add(child);
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(ratio);
            _agentRepository.ExecuteSqlBulkInsert(allocation);
        }
    }
}