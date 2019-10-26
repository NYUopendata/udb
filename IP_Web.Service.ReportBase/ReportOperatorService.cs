using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.ReportBase
{
    public class ReportOperatorService : ServiceBase<ReportOperatorViewModel, SBR_REPORT_OPERATOR, ReportOperator, SBR_REPORT_OPERATOR_LOG>, IReportOperatorService
    {
        public ReportOperatorService() : base(new ReportOperator(), new ReportOperatorLog())
        {
        }

        public override IResult Validation(ReportOperatorViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        private List<ReportOperatorViewModel> ReadData(Expression<Func<SBR_REPORT_OPERATOR, bool>> whereCondition)
        {
            List<ReportOperatorViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from tblReportOperator in db.SBR_REPORT_OPERATOR.Where(whereCondition)
                             join tblReportDisplay in db.SBR_REPORT_DISPLAY on tblReportOperator.REPORT_DISPLAY_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                             join tblUserGroup in db.SYS_B_USER_GROUP on tblReportOperator.OPERATOR_KEY equals tblUserGroup.USER_GROUP_KEY
                             where tblReportOperator.ACTIVE.Equals("Y") && tblReportOperator.OPERATOR_TYPE.Equals("Group")
                             select new ReportOperatorViewModel()
                             {
                                 RPT_SEQ = tblReportOperator.RPT_SEQ,
                                 REPORT_OPERATOR_KEY = tblReportOperator.REPORT_OPERATOR_KEY,
                                 REPORT_OPERATOR_SERIAL_KEY = tblReportOperator.REPORT_OPERATOR_SERIAL_KEY,
                                 REPORT_DISPLAY_KEY = tblReportDisplay.REPORT_DISPLAY_KEY,
                                 REPORT_ID = tblReportDisplay.REPORT_ID,
                                 REPORT_NAME = tblReportDisplay.REPORT_NAME,
                                 OPERATOR_ID = tblUserGroup.USER_GROUP_ID,
                                 OPERATOR_NAME = tblUserGroup.USER_GROUP_NAME,
                                 //USER_KEY = tbluser.USER_KEY,
                                 //USER_ID = tbluser.USER_ID,
                                 //USER_NAME = tbluser.USER_NAME,
                                 OPERATOR_TYPE = tblReportOperator.OPERATOR_TYPE,
                                 OPERATOR_STATUS = tblReportOperator.OPERATOR_STATUS,
                                 ACTIVE = tblReportOperator.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override IEnumerable<ReportOperatorViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override IEnumerable<ReportOperatorViewModel> GetAll(Expression<Func<SBR_REPORT_OPERATOR, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override ReportOperatorViewModel GetSingle(string pk)
        {
            ReportOperatorViewModel model = this.GetAll(x => x.REPORT_OPERATOR_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public bool IsReportAuditOperator(string ReportName, string UserName)
        {
            List<ReportOperatorViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from tblReportOperator in db.SBR_REPORT_OPERATOR
                             join tblReportDisplay in db.SBR_REPORT_DISPLAY on tblReportOperator.REPORT_DISPLAY_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                             join tblUserGroup in db.SYS_B_USER_GROUP on tblReportOperator.OPERATOR_KEY equals tblUserGroup.USER_GROUP_KEY
                             join tblUserGroupMatch in db.SYS_B_USER_GROUP_MATCH on tblUserGroup.USER_GROUP_KEY equals tblUserGroupMatch.USER_GROUP_KEY
                             join tblUser in db.SYS_B_USER on tblUserGroupMatch.USER_KEY equals tblUser.USER_KEY
                             where tblReportOperator.ACTIVE.Equals("Y") && tblReportOperator.OPERATOR_TYPE.Equals("Group")
                             select new ReportOperatorViewModel()
                             {
                                 RPT_SEQ = tblReportOperator.RPT_SEQ,
                                 REPORT_OPERATOR_KEY = tblReportOperator.REPORT_OPERATOR_KEY,
                                 REPORT_OPERATOR_SERIAL_KEY = tblReportOperator.REPORT_OPERATOR_SERIAL_KEY,
                                 REPORT_DISPLAY_KEY = tblReportDisplay.REPORT_DISPLAY_KEY,
                                 REPORT_ID = tblReportDisplay.REPORT_ID,
                                 REPORT_NAME = tblReportDisplay.REPORT_NAME,
                                 OPERATOR_ID = tblUserGroup.USER_GROUP_ID,
                                 OPERATOR_NAME = tblUserGroup.USER_GROUP_NAME,
                                 USER_KEY = tblUser.USER_KEY,
                                 USER_ID = tblUser.USER_ID,
                                 USER_NAME = tblUser.USER_NAME,
                                 OPERATOR_TYPE = tblReportOperator.OPERATOR_TYPE,
                                 OPERATOR_STATUS = tblReportOperator.OPERATOR_STATUS,
                                 ACTIVE = tblReportOperator.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable.Any(x => x.REPORT_NAME.Equals(ReportName) && x.USER_NAME.Equals(UserName));
        }
    }
}