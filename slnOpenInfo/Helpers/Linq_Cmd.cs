using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Common;

namespace OpenData.Helpers
{
    public class Linq_Cmd
    {
        //NorthwindDataContext ctx = new NorthwindDataContext("Data Source=.;Initial Catalog=linq;Persist Security Info=True;User ID=sa;Password=123456");

        private void Linq3()
        {
            ////增
            //t_User user = new t_User();
            //user.ID = 1;
            //user.UserName = "周洲";
            //user.Pwd = "11111";
            //ctx.t_User.InsertOnSubmit(user);
            //ctx.SubmitChanges();

            ////改
            //t_User userUpdate = ctx.t_User.SingleOrDefault(t_User => t_User.ID == 0);
            //userUpdate.UserName = "周洲改名字";
            //ctx.SubmitChanges();

            ////删
            //t_User userDelete = (from userinfo in ctx.t_User where userinfo.ID == 1 select userinfo).FirstOrDefault();
            //if (userDelete != null)
            //{
            //    ctx.t_User.DeleteOnSubmit(userDelete);
            //    ctx.SubmitChanges();
            }

        /// <summary>
        /// 熟悉Linq to sql语法
        /// </summary>
        private void Linq2()
        {
            //Customers customer = new Customers();

           // //执行普通的sql语句，查询CustomerID="ANATR"的记录
           // IEnumerable<Customers> customers = ctx.ExecuteQuery<Customers>("select * from Customers where CustomerID='ANATR'");
           // customer = customers.First();
           //// Response.Write(customer.CustomerID);

           // //使用Linq查询单条记录
           // var cus = from c in ctx.Customers where c.CustomerID.Equals("ANATR") select c;
           // customer = cus.First();
           //// Response.Write(customer.CompanyName);

           // //查询结果集，语法：from 临时表名 in 表集合 orderby 临时表名.字段名 升级序 select 临时表名
           // gdvCustomers.DataSource = from cust in ctx.Customers where cust.CustomerID != "ANATR" orderby cust.CompanyName descending select cust;
           // gdvCustomers.DataBind();
        }

    }
}