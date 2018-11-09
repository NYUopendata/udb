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
    public class ReportDisplayContactService : ServiceBase<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT, ReportDisplayContact, SBR_REPORT_DISPLAY_CONTACT_LOG>, IReportDisplayCantactService
    {
        public ReportDisplayContactService()
            : this(new ReportDisplayContact(), new ReportDisplayContactLog())
        {

        }
        public ReportDisplayContactService(ReportDisplayContact rptgroup, ReportDisplayContactLog log)
            : base(rptgroup, log)
        { }

        public override IResult Validation(ReportDisplayContactViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        private List<ReportDisplayContactViewModel> ReadData(Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> whereCondition)
        {
            List<ReportDisplayContactViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from ReportDisplayContact in db.SBR_REPORT_DISPLAY_CONTACT.Where(whereCondition)
                             join ReportDisplay in db.SBR_REPORT_DISPLAY on ReportDisplayContact.REPORT_DISPLAY_KEY equals ReportDisplay.REPORT_DISPLAY_KEY
                             where ReportDisplayContact.ACTIVE.Equals("Y")//&& QaForm.CHECK_STATUS.Equals("N")
                             orderby ReportDisplayContact.SEQ, ReportDisplay.REPORT_SEQ
                             select new ReportDisplayContactViewModel()
                             {
                                 RPT_SEQ = ReportDisplayContact.RPT_SEQ,
                                 DISPLAY_CONTACT_KEY = ReportDisplayContact.DISPLAY_CONTACT_KEY,
                                 DISPLAY_CONTACT_SERIAL_KEY = ReportDisplayContact.DISPLAY_CONTACT_SERIAL_KEY,
                                 REPORT_DISPLAY_KEY = ReportDisplayContact.REPORT_DISPLAY_KEY,
                                 REPORT_ID = ReportDisplay.REPORT_ID,
                                 REPORT_NAME = ReportDisplay.REPORT_NAME,
                                 REPORT_DESC = ReportDisplay.REPORT_DESC,
                                 CONTACT = ReportDisplayContact.CONTACT,
                                 CONTACT_PHONE = ReportDisplayContact.CONTACT_PHONE,
                                 REPORT_SOURCE = ReportDisplayContact.REPORT_SOURCE,
                                 SEQ = ReportDisplayContact.SEQ,
                                 ACTIVE = ReportDisplay.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override List<ReportDisplayContactViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<ReportDisplayContactViewModel> GetAll(Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override ReportDisplayContactViewModel GetSingle(string pk)
        {
            ReportDisplayContactViewModel model = this.GetAll(x => x.DISPLAY_CONTACT_KEY.Equals(pk)).FirstOrDefault();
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
