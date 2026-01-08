using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Commands;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Dto;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmMoeNonRegularTeacherAvgSalary : FrmImportBaseForm<MoeNonRegularTeacherAvgSalaryDto>
    {
        public FrmMoeNonRegularTeacherAvgSalary(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
            : base(periodQueryService, universityQueryService, sysSequence)
        {
        }

        public override void Execute(IEnumerable<MoeNonRegularTeacherAvgSalaryDto> commands)
        {
            var hasPercentSign = HeaderNames != null && HeaderNames.Any(header => header.Contains("%"));
            var handler = new ImportMoeNonRegularTeacherAvgSalaryHandler(
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new MoeNonRegularTeacherAvgSalaryImportSpecification(),
                hasPercentSign);

            var command = new ImportMoeNonRegularTeacherAvgSalaryCommand(
                commands,
                base.FileName,
                IPEntities.GetSysDateTime());

            handler.Handle(command);
        }
    }
}
