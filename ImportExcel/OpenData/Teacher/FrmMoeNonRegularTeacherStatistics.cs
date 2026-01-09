using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Commands;
using ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Dto;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;

namespace ImportExcel.OpenData.Teacher
{
    /// <summary>
    /// Form for importing MOE non-regular teacher statistics from Excel.
    /// Refactored to use Command/Handler pattern as per ADR-002.
    /// </summary>
    public partial class FrmMoeNonRegularTeacherStatistics : FrmImportBaseForm<MoeNonRegularTeacherStatisticsDto>
    {
        public FrmMoeNonRegularTeacherStatistics(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
            : base(periodQueryService, universityQueryService, sysSequence)
        {
        }

        public override void Execute(IEnumerable<MoeNonRegularTeacherStatisticsDto> commands)
        {
            // Determine DataSource from filename
            string dataSource = DetermineDataSource(base.FileName);

            // Create handler with dependencies
            var handler = new ImportMoeNonRegularTeacherStatisticsHandler(
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new MoeNonRegularTeacherStatisticsImportSpecification());

            // Create and execute command
            var command = new ImportMoeNonRegularTeacherStatisticsCommand(
                commands,
                dataSource,
                IPEntities.GetSysDateTime());

            handler.Handle(command);
        }

        /// <summary>
        /// Determines data source identifier from filename.
        /// Preserves original logic from monolithic implementation.
        /// </summary>
        private string DetermineDataSource(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "UNKNOWN";

            if (fileName.Contains("高教"))
                return "HEDB";
            if (fileName.Contains("技專"))
                return "TVEDB";
            if (fileName.Contains("統計處"))
                return "STAT";
            if (fileName.Contains("會計處"))
                return "ACCOUNTING";
            if (fileName.Contains("教育部"))
                return "MOE";

            return "UNKNOWN";
        }
    }
}