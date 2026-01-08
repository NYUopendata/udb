using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Commands;
using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Dto;
using IP_Web.DataAccess.IP;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmMoePartTimeTeacherEmploymentSituation : FrmImportBaseForm<PartTimeTeacherEmploymentDto>
    {
        public FrmMoePartTimeTeacherEmploymentSituation()
        {
            InitializeComponent();
        }

        public FrmMoePartTimeTeacherEmploymentSituation(string strGet) : base(strGet)
        {
            InitializeComponent();
        }

        public override void Execute(IEnumerable<PartTimeTeacherEmploymentDto> dtos)
        {
            var dataSource = DetermineDataSourceFromFileName(FileName);
            var command = new ImportPartTimeTeacherEmploymentCommand(
                dtos?.ToList() ?? new List<PartTimeTeacherEmploymentDto>(),
                dataSource,
                IPEntities.GetSysDateTime());

            var handler = new ImportPartTimeTeacherEmploymentHandler(
                _period,
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new PartTimeTeacherEmploymentImportSpecification());

            handler.Handle(command);
        }

        private static string DetermineDataSourceFromFileName(string fileName)
        {
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                if (fileName.Contains("高教"))
                    return "HEDB";
                if (fileName.Contains("技專"))
                    return "TVEDB";
            }

            return "MOE";
        }
    }
}
