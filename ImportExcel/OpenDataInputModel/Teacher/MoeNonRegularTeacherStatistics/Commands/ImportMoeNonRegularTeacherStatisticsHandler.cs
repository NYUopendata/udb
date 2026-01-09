using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Dto;
using ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Entity;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Commands
{
    /// <summary>
    /// Handler for importing MOE non-regular teacher statistics.
    /// Orchestrates validation, transformation with value objects, and persistence.
    ///
    /// Value Objects Used:
    /// - AcademicYear: Validates and encapsulates academic year
    /// - UniversityInfo: Validates university exists and is not obsolete
    /// - TeacherType: Teacher category enumeration
    /// - Count: Validates non-negative integer counts
    /// - Percent: Handles decimal percentage conversion
    ///
    /// The handler creates entities with value objects, validates them,
    /// then extracts primitive values for database insertion using implicit operators.
    /// </summary>
    public class ImportMoeNonRegularTeacherStatisticsHandler : IEventHandler<ImportMoeNonRegularTeacherStatisticsCommand>
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _agentRepository;
        private readonly MoeNonRegularTeacherStatisticsImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;

        public ImportMoeNonRegularTeacherStatisticsHandler(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn agentRepository,
            MoeNonRegularTeacherStatisticsImportSpecification specification)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _agentRepository = agentRepository;
            _specification = specification;
            _dataTableTemplate = CreateSchemaTable();
        }

        public void Handle(ImportMoeNonRegularTeacherStatisticsCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            // Step 1: Validate command using specification
            _specification.Validate(command);

            // Step 2: Transform DTOs to entities with value objects
            var entities = TransformDtosToEntities(command);

            // Step 3: Build DataTable and execute bulk insert
            var insertTable = BuildDataTable(entities, command.DataSource, command.TrxDate);
            _agentRepository.ExecuteSqlBulkInsert(insertTable);
        }

        private List<MoeNonRegularTeacher> TransformDtosToEntities(
            ImportMoeNonRegularTeacherStatisticsCommand command)
        {
            var entities = new List<MoeNonRegularTeacher>();

            foreach (var dto in command.Rows)
            {
                try
                {
                    // Create value objects
                    var year = AcademicYear.FromValue(dto.Year);
                    var university = UniversityInfo.FromString(dto.UniversityId, _universityQueryService);
                    var teacherType = TeacherType.FromValue(dto.TeacherType);
                    var regularTeacher = Count.FromString(dto.RegularTeacher);
                    var nonRegularTeacher = Count.FromString(dto.NonRegularTeacher);
                    var nonRegularProf = Count.FromString(dto.NonRegularProf);
                    var nonRegularAp = Count.FromString(dto.NonRegularAp);
                    var nonRegularAsstProf = Count.FromString(dto.NonRegularAsstProf);
                    var nonRegularInstructor = Count.FromString(dto.NonRegularInstructor);

                    // Detect percentage format from column name
                    // If column has "%" suffix, value is already percentage (don't multiply by 100)
                    // If column doesn't have "%" suffix, value is decimal (multiply by 100)
                    var nonRegularRatio = Percent.Parse(dto.NonRegularRatio, isNeedTimes100: false);

                    // Validate value objects
                    var errors = new List<IErrorResult>();
                    errors.AddRange(year.Validate());
                    errors.AddRange(university.Validate());
                    errors.AddRange(teacherType.Validate());
                    errors.AddRange(regularTeacher.Validate());
                    errors.AddRange(nonRegularTeacher.Validate());
                    errors.AddRange(nonRegularProf.Validate());
                    errors.AddRange(nonRegularAp.Validate());
                    errors.AddRange(nonRegularAsstProf.Validate());
                    errors.AddRange(nonRegularInstructor.Validate());

                    if (errors.Any())
                    {
                        var errorMessages = string.Join("; ", errors.Select(e => e.Description));
                        throw new InvalidOperationException(
                            $"Validation failed for UniversityId {dto.UniversityId}: {errorMessages}");
                    }

                    // Create entity with value objects
                    var entity = new MoeNonRegularTeacher
                    {
                        Year = year,
                        University = university,
                        TeacherType = teacherType,
                        RegularTeacher = regularTeacher,
                        NonRegularTeacher = nonRegularTeacher,
                        NonRegularProf = nonRegularProf,
                        NonRegularAp = nonRegularAp,
                        NonRegularAsstProf = nonRegularAsstProf,
                        NonRegularInstructor = nonRegularInstructor,
                        NonRegularRatio = nonRegularRatio,
                        DataSource = command.DataSource
                    };

                    entities.Add(entity);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"Failed to transform DTO for UniversityId {dto.UniversityId}: {ex.Message}", ex);
                }
            }

            return entities;
        }

        private DataTable BuildDataTable(
            List<MoeNonRegularTeacher> entities,
            string dataSource,
            string trxDate)
        {
            DataTable obj = _dataTableTemplate.Clone();
            var total = entities.Count;
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", total);

            int i = 0;
            foreach (var entity in entities)
            {
                DataRow dr = obj.NewRow();
                dr["NON_REGULAR_TEACHER_KEY"] = keys[i].Trim();
                dr["NON_REGULAR_TEACHER_SERIAL_KEY"] = 1;

                // Extract primitive values using implicit operators
                dr["YEAR"] = (int)entity.Year;  // AcademicYear → int
                dr["DATA_SOURCE"] = entity.DataSource;
                dr["UNIVERSITY_KEY"] = (string)entity.University;  // UniversityInfo → string (Key)
                dr["TeacherType"] = entity.TeacherType.Id;
                dr["REGULAR_TEACHER"] = (int)entity.RegularTeacher;  // Count → int
                dr["NON_REGULAR_PROF"] = (int)entity.NonRegularProf;  // Count → int
                dr["NON_REGULAR_AP"] = (int)entity.NonRegularAp;  // Count → int
                dr["NON_REGULAR_ASST_PROF"] = (int)entity.NonRegularAsstProf;  // Count → int
                dr["NON_REGULAR_INSTRUCTOR"] = (int)entity.NonRegularInstructor;  // Count → int
                dr["NON_REGULAR_TEACHER"] = (int)entity.NonRegularTeacher;  // Count → int
                dr["NON_REGULAR_RATIO"] = ((decimal)entity.NonRegularRatio).ToString();  // Percent → decimal → string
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
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "MOE_NON_REGULAR_TEACHER_STATISTICS";
            obj.Columns.Add("NON_REGULAR_TEACHER_KEY");
            obj.Columns.Add("NON_REGULAR_TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TeacherType");
            obj.Columns.Add("REGULAR_TEACHER", typeof(int));
            obj.Columns.Add("NON_REGULAR_PROF", typeof(int));
            obj.Columns.Add("NON_REGULAR_AP", typeof(int));
            obj.Columns.Add("NON_REGULAR_ASST_PROF", typeof(int));
            obj.Columns.Add("NON_REGULAR_INSTRUCTOR", typeof(int));
            obj.Columns.Add("NON_REGULAR_TEACHER", typeof(int));
            obj.Columns.Add("NON_REGULAR_RATIO");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
