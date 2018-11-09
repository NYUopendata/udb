using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class SysUserGroupFunctionService : ServiceBase<SysUserGroupFunctionViewModel, SYS_B_USER_GROUP_FUNCTION, SysUserGroupFunction, SYS_B_USER_GROUP_FUNCTION_LOG>, ISysUserGroupFunctionService
    {
        public SysUserGroupFunctionService()
            : this(new SysUserGroupFunction(), new SysUserGroupFunctionLog())
        {

        }
        public SysUserGroupFunctionService(SysUserGroupFunction obj, SysUserGroupFunctionLog log)
            : base(obj, log)
        { }

        public override List<SysUserGroupFunctionViewModel> GetAll()
        {
            var functionTable = ContextManager.GetObjectSet(new SYS_B_FUNCTION(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var user = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var resultTable = from userGroupFunction in Entity.GetAll(x => x.ACTIVE.Equals("Y"))
                              join UG in userGroupTable on userGroupFunction.USER_GROUP_KEY equals UG.USER_GROUP_KEY
                              join F in functionTable on userGroupFunction.FUNCTION_KEY equals F.FUNCTION_KEY
                              join U in user on userGroupFunction.TRX_USER_KEY equals U.USER_KEY
                              where UG.ACTIVE.Equals("Y") && F.ACTIVE.Equals("Y")
                              select new SysUserGroupFunctionViewModel()
                              {
                                  RPT_SEQ = userGroupFunction.RPT_SEQ,
                                  ID = userGroupFunction.RPT_SEQ,
                                  USER_GROUP_FUN_KEY = userGroupFunction.USER_GROUP_FUN_KEY,
                                  USER_GROUP_FUN_SERIAL_KEY = userGroupFunction.USER_GROUP_FUN_SERIAL_KEY,
                                  USER_GROUP_KEY = userGroupFunction.USER_GROUP_KEY,
                                  USER_GROUP_ID = UG.USER_GROUP_ID,
                                  USER_GROUP_NAME = UG.USER_GROUP_NAME,
                                  FUNCTION_KEY = userGroupFunction.FUNCTION_KEY,
                                  FUNCTION_ID = F.FUNCTION_ID,
                                  FUNCTION_NAME = F.FUNCTION_NAME,
                                  TRX_USER_KEY = U.USER_KEY,
                                  TRX_USER_NAME = U.USER_NAME,
                                  TRX_DATE = userGroupFunction.TRX_DATE
                              };
            
            return resultTable.ToList();
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override IResult Validation(SysUserGroupFunctionViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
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
