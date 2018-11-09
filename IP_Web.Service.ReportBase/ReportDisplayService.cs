using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportBase;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase
{
    public class ReportDisplayService : ServiceBase<ReportDisplayViewModel, SBR_REPORT_DISPLAY, ReportDisplay, SBR_REPORT_DISPLAY_LOG>, IReportDisplayService
    {
        public ReportDisplayService()
            : this(new ReportDisplay(), new ReportDisplayLog())
        {

        }
        public ReportDisplayService(ReportDisplay rptgroup, ReportDisplayLog log)
            : base(rptgroup, log)
        { }

        public override IResult Validation(ReportDisplayViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        private List<ReportDisplayViewModel> ReadData(Expression<Func<SBR_REPORT_DISPLAY, bool>> whereCondition)
        {
            List<ReportDisplayViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from ReportDisplay in db.SBR_REPORT_DISPLAY.Where(whereCondition)
                             join ReportGroup in db.SBR_REPORT_GROUP on ReportDisplay.REPORT_GROUP_KEY equals ReportGroup.REPORT_GROUP_KEY
                             where ReportDisplay.ACTIVE.Equals("Y")//&& QaForm.CHECK_STATUS.Equals("N")
                             orderby ReportGroup.RPT_SEQ, ReportDisplay.REPORT_SEQ
                             select new ReportDisplayViewModel()
                             {
                                 RPT_SEQ = ReportDisplay.RPT_SEQ,
                                 REPORT_DISPLAY_KEY = ReportDisplay.REPORT_DISPLAY_KEY,
                                 REPORT_DISPLAY_SERIAL_KEY = ReportDisplay.REPORT_DISPLAY_SERIAL_KEY,
                                 REPORT_GROUP_KEY = ReportDisplay.REPORT_GROUP_KEY,
                                 REPORT_GROUP_ID = ReportGroup.GROUP_ID,
                                 REPORT_GROUP_NAME = ReportGroup.GROUP_NAME,
                                 REPORT_ID = ReportDisplay.REPORT_ID,
                                 REPORT_NAME = ReportDisplay.REPORT_NAME,
                                 REPORT_DESC = ReportDisplay.REPORT_DESC,
                                 REPORT_SEQ = ReportDisplay.REPORT_SEQ,
								 COLLECTION_TIME=ReportDisplay.COLLECTION_TIME,
                                 DISPLAY_ON_OPENDATA = ReportDisplay.DISPLAY_ON_OPENDATA,

                                 ACTIVE = ReportDisplay.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override List<ReportDisplayViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<ReportDisplayViewModel> GetAll(Expression<Func<SBR_REPORT_DISPLAY, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override ReportDisplayViewModel GetSingle(string pk)
        {
            ReportDisplayViewModel model = this.GetAll(x => x.REPORT_DISPLAY_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}
