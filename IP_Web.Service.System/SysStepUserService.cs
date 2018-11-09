using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;

namespace IP_Web.Service.System
{
    public class SysStepUserService : ServiceBase<SysStepUserViewModel, SBRM_STEP_USER, SysStepUser, SBRM_STEP_USER_LOG>, ISysStepUserService
    {
        public SysStepUserService()
            : this(new SysStepUser(), new SysStepUserLog())
        {

        }
        public SysStepUserService(SysStepUser obj, SysStepUserLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SysStepUserViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public override List<SysStepUserViewModel> GetAll(Expression<Func<SBRM_STEP_USER, bool>> whereCondition)
        {
            var stepTable = ContextManager.GetObjectSet(new SBRM_STEP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupMatchTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP_MATCH(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var resultTable = from stepUser in Entity.GetAll(whereCondition)
                              join s in stepTable on stepUser.STEP_KEY equals s.STEP_KEY
                              join u in userTable on stepUser.USER_KEY equals u.USER_KEY
                              join ugm in userGroupMatchTable on stepUser.USER_KEY equals ugm.USER_KEY
                              join ug in userGroupTable on ugm.USER_GROUP_KEY equals ug.USER_GROUP_KEY
                              where stepUser.ACTIVE.Equals("Y")
                              select new SysStepUserViewModel()
                              {
                                  RPT_SEQ = stepUser.RPT_SEQ,
                                  ID = stepUser.RPT_SEQ,
                                  STEP_USER_KEY = stepUser.STEP_USER_KEY,
                                  STEP_USER_SERIAL_KEY = stepUser.STEP_USER_SERIAL_KEY,
                                  STEP_KEY = stepUser.STEP_KEY,
                                  STEP_ID = s.STEP_ID,
                                  STEP_NAME = s.STEP_NAME,
                                  USER_GROUP_NAME = ug.USER_GROUP_NAME,
                                  USER_TYPE = stepUser.USER_TYPE,
                                  USER_KEY = stepUser.USER_KEY,
                                  USER_ID = u.USER_ID,
                                  USER_NAME = u.USER_NAME,
                                  ACTIVE = stepUser.ACTIVE,
                                  TRX_DATE = stepUser.TRX_DATE,
                                  TRX_USER_KEY = stepUser.USER_KEY,
                                  TRX_USER_SERIAL_KEY = stepUser.TRX_USER_SERIAL_KEY

                              };

            return resultTable.ToList();
        }

        public override SysStepUserViewModel GetSingle(string pk)
        {
            var stepTable = ContextManager.GetObjectSet(new SBRM_STEP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupMatchTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP_MATCH(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var resultTable = from stepUser in Entity.GetAll(x => x.ACTIVE.Equals("Y"))
                              join s in stepTable on stepUser.STEP_KEY equals s.STEP_KEY
                              join u in userTable on stepUser.USER_KEY equals u.USER_KEY
                              join ugm in userGroupMatchTable on stepUser.USER_KEY equals ugm.USER_KEY
                              join ug in userGroupTable on ugm.USER_GROUP_KEY equals ug.USER_GROUP_KEY
                              where stepUser.STEP_USER_KEY.Equals(pk)
                              select new SysStepUserViewModel()
                              {
                                  RPT_SEQ = stepUser.RPT_SEQ,
                                  ID = stepUser.RPT_SEQ,
                                  STEP_USER_KEY = stepUser.STEP_USER_KEY,
                                  STEP_USER_SERIAL_KEY = stepUser.STEP_USER_SERIAL_KEY,
                                  STEP_KEY = stepUser.STEP_KEY,
                                  STEP_ID = s.STEP_ID,
                                  STEP_NAME = s.STEP_NAME,
                                  USER_GROUP_NAME = ug.USER_GROUP_NAME,
                                  USER_TYPE = stepUser.USER_TYPE,
                                  USER_KEY = stepUser.USER_KEY,
                                  USER_ID = u.USER_ID,
                                  USER_NAME = u.USER_NAME,
                                  ACTIVE = stepUser.ACTIVE,
                                  TRX_DATE = stepUser.TRX_DATE,
                                  TRX_USER_KEY = stepUser.USER_KEY,
                                  TRX_USER_SERIAL_KEY = stepUser.TRX_USER_SERIAL_KEY

                              };

            return resultTable.FirstOrDefault();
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
