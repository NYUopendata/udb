using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears.Entity;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears.Commands
{
    public class ImportFullTimeTeacherArrearsHandler : IEventHandler<ImportFullTimeTeacherArrearsCommand>
    {
        private readonly IPeriodQueryService _periodQueryService;
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _agentRepository;
        private readonly FullTimeTeacherArrearsImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;
        private readonly Dictionary<string, Period> _periodCache;
        private readonly Dictionary<string, UniversityInfo> _universityCache;

        public ImportFullTimeTeacherArrearsHandler(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn agentRepository,
            FullTimeTeacherArrearsImportSpecification specification)
        {
            _periodQueryService = periodQueryService ?? throw new ArgumentNullException(nameof(periodQueryService));
            _universityQueryService = universityQueryService ?? throw new ArgumentNullException(nameof(universityQueryService));
            _sysSequenceService = sysSequenceService ?? throw new ArgumentNullException(nameof(sysSequenceService));
            _agentRepository = agentRepository ?? throw new ArgumentNullException(nameof(agentRepository));
            _specification = specification ?? throw new ArgumentNullException(nameof(specification));
            _dataTableTemplate = CreateSchemaTable();
            _periodCache = new Dictionary<string, Period>(StringComparer.OrdinalIgnoreCase);
            _universityCache = new Dictionary<string, UniversityInfo>(StringComparer.OrdinalIgnoreCase);
        }

        public void Handle(ImportFullTimeTeacherArrearsCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            _specification.Validate(command);

            var dtoList = command.Rows.ToList();
            var entities = new List<FullTimeTeacherArrears>(dtoList.Count);
            var dataSourceId = ResolveDataSourceId(command.DataSource);

            foreach (var dto in dtoList)
            {
                var period = ResolvePeriod(dto.Year, dto.Semester);
                var university = ResolveUniversity(dto.UniversityId, dto.UniversityName);
                var department = AcademicDepartment.FromString(dto.DepartmentId, dto.DepartmentName);

                var entity = new FullTimeTeacherArrears
                {
                    Period = period,
                    University = university,
                    Department = department,
                    Name = dto.Name,
                    HasBackPay = string.IsNullOrWhiteSpace(dto.HasBackPay)
                        ? YesOrNo.NoValue()
                        : YesOrNo.FromString(dto.HasBackPay),
                    Date = dto.Date,
                    Reason = dto.Reason,
                    DataSource = dataSourceId
                };

                entities.Add(entity);
            }

            var insertTable = BuildDataTable(entities, dataSourceId, command.TrxDate);
            _agentRepository.ExecuteSqlBulkInsert(insertTable);
        }

        private Period ResolvePeriod(string year, string semester)
        {
            if (string.IsNullOrWhiteSpace(year) || string.IsNullOrWhiteSpace(semester))
                return Period.NoPeriod();

            var normalizedSemester = NormalizeSemester(semester);
            var cacheKey = $"{year}|{normalizedSemester}";
            if (_periodCache.TryGetValue(cacheKey, out var cached))
                return cached;

            var period = Period.FromString(year, normalizedSemester, _periodQueryService);
            _periodCache[cacheKey] = period;
            return period;
        }

        private UniversityInfo ResolveUniversity(string universityId, string universityName)
        {
            if (string.IsNullOrWhiteSpace(universityId))
                return UniversityInfo.NoUniversity();

            var normalizedId = universityId.PadLeft(4, '0');
            if (_universityCache.TryGetValue(normalizedId, out var cached))
                return cached;

            var university = UniversityInfo.FromString(normalizedId, _universityQueryService);
            if (!string.IsNullOrWhiteSpace(universityName))
                university.UpdateName(universityName);

            _universityCache[normalizedId] = university;
            return university;
        }

        private DataTable BuildDataTable(IEnumerable<FullTimeTeacherArrears> entities, string dataSourceId, string trxDate)
        {
            DataTable obj = _dataTableTemplate.Clone();
            var entityList = entities.ToList();
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", entityList.Count);
            int i = 0;
            foreach (var data in entityList)
            {
                DataRow dr = obj.NewRow();
                dr["FullTeacherArrearsKey"] = keys[i];
                dr["FullTeacherArrearsSerialKey"] = 1;
                dr["PeriodKey"] = data.Period?.Key;
                dr["DataSource"] = dataSourceId;
                dr["UniversityKey"] = data.University?.Key;
                dr["DepartmentId"] = data.Department?.ISCED;
                dr["DepartmentName"] = data.Department?.Name;
                dr["Name"] = data.Name;
                dr["HasBackPay"] = data.HasBackPay?.Value;
                dr["Date"] = FullTimeTeacherArrears.NormalizeNullableField(data.Date);
                dr["Reason"] = FullTimeTeacherArrears.NormalizeNullableField(data.Reason);
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = trxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                obj.Rows.Add(dr);
                i++;
            }

            return obj;
        }

        private DataTable CreateSchemaTable()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "SIRD_FULL_TEACHER_ARREARS";
            obj.Columns.Add("FullTeacherArrearsKey");
            obj.Columns.Add("FullTeacherArrearsSerialKey", typeof(int));
            obj.Columns.Add("PeriodKey");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("DepartmentId");
            obj.Columns.Add("DepartmentName");
            obj.Columns.Add("Name");
            obj.Columns.Add("HasBackPay");
            obj.Columns.Add("Date");
            obj.Columns.Add("Reason");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        private static string NormalizeSemester(string semester)
        {
            switch (semester?.Trim())
            {
                case "上":
                    return "1";
                case "下":
                    return "2";
                default:
                    return semester?.Trim();
            }
        }

        private static string ResolveDataSourceId(string dataSource)
        {
            if (string.IsNullOrWhiteSpace(dataSource))
                return string.Empty;

            var trimmed = dataSource.Trim();
            switch (trimmed.ToUpperInvariant())
            {
                case "HEDB":
                case "TVEDB":
                case "MOE":
                case "STAT":
                case "ACCOUNTING":
                    return trimmed.ToUpperInvariant();
            }

            var resolved = DataSource.FromString(trimmed).Id;
            return string.IsNullOrWhiteSpace(resolved) ? string.Empty : resolved;
        }
    }
}
