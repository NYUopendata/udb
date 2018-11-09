using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ExecuteResult;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;

namespace IP_Web.Service.System
{
    public class SysUserGroupService : ServiceBase<SysUserGroupViewModel, SYS_B_USER_GROUP, SysUserGroup,SYS_B_USER_GROUP_LOG>, ISysUserGroupService
    {
        public SysUserGroupService()
            : this(new SysUserGroup(),new SysUserGrouplog())
        {

        }
        public SysUserGroupService(SysUserGroup usergroup, SysUserGrouplog usergrouplog)
            : base(usergroup, usergrouplog)
        { }

        public async Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedGroupFunctionList(Expression<Func<SYS_B_USER_GROUP, bool>> whereCondition)
        {
            List<SysUserAuthorizedFunctionViewModel> _resultList;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var userData = await (from tblUserGroupTable in db.SYS_B_USER_GROUP.Where(whereCondition).Where(x => x.ACTIVE.Equals("Y"))
                                     .Select(x => new { x.USER_GROUP_KEY, x.USER_GROUP_ID, x.USER_GROUP_NAME })
                                     join tblUserGroupFunctionTable in db.SYS_B_USER_GROUP_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.USER_GROUP_KEY, x.FUNCTION_KEY })
                                     on tblUserGroupTable.USER_GROUP_KEY equals tblUserGroupFunctionTable.USER_GROUP_KEY
                                     join tblFunctionTable in db.SYS_B_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.FUNCTION_KEY, x.FUNCTION_ID, x.FUNCTION_NAME, x.ROOT_TYPE, x.FATHER_FUNCTION_KEY, x.SUB_ITEM, x.CONTROLLER, x.ACTION, x.SEQUENCE })
                                     on tblUserGroupFunctionTable.FUNCTION_KEY equals tblFunctionTable.FUNCTION_KEY
                                     select new SysUserAuthorizedFunctionViewModel
                                     {
                                         USER_GROUP_KEY = tblUserGroupTable.USER_GROUP_KEY,
                                         USER_GROUP_ID = tblUserGroupTable.USER_GROUP_ID,
                                         USER_GROUP_NAME = tblUserGroupTable.USER_GROUP_NAME,
                                         FUNCTION_KEY = tblFunctionTable.FUNCTION_KEY,
                                         FUNCTION_ID = tblFunctionTable.FUNCTION_ID,
                                         FUNCTION_NAME = tblFunctionTable.FUNCTION_NAME,
                                         ROOT_TYPE = tblFunctionTable.ROOT_TYPE,
                                         FATHER_FUNCTION_KEY = tblFunctionTable.FATHER_FUNCTION_KEY,
                                         SUB_ITEM = tblFunctionTable.SUB_ITEM,
                                         CONTROLLER = tblFunctionTable.CONTROLLER,
                                         ACTION = tblFunctionTable.ACTION,
                                         SEQUENCE = tblFunctionTable.SEQUENCE
                                     }).AsNoTracking().ToListAsync();
                _resultList = userData;
            }
            return _resultList;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override IResult Validation(SysUserGroupViewModel entity)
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
