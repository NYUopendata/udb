using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.AgreegateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Dto;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Entity;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands
{
    /// <summary>
    /// Imports payment of academic research data with validation, mapping, and bulk insert.
    /// </summary>
    public class ImportPaymentOfAcademicResearchHandler : IEventHandler<ImportPaymentOfAcademicResearchCommand>
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly IPeriodQueryService _periodQueryService;
        private readonly Agent_Conn _agentRepository;
        private readonly PaymentOfAcademicResearchImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;

        public ImportPaymentOfAcademicResearchHandler(
            IUniversityQueryService universityQueryService,
            IPeriodQueryService periodQueryService,
            Agent_Conn agentRepository,
            PaymentOfAcademicResearchImportSpecification specification)
        {
            _universityQueryService = universityQueryService;
            _periodQueryService = periodQueryService;
            _agentRepository = agentRepository;
            _specification = specification;
            _dataTableTemplate = CreateSchemaTable();
        }

        public void Handle(ImportPaymentOfAcademicResearchCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var dtoList = command.Rows?.ToList();
            _specification.Validate(dtoList);
            var report = PaymentOfAcademicResearchReport.CreateNew(command.DataSource, command.TrxDate);
            var errors = new List<string>();

            int index = 1;
            foreach (var dto in dtoList)
            {
                try
                {
                    var entity = MapToEntity(dto);
                    report.AddDataRow(entity);
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {index}: {ex.Message}");
                }
                index++;
            }

            if (errors.Any())
            {
                foreach (var error in errors)
                    Console.WriteLine(error);

                throw new InvalidOperationException("Payment of academic research import failed. See console for details.");
            }

            var insertTable = BuildDataTable(report);
            _agentRepository.ExecuteSqlBulkInsert(insertTable);
        }

        private PaymentOfAcademicResearch MapToEntity(PaymentOfAcademicResearchDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var year = dto.Year?.Trim();
            var semester = dto.Semester?.Trim();
            var universityId = dto.UniversityId?.Trim();
            var adjustment = dto.Adjustment?.Trim();
            var payment = dto.Payment?.Trim();
            var agreement = dto.Agreement?.Trim();

            var period = Period.FromString(year, semester, _periodQueryService);
            var university = UniversityInfo.FromString(universityId, _universityQueryService);

            return PaymentOfAcademicResearch.CreateNew(period, university, adjustment, payment, agreement);
        }

        private DataTable BuildDataTable(PaymentOfAcademicResearchReport report)
        {
            DataTable obj = _dataTableTemplate.Clone();
            foreach (var data in report.Rows)
            {
                DataRow dr = obj.NewRow();
                dr["serial_number"] = data.SerialNumber;
                dr["period_key"] = data.Period.Key;
                dr["data_source"] = report.DataSource.Value;
                dr["university_key"] = data.University.Key;
                dr["adjustment"] = data.Adjustment.Value;
                dr["payment"] = data.Payment;
                dr["agreement"] = data.Agreement;
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = report.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                obj.Rows.Add(dr);
            }
            return obj;
        }

        private DataTable CreateSchemaTable()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "sird_payment_of_academic_research";
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("period_key");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("adjustment");
            obj.Columns.Add("payment");
            obj.Columns.Add("agreement");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
