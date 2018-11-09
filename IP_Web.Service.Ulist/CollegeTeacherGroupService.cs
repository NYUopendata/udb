using IP_Web.DataAccess.IP;
using IP_Web.Domain;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Ulist.Interface;
using IP_Web.Service.Ulist.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.BaseInterface;
using IP_Web.ReportBase.ExecuteResult;

namespace IP_Web.Service.Ulist
{
    public class CollegeTeacherGroupService : ServiceBase<CollegeTeacherGroupViewModel, SYS_B_COL_TEA, CollegeTeacherGroup, SYS_B_COL_TEA_LOG>, ICollegeTeacherGroupService
    {
        public CollegeTeacherGroupService()
            : this(new CollegeTeacherGroup(), new CollegeTeacherGroupLog())
        {
        }

        public CollegeTeacherGroupService(CollegeTeacherGroup obj, CollegeTeacherGroupLog log)
            : base(obj, log)
        { }

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override IResult Validation(CollegeTeacherGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}