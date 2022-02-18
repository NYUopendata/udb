using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Linq.Expressions;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using IP_Web.Service.ReportVerification.Commands;
using IP_Web.Service.System.Interface;

namespace IP_Web.Service.ReportVerification
{
    public class QcTExpertiseErrorService : ServiceBase<QcTExpertiseErrorViewModel, QCT_EXPERTISE_ERROR, QcTExpertiseError, QCT_EXPERTISE_ERROR_LOG>, IQcTExpertiseErrorService
    {
        public QcTExpertiseErrorService()
            : this(new QcTExpertiseError(), new QcTExpertiseErrorLog())
        {
        }

        public QcTExpertiseErrorService(QcTExpertiseError obj, QcTExpertiseErrorLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QcTExpertiseErrorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public override IEnumerable<QcTExpertiseErrorViewModel> GetAll(Expression<Func<QCT_EXPERTISE_ERROR, bool>> whereCondition)
        {
            List<QcTExpertiseErrorViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from QctError in db.QCT_EXPERTISE_ERROR.Where(whereCondition)
                             join cc in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")) on QctError.ERROR_COLUMN equals cc.DATA_ID
                             join ce in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("SKILL_ERROR_CODE")) on QctError.ERROR_ID equals ce.DATA_ID
                             join u in db.SYS_B_USER on QctError.TRX_USER_KEY equals u.USER_KEY
                             where QctError.ACTIVE.Equals("Y") && u.ACTIVE.Equals("Y")
                             select new QcTExpertiseErrorViewModel()
                             {
                                 RPT_SEQ = QctError.RPT_SEQ,
                                 ID = QctError.RPT_SEQ,
                                 EXPERTISE_ERROR_KEY = QctError.EXPERTISE_ERROR_KEY,
                                 EXPERTISE_ERROR_SERIAL_KEY = QctError.EXPERTISE_ERROR_SERIAL_KEY,
                                 TEACHER_KEY = QctError.TEACHER_KEY,
                                 ERROR_COLUMN = cc.DATA_ID,
                                 ERROR_COLUMN_NAME = cc.DATA_NAME,
                                 ERROR_ID = ce.DATA_ID,
                                 ERROR_NAME = ce.DATA_NAME,
                                 COMMENT = QctError.COMMENT,
                                 ACTIVE = QctError.ACTIVE,
                                 TRX_DATE = QctError.TRX_DATE,
                                 TRX_USER_KEY = u.USER_KEY,
                                 TRX_USER_NAME = u.USER_NAME,
                             }).AsNoTracking();
                resultTable = query.AsParallel().ToList();
            }
            return resultTable;
        }

        public override QcTExpertiseErrorViewModel GetSingle(string pk)
        {
            var checkColumn = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")).AsNoTracking().ToList();
            var expertiseErrorCode = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("SKILL_ERROR_CODE")).AsNoTracking().ToList();
            var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var resultTable = from QctError in Entity.GetAll(x => x.ACTIVE.Equals("Y"))
                              join cc in checkColumn on QctError.ERROR_COLUMN equals cc.DATA_ID
                              join ce in expertiseErrorCode on QctError.ERROR_ID equals ce.DATA_ID
                              join u in userTable on QctError.TRX_USER_KEY equals u.USER_KEY
                              where QctError.EXPERTISE_ERROR_KEY.Equals(pk)
                              select new QcTExpertiseErrorViewModel()
                              {
                                  RPT_SEQ = QctError.RPT_SEQ,
                                  ID = QctError.RPT_SEQ,
                                  EXPERTISE_ERROR_KEY = QctError.EXPERTISE_ERROR_KEY,
                                  EXPERTISE_ERROR_SERIAL_KEY = QctError.EXPERTISE_ERROR_SERIAL_KEY,
                                  TEACHER_KEY = QctError.TEACHER_KEY,
                                  ERROR_COLUMN = cc.DATA_ID,
                                  ERROR_COLUMN_NAME = cc.DATA_NAME,
                                  ERROR_ID = ce.DATA_ID,
                                  ERROR_NAME = ce.DATA_NAME,
                                  COMMENT = QctError.COMMENT,
                                  ACTIVE = QctError.ACTIVE,
                                  TRX_DATE = QctError.TRX_DATE,
                                  TRX_USER_KEY = u.USER_KEY,
                                  TRX_USER_NAME = u.USER_NAME,
                              };
            return resultTable.FirstOrDefault();
        }

        public IResult AddError(AddExpteriseErrorCommand command)
        {
            QcTExpertiseErrorViewModel ErrorModel = new QcTExpertiseErrorViewModel();
            ErrorModel.EXPERTISE_ERROR_KEY = command.Seq;
            ErrorModel.EXPERTISE_ERROR_SERIAL_KEY = 1;
            ErrorModel.TEACHER_KEY = command.TeacherId;
            ErrorModel.ERROR_COLUMN = "CORRECT";
            ErrorModel.ERROR_ID = "A";
            ErrorModel.COMMENT = string.Empty;
            ErrorModel.ACTIVE = "Y";
            ErrorModel.TRX_DATE = command.TrxDate;
            ErrorModel.TRX_MODE = "AddNew";
            ErrorModel.TRX_USER_KEY = command.ApprovedUser;
            ErrorModel.TRX_USER_SERIAL_KEY = 1;
            ErrorModel.LOCAL_HOST_IP = command.ClientIP;
            ErrorModel.LOCAL_HOST_NAME = command.ClientHostName;
            return Add(ErrorModel);
        }
    }
}