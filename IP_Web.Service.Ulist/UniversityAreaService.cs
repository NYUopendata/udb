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
    public class UniversityAreaService : ServiceBase<UniversityAreaViewModel, SYS_B_UNIVERSITY_AREA, UniversityArea, SYS_B_UNIVERSITY_AREA_LOG>, IUniversityAreaService
    {
        public UniversityAreaService()
            : this(new UniversityArea(), new UniversityAreaLog())
        {
        }

        public UniversityAreaService(UniversityArea obj, UniversityAreaLog log)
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

		public override IResult Validation(UniversityAreaViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}