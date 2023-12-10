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
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.ReportBase
{
    public class ReportDisplayFormService : ServiceBase<ReportDisplayFormViewModel, SBR_REPORT_DISPLAY_FORM, ReportDisplayForm>, IReportDisplayFormService
    {
        public string GroupType { get; }

        public string MoneyUnit { get; }

        public ReportDisplayFormService() : base(new ReportDisplayForm())
        {
            GroupType = "OpenData";
        }

        public ReportDisplayFormService(string groupType) : base(new ReportDisplayForm())
        {
            GroupType = groupType;
        }

        public override IResult Validation(ReportDisplayFormViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        private List<ReportDisplayFormViewModel> ReadData(Expression<Func<SBR_REPORT_DISPLAY_FORM, bool>> whereCondition)
        {
            List<ReportDisplayFormViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from ReportDisplayForm in db.SBR_REPORT_DISPLAY_FORM.Where(whereCondition)
                             join ReportDisplay in db.SBR_REPORT_DISPLAY on ReportDisplayForm.REPORT_ID equals ReportDisplay.REPORT_ID
                             where ReportDisplayForm.ACTIVE.Equals("Y") 
                             orderby ReportDisplayForm.SHEET_SEQ
                             select new ReportDisplayFormViewModel()
                             {                                
                                 REPORT_DISPLAY_FORM_KEY = ReportDisplayForm.REPORT_DISPLAY_FORM_KEY,                               
                                 REPORT_ID = ReportDisplayForm.REPORT_ID,
                                 REPORT_NAME = ReportDisplay.REPORT_NAME,                                
                                 VERSION = ReportDisplayForm.VERSION,
                                 SHEET_COLUMN = ReportDisplayForm.SHEET_COLUMN,
                                 SHEET_HEADER = ReportDisplayForm.SHEET_HEADER,
                                 SHEET_SEQ = (int)ReportDisplayForm.SHEET_SEQ,
                                 ACTIVE = ReportDisplayForm.ACTIVE,
                                 STATUS= ReportDisplayForm.STATUS,
                             }).AsNoTracking();
                resultTable = query.ToList();

               
                if(resultTable.Count().Equals(0))             
                    Console.WriteLine(@$"SBR_REPORT_DISPLAY_FORM,不能為0");               

                db.Dispose();
            }
            return resultTable;
        }

        public override IEnumerable<ReportDisplayFormViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override IEnumerable<ReportDisplayFormViewModel> GetAll(Expression<Func<SBR_REPORT_DISPLAY_FORM, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override ReportDisplayFormViewModel GetSingle(string pk)
        {
            ReportDisplayFormViewModel model = this.GetAll(x => x.REPORT_DISPLAY_FORM_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public string GetReportName(string ControllerName)
        {
            bool result = GetAll().Any(x => x.REPORT_ID.Equals(ControllerName) && x.VERSION.Equals("Current"));
            if (result)
            {
                return GetAll().Where(x => x.REPORT_ID.Equals(ControllerName) && x.VERSION.Equals("Current")).SingleOrDefault().REPORT_NAME;
            }
            else
            {
                return GetAll().Where(x => x.REPORT_ID.Equals(ControllerName)).SingleOrDefault().REPORT_NAME;
            }
        }
    }
}