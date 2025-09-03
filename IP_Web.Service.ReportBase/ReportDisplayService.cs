using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.ReportBase
{
    public class ReportDisplayService : ServiceBase<ReportDisplayViewModel, SBR_REPORT_DISPLAY, ReportDisplay, SBR_REPORT_DISPLAY_LOG>, IReportDisplayService
    {
        public string GroupType { get; }

        public ReportDisplayService() : base(new ReportDisplay(), new ReportDisplayLog())
        {
            GroupType = "OpenData,OpendataInstitutionalEvaluation";
        }

        public ReportDisplayService(string groupType) : base(new ReportDisplay(), new ReportDisplayLog())
        {
            GroupType = groupType;
        }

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
                var groupTypes = GroupType.Split(',');
                var query = (from ReportDisplay in db.SBR_REPORT_DISPLAY.Where(whereCondition)
                             join ReportGroup in db.SBR_REPORT_GROUP on ReportDisplay.REPORT_GROUP_KEY equals ReportGroup.REPORT_GROUP_KEY
                             where ReportDisplay.ACTIVE.Equals("Y") && groupTypes.Contains(ReportGroup.GROUP_TYPE)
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

                                 LINE_WRAP = ReportDisplay.LINE_WRAP,
                                 DATA_YEAR = ReportDisplay.DATA_YEAR,
                                 COLLECTION_TIME = ReportDisplay.COLLECTION_TIME,
                                 DISPLAY_ON_OPENDATA = ReportDisplay.DISPLAY_ON_OPENDATA,

                                 ACTIVE = ReportDisplay.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override IEnumerable<ReportDisplayViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override IEnumerable<ReportDisplayViewModel> GetAll(Expression<Func<SBR_REPORT_DISPLAY, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override ReportDisplayViewModel GetSingle(string pk)
        {
            ReportDisplayViewModel model = this.GetAll(x => x.REPORT_DISPLAY_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public string GetReportName(string ControllerName)
        {
            var reports = GetAll();
            bool result = reports.Any(x => x.REPORT_ID.Equals(ControllerName) && x.DISPLAY_ON_OPENDATA.Equals("Current"));
            var report = result ?
                reports.Where(x => x.REPORT_ID.Equals(ControllerName) && x.DISPLAY_ON_OPENDATA.Equals("Current")).SingleOrDefault()
                : reports.Where(x => x.REPORT_ID.Equals(ControllerName)).SingleOrDefault();

            
            //var combineReportName = string.IsNullOrEmpty(report.LINE_WRAP) ? report.REPORT_NAME : $"{report.REPORT_NAME.Split('#')[0]}{report.REPORT_NAME.Split('#')[1]}";
            var combineReportName = "";
            //var combineReportName = string.IsNullOrEmpty(report.DATA_YEAR) ? report.REPORT_NAME : $"{report.REPORT_NAME}{report.DATA_YEAR}";
            return combineReportName;
        }
    }
}