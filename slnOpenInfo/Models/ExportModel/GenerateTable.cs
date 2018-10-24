using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;

namespace OpenData.Models.ExportModel
{


    public static class GenerateTable
    {
        public static DataTable Generate<T>(this IEnumerable<T> enum_Object, string[] columnList)
        {
            //建立一個DataTable, TableName = "Generated"
            DataTable dtTemp = new DataTable("Generated");

            //挑選model欄位
            //string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_NAME", "COUNTY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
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
                foreach (string col in columnList)
                {
                    //將欄位名稱和型態加至dtTemp
                    PropertyInfo piCol = properties.SingleOrDefault(x => x.Name.Equals(col));
                    dtTemp.Columns.Add(piCol.Name, piCol.PropertyType);
                }


                ////設定DataTable每一個欄位
                //foreach (PropertyInfo piCol in properties)
                //{

                //    //將欄位名稱和型態加至dtTemp
                //    dtTemp.Columns.Add(piCol.Name, piCol.PropertyType);
                //}

                //設定DataTable每一列
                foreach (T tRow in enum_Object)
                {
                    //dtTemp新增一筆
                    DataRow row = dtTemp.NewRow();

                    //foreach (PropertyInfo piCol in properties)
                    foreach (string col in columnList)
                    {
                        PropertyInfo piCol = properties.SingleOrDefault(x => x.Name.Equals(col));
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