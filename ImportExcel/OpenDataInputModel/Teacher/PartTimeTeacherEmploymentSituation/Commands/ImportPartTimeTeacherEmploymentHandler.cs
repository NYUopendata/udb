using ImportExcel;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Dto;
using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Entity;
using ImportExcel.Queries;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Commands
{
    public class ImportPartTimeTeacherEmploymentHandler : IEventHandler<ImportPartTimeTeacherEmploymentCommand>
    {
        private readonly IPeriodQueryService _periodQueryService;
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _repository;
        private readonly PartTimeTeacherEmploymentImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;

        public ImportPartTimeTeacherEmploymentHandler(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn repository,
            PartTimeTeacherEmploymentImportSpecification specification)
        {
            _periodQueryService = periodQueryService;
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _repository = repository;
            _specification = specification;
            _dataTableTemplate = CreateSchemaTable();
        }

        public void Handle(ImportPartTimeTeacherEmploymentCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var dtoList = command.Rows?.ToList() ?? new List<PartTimeTeacherEmploymentDto>();
            var validation = _specification.IsSatisfiedBy(dtoList);
            if (!validation.IsValid)
            {
                var message = string.Join(Environment.NewLine, validation.Errors.Select(error => error.Message));
                throw new InvalidOperationException(message);
            }

            var periodMap = BuildPeriodMap(dtoList);
            var universityMap = BuildUniversityMap(dtoList);
            var entities = BuildEntities(dtoList, periodMap, universityMap, command.DataSource);

            var totalRows = entities.Sum(entity => entity.Situations.Count());
            if (totalRows == 0)
                return;

            var sequenceKeys = _sysSequenceService.GetsysKey("SEQ_RPT", totalRows);
            var insertTable = BuildDataTable(entities, sequenceKeys, command.TrxDate);
            _repository.ExecuteSqlBulkInsert(insertTable);
        }

        private Dictionary<string, Period> BuildPeriodMap(IEnumerable<PartTimeTeacherEmploymentDto> dtos)
        {
            var errors = new List<string>();
            var map = new Dictionary<string, Period>();
            foreach (var dto in dtos.Select(item => new { item.Year, item.Semester }).Distinct())
            {
                var period = Period.FromString(dto.Year, dto.Semester, _periodQueryService);
                var validationErrors = period.Validate();
                foreach (var error in validationErrors)
                {
                    errors.Add(error.Description);
                }

                map[BuildPeriodKey(dto.Year, dto.Semester)] = period;
            }

            if (errors.Count > 0)
                throw new InvalidOperationException(string.Join(Environment.NewLine, errors));

            return map;
        }

        private Dictionary<string, UniversityInfo> BuildUniversityMap(IEnumerable<PartTimeTeacherEmploymentDto> dtos)
        {
            var errors = new List<string>();
            var map = new Dictionary<string, UniversityInfo>();
            foreach (var universityId in dtos.Select(item => item.UniversityId).Distinct())
            {
                var university = UniversityInfo.FromString(universityId, _universityQueryService);
                var validationErrors = university.Validate();
                foreach (var error in validationErrors)
                {
                    errors.Add(error.Description);
                }

                map[universityId] = university;
            }

            if (errors.Count > 0)
                throw new InvalidOperationException(string.Join(Environment.NewLine, errors));

            return map;
        }

        private List<PartTimeTeacherEmployment> BuildEntities(
            IEnumerable<PartTimeTeacherEmploymentDto> dtos,
            IReadOnlyDictionary<string, Period> periodMap,
            IReadOnlyDictionary<string, UniversityInfo> universityMap,
            string dataSource)
        {
            var entities = new List<PartTimeTeacherEmployment>();
            foreach (var dto in dtos)
            {
                var period = periodMap[BuildPeriodKey(dto.Year, dto.Semester)];
                var university = universityMap[dto.UniversityId];
                var entity = new PartTimeTeacherEmployment(period, university, dto.HasMainJob, dataSource);

                entity.AddSituation("EX", "N/A", Count.FromString(dto.PreviousSemesterCount));
                entity.AddSituation("REPEAT", "N/A", Count.FromString(dto.CurrentRepeatCount));
                entity.AddSituation("NEW", "N/A", Count.FromString(dto.CurrentNewCount));
                entity.AddSituation("NO", "N/A", Count.FromString(dto.NoRehire_Total));
                entity.AddSituation("NO", "僅規劃單一學期開課", Count.FromString(dto.NoRehire_Reason01));
                entity.AddSituation("NO", "課程調整無開課需求", Count.FromString(dto.NoRehire_Reason02));
                entity.AddSituation("NO", "兼任教師專業與課程不符", Count.FromString(dto.NoRehire_Reason03));
                entity.AddSituation("NO", "原開設課程改由專任教師授課", Count.FromString(dto.NoRehire_Reason04));
                entity.AddSituation("NO", "原開設課程改由其他兼任教師授課", Count.FromString(dto.NoRehire_Reason05));
                entity.AddSituation("NO", "轉任校內專任教師", Count.FromString(dto.NoRehire_Reason06));
                entity.AddSituation("NO", "轉任校內其他職務", Count.FromString(dto.NoRehire_Reason07));
                entity.AddSituation("NO", "無繼續任教意願", Count.FromString(dto.NoRehire_Reason08));
                entity.AddSituation("NO", "教學滿意度不佳", Count.FromString(dto.NoRehire_Reason09));
                entity.AddSituation("NO", "因學生選課人數未達開課標準", Count.FromString(dto.NoRehire_Reason10));
                entity.AddSituation("NO", "轉任其他單位專任職務", Count.FromString(dto.NoRehire_Reason11));
                entity.AddSituation("NO", "兼任教師本職機關未同意授課", Count.FromString(dto.NoRehire_Reason12));
                entity.AddSituation("NO", "未能配合課程安排時間", Count.FromString(dto.NoRehire_Reason13));
                entity.AddSituation("NO", "兼任教師個人健康因素", Count.FromString(dto.NoRehire_Reason14));
                entity.AddSituation("NO", "兼任教師個人生涯規劃", Count.FromString(dto.NoRehire_Reason15));
                entity.AddSituation("NO", "經學校聘任程序審議後，未通過聘任", Count.FromString(dto.NoRehire_Reason16));
                entity.AddSituation("NO", "死亡", Count.FromString(dto.NoRehire_Reason17));
                entity.AddSituation("NO", "其他因素", Count.FromString(dto.NoRehire_Reason18));

                entities.Add(entity);
            }

            return entities;
        }

        private DataTable BuildDataTable(IEnumerable<PartTimeTeacherEmployment> entities, string[] sequenceKeys, string trxDate)
        {
            var obj = _dataTableTemplate.Clone();
            int keyIndex = 0;
            foreach (var entity in entities)
            {
                foreach (var situation in entity.Situations)
                {
                    var row = obj.NewRow();
                    row["EMPLOYMENT_SITUATION_KEY"] = sequenceKeys[keyIndex];
                    row["EMPLOYMENT_SITUATION_SERIAL_KEY"] = 1;
                    row["PERIOD_KEY"] = entity.Period.Key;
                    row["DATA_SOURCE"] = entity.DataSource;
                    row["UNIVERSITY_KEY"] = entity.University.Key;
                    row["HAS_MAIN_JOB"] = entity.HasMainJob;
                    row["EMPLOYMENT_TYPE"] = situation.EmploymentType;
                    row["REASON"] = situation.Reason;
                    row["COUNT"] = situation.Count.Value;
                    row["HAVE_DATA"] = Public.YN.Y.ToString();
                    row["ACTIVE"] = Public.YN.N.ToString();
                    row["TRX_DATE"] = trxDate;
                    row["TRX_USER_KEY"] = "Robot";
                    row["TRX_USER_SERIAL_KEY"] = 1;
                    obj.Rows.Add(row);
                    keyIndex++;
                }
            }

            return obj;
        }

        private DataTable CreateSchemaTable()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION";
            obj.Columns.Add("EMPLOYMENT_SITUATION_KEY");
            obj.Columns.Add("EMPLOYMENT_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("PERIOD_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("HAS_MAIN_JOB");
            obj.Columns.Add("EMPLOYMENT_TYPE");
            obj.Columns.Add("REASON");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        private static string BuildPeriodKey(string year, string semester)
        {
            return string.Concat(year ?? string.Empty, "_", semester ?? string.Empty);
        }
    }
}
