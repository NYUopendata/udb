using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;


//StaticForms.cs檔有在使用(2016/04/08 by kuo chuan)
namespace OpenData.Models
{   
    //宣告為靜態類別,使用時.不用new,即可使用
    static class Extensions
    {
        public static DataTable AsDataTable<T>(this IEnumerable<T> enum_Object)
        {
            //建立一個DataTable, TableName = "Generated"
            DataTable dtTemp = new DataTable("Generated");

            try
            {
                //取得列舉資料
                T T_Data = enum_Object.FirstOrDefault();

                if (T_Data == null)
                {
                    //回傳空的DataTable
                    return dtTemp;
                }

                //取得T_Data欄位名稱和型態
                PropertyInfo[] properties = T_Data.GetType().GetProperties();

                //設定DataTable每一個欄位
                foreach (PropertyInfo piCol in properties)
                {
                    //將欄位名稱和型態加至dtTemp
                    dtTemp.Columns.Add(piCol.Name, piCol.PropertyType);
                }

                //設定DataTable每一列
                foreach (T tRow in enum_Object)
                {
                    //dtTemp新增一筆
                    DataRow row = dtTemp.NewRow();

                    foreach (PropertyInfo piCol in properties)
                    {
                        //每一筆欄位塞入值
                        row[piCol.Name] = tRow.GetType().InvokeMember(piCol.Name, BindingFlags.GetProperty, null, tRow, null);
                    }

                    dtTemp.Rows.Add(row);
                }

            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }

            return dtTemp;
        }
    }
    
}