using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;

namespace C1MvcQueryCheck.Models
{
    public class ModelHelper<T>
    {
        public static List<T> GetModel(T model, DataTable dtInput)
        {
            Type t = model.GetType();
            PropertyInfo[] property = t.GetProperties(BindingFlags.GetProperty | BindingFlags.Public | BindingFlags.Instance);
            List<T> ttt = new List<T>();
            for (int i = 0; i < dtInput.Rows.Count; i++)
            {
                DataRow dr = dtInput.Rows[i];
                Type tc = model.GetType();


                object o = Activator.CreateInstance(tc);
                foreach (PropertyInfo p in property)
                {
                    foreach (DataColumn col in dtInput.Columns)
                    {
                        if (p.Name.ToUpper() == col.ColumnName.ToUpper())
                        {
                            PropertyInfo pp = o.GetType().GetProperty(p.Name);
                            if (col.DataType == typeof(System.Int32))
                            {
                                if (pp.PropertyType.ToString() == typeof(System.String).ToString())
                                    pp.SetValue(o, dr[col.ColumnName] == DBNull.Value ? null : dr[col.ColumnName].ToString(), null);
                                else
                                    pp.SetValue(o, dr[col.ColumnName] == DBNull.Value ? null : dr[col.ColumnName], null);
                            }
                            else
                            {
                                if (pp.PropertyType.ToString() == typeof(System.String).ToString())
                                    pp.SetValue(o, dr[col.ColumnName] == DBNull.Value ? null : dr[col.ColumnName].ToString(), null);
                                else
                                    pp.SetValue(o, dr[col.ColumnName] == DBNull.Value ? null : dr[col.ColumnName], null);
                            }
                        }
                    }
                }
                ttt.Add((T)o);
            }
            return ttt;
        }

        public static IQueryable<T> GetQueryable(T model, DataTable dtInput)
        {
            List<T> list = GetModel(model, dtInput);
            return list.AsQueryable();
        }

        public static T GetModel(T model, DataRow drInput)
        {
            Type t = model.GetType();
            PropertyInfo[] property = t.GetProperties(BindingFlags.GetProperty | BindingFlags.Public | BindingFlags.Instance);
            Type type = model.GetType();
            object o = Activator.CreateInstance(type);
            foreach (PropertyInfo p in property)
            {
                foreach (DataColumn col in drInput.Table.Columns)
                {
                    if (p.Name.ToUpper() == col.ColumnName.ToUpper())
                    {
                        PropertyInfo pinfo = o.GetType().GetProperty(p.Name);
                        if (col.DataType == typeof(System.Int32) || col.DataType == typeof(System.Int16))
                        {
                            pinfo.SetValue(o, drInput[col.ColumnName] == DBNull.Value ? null : drInput[col.ColumnName], null);
                        }
                        else
                        {
                            pinfo.SetValue(o, drInput[col.ColumnName] == DBNull.Value ? "" : drInput[col.ColumnName], null);
                        }
                        break;
                    }
                }
            }
            return (T)o;

        }

        public static DataTable LINQToDataTable(IEnumerable<T> varlist)
        {
            DataTable dtReturn = new DataTable();
            // column names 
            PropertyInfo[] oProps = null;
            if (varlist == null) return dtReturn;
            foreach (T rec in varlist)
            {
                // Use reflection to get property names, to create table, Only first time, others 
                if (oProps == null)
                {
                    oProps = ((Type)rec.GetType()).GetProperties();
                    foreach (PropertyInfo pi in oProps)
                    {
                        Type colType = pi.PropertyType;

                        if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                        {
                            colType = colType.GetGenericArguments()[0];
                        }
                        dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
                    }
                }
                DataRow dr = dtReturn.NewRow();
                foreach (PropertyInfo pi in oProps)
                {
                    dr[pi.Name] = pi.GetValue(rec, null) == null ? DBNull.Value : pi.GetValue
                    (rec, null);
                }
                dtReturn.Rows.Add(dr);
            }
            return dtReturn;
        }

        private DataTable ListToDataTable(List<T> listObj)
        {
            DataTable objDt = new DataTable();
            if (listObj.GetType() == typeof(System.Data.DataTable))
            {
                objDt = listObj.AsDataTable();
            }
            return objDt;
        }
    }
}