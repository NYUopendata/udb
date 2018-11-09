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
    public class DepartmentTeacherGroupService : ServiceBase<DepartmentTeacherGroupViewModel, SYS_B_DEP_TEA, DepartmentTeacherGroup, SYS_B_DEP_TEA_LOG>, IDepartmentTeacherGroupService
    {
        public DepartmentTeacherGroupService()
            : this(new DepartmentTeacherGroup(), new DepartmentTeacherGroupLog())
        {
        }

        public DepartmentTeacherGroupService(DepartmentTeacherGroup obj, DepartmentTeacherGroupLog log)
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

		public override IResult Validation(DepartmentTeacherGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}