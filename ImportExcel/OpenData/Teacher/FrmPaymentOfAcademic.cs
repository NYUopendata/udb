using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Dto;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmPaymentOfAcademic : FrmImportBaseForm<PaymentOfAcademicResearchDto>
    {
        public FrmPaymentOfAcademic()
        {
        }

        public FrmPaymentOfAcademic(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
            : base(periodQueryService, universityQueryService, sysSequence)
        {
        }

        public override void Execute(IEnumerable<PaymentOfAcademicResearchDto> commands)
        {
            var handler = new ImportPaymentOfAcademicResearchHandler(
                _universityQuery,
                _period,
                Agent_Conn.ActiveucClient,
                new PaymentOfAcademicResearchImportSpecification());

            var command = new ImportPaymentOfAcademicResearchCommand(
                commands,
                dataSource,
                IPEntities.GetSysDateTime());

            handler.Handle(command);
        }
    }
}
