using ImportExcel.OpenDataInputModel.Evaluation.AggregateModel;
using ImportExcel.OpenDataInputModel.Evaluation.Dto;
using ImportExcel.OpenDataInputModel.Evaluation.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.Infrastructure;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.Queries;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Evaluation.Commands
{
    /// <summary>
    /// 匯入前的基本檢核。
    /// </summary>
    public class InstituionalEvaluationImportSpecification
    {
        public void Validate(IEnumerable<InstituionalEvaluationDto> dtos)
        {
            if (dtos == null)
                throw new ArgumentNullException(nameof(dtos));

            if (!dtos.Any())
                throw new InvalidOperationException("No institutional evaluation data to import.");
        }
    }

    /// <summary>
    /// 匯入機構評鑑資料，接收 DTO 集合並完成驗證、轉換與批次寫入。
    /// </summary>
    public class ImportInstituionalEvaluationsHandler : IEventHandler<ImportInstituionalEvaluationsCommand>
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly InstituionalEvaluationImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;

        public ImportInstituionalEvaluationsHandler(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Func<IUnitOfWork> unitOfWorkFactory,
            InstituionalEvaluationImportSpecification specification)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _unitOfWorkFactory = unitOfWorkFactory;
            _specification = specification;
            _dataTableTemplate = CreateSchemaTable();
        }

        public void Handle(ImportInstituionalEvaluationsCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var dtoList = command.Rows?.ToList() ?? new List<InstituionalEvaluationDto>();
            _specification.Validate(dtoList);

            var report = new InstituionalEvaluationReport(command.DataSource, command.TrxDate);
            int i = 1;
            foreach (var dto in dtoList)
            {
                report.AddDataRow(CreateRow(i, dto));
                i++;
            }

            var insertTable = BuildDataTable(report);
            BulkOperationRunner.Execute(
                _unitOfWorkFactory(),
                repo => repo.BulkInsertReport(insertTable));
        }

        private InstituionalEvaluationRows CreateRow(int index, InstituionalEvaluationDto dto)
        {
            var university = UniversityInfo.FromString(dto.UniversityId, _universityQueryService);
            var entity = InstituionalEvaluation.CreateNew(
                university,
                dto.UniversityName,
                dto.Start,
                dto.End,
                dto.Seq,
                dto.Item,
                dto.Value);
            return new InstituionalEvaluationRows(index, entity);
        }

        private DataTable BuildDataTable(InstituionalEvaluationReport report)
        {
            DataTable obj = _dataTableTemplate.Clone();
            var total = report.Rows.Count();
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", total);
            int i = 0;
            foreach (var data in report.Rows)
            {
                DataRow dr = obj.NewRow();
                dr["institutional_evaluation_key"] = keys[i];
                dr["version"] = 1;
                dr["cycle_start"] = data.Row.Cycle.Start;
                dr["cycle_end"] = data.Row.Cycle.End;
                dr["cycle_seq"] = data.Row.Cycle.Seq;
                dr["data_source"] = report.DataSource.Id;
                dr["university_key"] = data.Row.University.Key;
                dr["name"] = data.Row.University.Name;
                dr["category"] = data.Row.Item.Name;
                dr["value"] = data.Row.Item.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = report.TrxDate;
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
            obj.TableName = "sird_institutional_evaluation";
            obj.Columns.Add("institutional_evaluation_key");
            obj.Columns.Add("version", typeof(int));
            obj.Columns.Add("cycle_start", typeof(int));
            obj.Columns.Add("cycle_end", typeof(int));
            obj.Columns.Add("cycle_seq", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("category");
            obj.Columns.Add("value");
            obj.Columns.Add("have_data");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("name");
            return obj;
        }
    }
}
