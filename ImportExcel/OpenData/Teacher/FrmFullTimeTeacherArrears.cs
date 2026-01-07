using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.Dto;
using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears.Commands;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmFullTimeTeacherArrears : FrmImportBaseForm<FullTimeTeacherArrearsDto>
    {
        public FrmFullTimeTeacherArrears(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
            : base(periodQueryService, universityQueryService, sysSequence)
        {
        }

        public override void Execute(IEnumerable<FullTimeTeacherArrearsDto> commands)
        {
            var handler = new ImportFullTimeTeacherArrearsHandler(
                _period,
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new FullTimeTeacherArrearsImportSpecification());

            var command = new ImportFullTimeTeacherArrearsCommand(
                commands,
                base.FileName,
                IPEntities.GetSysDateTime());
            handler.Handle(command);
        }
    }
}
