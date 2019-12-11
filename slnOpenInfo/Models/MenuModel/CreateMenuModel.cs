using Infrastructure.UI.MenuList;
using IP_Web.Domain.System;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OpenData.Models.MenuModel
{
    public sealed  class CreateMenuModel
    {
        public static List<MenuList> CreateMenuListModel(string groupId)
        {
            ISysUserGroupService groupService = new SysUserGroupService();
            //List<SysUserAuthorizedFunctionViewModel> GroupFuunctionList = await groupService.GetAuthorizedGroupFunctionList(x => x.USER_GROUP_ID.Equals(groupId));
            SysUserGroup userGroup = new SysUserGroup();
            SysUserGroupFunction userGroupFunction = new SysUserGroupFunction();
            SysFunction function = new SysFunction();
            var userData = (from userGroupTable in userGroup.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking()
                            join userGroupFunctionTable in userGroupFunction.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userGroupTable.USER_GROUP_KEY equals userGroupFunctionTable.USER_GROUP_KEY
                            join functionTable in function.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userGroupFunctionTable.FUNCTION_KEY equals functionTable.FUNCTION_KEY
                            where userGroupTable.USER_GROUP_ID.Equals(groupId)
                            select new SysUserAuthorizedFunctionViewModel
                            {
                                USER_GROUP_KEY = userGroupTable.USER_GROUP_KEY,
                                USER_GROUP_ID = userGroupTable.USER_GROUP_ID,
                                USER_GROUP_NAME = userGroupTable.USER_GROUP_NAME,
                                FUNCTION_KEY = functionTable.FUNCTION_KEY,
                                FUNCTION_ID = functionTable.FUNCTION_ID,
                                FUNCTION_NAME = functionTable.FUNCTION_NAME,
                                ROOT_TYPE = functionTable.ROOT_TYPE,
                                FATHER_FUNCTION_KEY = functionTable.FATHER_FUNCTION_KEY,
                                SUB_ITEM = functionTable.SUB_ITEM,
                                CONTROLLER = functionTable.CONTROLLER,
                                ACTION = functionTable.ACTION,
                                SEQUENCE = functionTable.SEQUENCE
                            }).ToList();
            return CreatMenu(userData);
        }

        private static List<MenuList> CreatMenu(List<SysUserAuthorizedFunctionViewModel> functionList)
        {
            List<SysUserAuthorizedFunctionViewModel> queryList = functionList;
            List<MenuList> menuList = new List<MenuList>();
            foreach (var item in functionList.Where(x => x.ROOT_TYPE.Equals("Root") && x.FATHER_FUNCTION_KEY.Equals("N")).OrderBy(x => x.SEQUENCE))
            {
                MenuList rootItem = new MenuList();
                rootItem.MenuItem = CreateMenuItem(item, queryList.Where(x => x.FATHER_FUNCTION_KEY != "N").OrderBy(x => x.SEQUENCE).ToList());
                menuList.Add(rootItem);
            }
            return menuList;
        }

        private static MvcMenuItem CreateMenuItem(SysUserAuthorizedFunctionViewModel item, List<SysUserAuthorizedFunctionViewModel> functionList)
        {
            MvcMenuItem menu = new MvcMenuItem();
            menu.Text = item.FUNCTION_NAME;
            menu.Role = item.USER_GROUP_ID;
            menu.ControllerName = item.CONTROLLER;
            menu.ActionName = item.ACTION;
            IEnumerable<SysUserAuthorizedFunctionViewModel> subItemList = functionList.Where(x => x.FATHER_FUNCTION_KEY.Equals(item.FUNCTION_KEY)).OrderBy(x => x.SEQUENCE);
            if (subItemList.Count() > 0)
            {
                foreach (var subitem in subItemList)
                {
                    menu.ChildList.Add(CreateMenuItem(subitem, functionList));
                }
            }
            return menu;
        }
    }
}