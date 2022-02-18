using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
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
    public class QcTeacherExpertiseService : ServiceBase<QcTeacherExpertiseViewModel, QC_TEACHER_EXPERTISE, QcTeacherExpertise, QC_TEACHER_EXPERTISE_LOG>
        , IQcTeacherExpertiseService
    {
        private ISysSequenceService _seq;
        private IQcTExpertiseErrorService _qcTExpertiseError;
        private ISwipEntityService _swipEntity;
        public QcTeacherExpertiseService(
            ISysSequenceService seq
            , IQcTExpertiseErrorService qcTExpertiseError
            , ISwipEntityService swipEntity)
            : this(new QcTeacherExpertise(), new QcTeacherExpertiseLog())
        {
            _seq = seq;
            _qcTExpertiseError = qcTExpertiseError;
            _swipEntity = swipEntity;
        }

        public QcTeacherExpertiseService(QcTeacherExpertise obj, QcTeacherExpertiseLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QcTeacherExpertiseViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<QcTeacherExpertiseViewModel> ReadData(Expression<Func<QC_TEACHER_EXPERTISE, bool>> whereCondition)
        {
            List<QcTeacherExpertiseViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from Qct in db.QC_TEACHER_EXPERTISE.Where(whereCondition)
                             join p in db.SYS_B_PERIOD on Qct.PERIOD_KEY equals p.PERIOD_KEY
                             join U in db.SYS_B_UNIVERSITY on Qct.UNIVERSITY_KEY equals U.UNIVERSITY_KEY
                             join T in db.SYS_B_TEACHER on Qct.TEACHER_KEY equals T.TEACHER_KEY
                             join sqcm in db.SQCM_UNIVERSITY on  U.UNIVERSITY_KEY equals sqcm.UNIVERSITY_KEY
                             join swip in db.SWIP_ENTITY on sqcm.UNIVERSITY_KEY equals swip.ENTITY_KEY
                             where U.ACTIVE.Equals("N")
                             && swip.ENTITY_STATUS.Equals("QC")
                             //&& p.YEAR.Equals(110)
                             //&& Qct.CHECK_STATUS.Equals("N")
                             && T.ACTIVE.Equals("N") && T.TEACHER_TYPE.Equals("Teacher")
                             orderby U.UNIVERSITY_ID, Qct.UNIT_NAME
                             select new QcTeacherExpertiseViewModel()
                             {
                                 RPT_SEQ = Qct.RPT_SEQ,
                                 ID = Qct.RPT_SEQ,
                                 QC_TEACHER_KEY = Qct.QC_TEACHER_KEY,
                                 QC_TEACHER_SERIAL_KEY = Qct.QC_TEACHER_SERIAL_KEY,
                                 PERIOD_KEY = Qct.PERIOD_KEY,
                                 UNIVERSITY_KEY = Qct.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = U.UNIVERSITY_ID,
                                 UNIVERSITY_NAME = U.UNIVERSITY_NAME,
                                 UNIT_NAME = Qct.UNIT_NAME,
                                 TEACHER_KEY = Qct.TEACHER_KEY,
                                 TEACHER_NAME = T.TEACHER_NAME,
                                 EXPERTISE = T.EXPERTISE,
                                 HIS_EXPERTISE = Qct.HIS_EXPERTISE,
                                 CHECK_STATUS = Qct.CHECK_STATUS
                             })
                             //.Concat(
                             //from Qct in db.QC_TEACHER_EXPERTISE.Where(whereCondition)
                             //    //from tw in db.SYS_B_TEACHER_WRONG.Where(x => x.TEACHER_WRONG_KEY.Equals(Qct.TEACHER_KEY)).DefaultIfEmpty()
                             //join U in db.SYS_B_UNIVERSITY on Qct.UNIVERSITY_KEY equals U.UNIVERSITY_KEY
                             //join T in db.SYS_B_TEACHER_WRONG on Qct.TEACHER_KEY equals T.TEACHER_WRONG_KEY
                             //where U.ACTIVE.Equals("N") 
                             ////&& Qct.CHECK_STATUS.Equals("N") 
                             //&& T.ACTIVE.Equals("N") && T.TEACHER_TYPE.Equals("Teacher")
                             //orderby U.UNIVERSITY_ID, Qct.UNIT_NAME
                             //select new QcTeacherExpertiseViewModel()
                             //{
                             //    RPT_SEQ = Qct.RPT_SEQ,
                             //    ID = Qct.RPT_SEQ,
                             //    QC_TEACHER_KEY = Qct.QC_TEACHER_KEY,
                             //    QC_TEACHER_SERIAL_KEY = Qct.QC_TEACHER_SERIAL_KEY,
                             //    PERIOD_KEY = Qct.PERIOD_KEY,
                             //    UNIVERSITY_KEY = Qct.UNIVERSITY_KEY,
                             //    UNIVERSITY_ID = U.UNIVERSITY_ID,
                             //    UNIVERSITY_NAME = U.UNIVERSITY_NAME,
                             //    UNIT_NAME = Qct.UNIT_NAME,
                             //    TEACHER_KEY = Qct.TEACHER_KEY,
                             //    TEACHER_NAME = T.TEACHER_NAME,
                             //    EXPERTISE = T.EXPERTISE,
                             //    HIS_EXPERTISE = Qct.HIS_EXPERTISE,
                             //    CHECK_STATUS = Qct.CHECK_STATUS
                             //})
                             
                             .OrderBy(x => x.UNIVERSITY_ID).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override IEnumerable<QcTeacherExpertiseViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override IEnumerable<QcTeacherExpertiseViewModel> GetAll(Expression<Func<QC_TEACHER_EXPERTISE, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QcTeacherExpertiseViewModel GetSingle(string pk)
        {
            QcTeacherExpertiseViewModel model = this.GetAll(x => x.QC_TEACHER_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public IResult ExptertiseValidated(TeacherExpertiseValidatedCommand command)
        {
            Result result = new Result();
            result.InnerResults.Add(ChageStatus(command.TeacherId, command.ApprovedUser, command.ClientIP, command.ClientHostName));
            result.InnerResults.Add(AddError(command.TeacherId, command.ApprovedUser, command.ClientIP, command.ClientHostName));
            return result;
        }

        public IResult ChageStatus(string teacherId,string approvedUser,string ip,string hostName)
        {
            QcTeacherExpertiseViewModel objTeacherExpertise = GetSingle(x => x.QC_TEACHER_KEY.Equals(teacherId));
            objTeacherExpertise.QC_TEACHER_SERIAL_KEY += 1;
            objTeacherExpertise.CHECK_STATUS = "Y";
            objTeacherExpertise.TRX_MODE = "Modify";
            objTeacherExpertise.TRX_USER_KEY = approvedUser;
            objTeacherExpertise.LOCAL_HOST_IP = ip;
            objTeacherExpertise.LOCAL_HOST_NAME = hostName;
            return Update(objTeacherExpertise);
        }

        public IResult AddError(string teacherId, string approvedUser, string ip, string hostName)
            => _qcTExpertiseError.AddError(new AddExpteriseErrorCommand(_seq.GetsysKey("SEQ_RPT"),teacherId, approvedUser, _seq.GetSysDateTime(), ip, hostName));

        public IResult ValidateFinished(ValidateFinishedCommand command)
            => _swipEntity.ValidateFinished(command.EntityKey,command.ApprovedUser, _seq.GetSysDateTime(), command.ClientIP, command.ClientHostName);
    }
}