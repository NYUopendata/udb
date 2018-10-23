using System;
using System.Collections;
using System.Data;
using System.Xml.Serialization;

namespace IP_Web.Models
{
    [Serializable]
    public class DbParameter
    {
        private string parameterName;
        private object parameterValue;
        private Type type;
        private DbType dbType;
        private bool useDbType = false;

        public DbParameter()
        {
        }

        public string ParameterName
        {
            get { return parameterName; }
            set { parameterName = value; }
        }

        /// <summary>
        /// 取得或設定參數值
        /// </summary>
        public object Value
        {
            get { return parameterValue; }
            set
            {
                if (type != null)
                {
                    if (type == typeof(string))
                        value = " ";
                    else if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal) ||
                            type == typeof(float) || type == typeof(short) || type == typeof(byte))
                        value = 0;
                }

                parameterValue = value;
            }
        }

        /// <summary>
        /// 取得或設定參數的資料型態
        /// </summary>
        [XmlIgnore]
        public Type Type
        {
            get { return type; }
            set
            {
                type = value;

                //if (parameterValue != null && parameterValue != string.Empty)
                //    return;

                //if (value == typeof(string))
                //    parameterValue = " ";
                //else if (value == typeof(int) || value == typeof(long) || value == typeof(double) || value == typeof(decimal) ||
                //    value == typeof(float) || value == typeof(short) || value == typeof(byte))
                //    parameterValue = 0;
            }
        }

        public string TypeFullName
        {
            get { return type.FullName; }
            set { type = System.Type.GetType(value); }
        }

        /// <summary>
        /// 取得或設定參數在資料庫的型態
        /// </summary>
        public DbType DbType
        {
            get { return dbType; }
            set { dbType = value; }
        }

        /// <summary>
        /// 取得或設定此參數是否直接指定資料庫型態
        /// </summary>
        public bool UseDbType
        {
            get { return useDbType; }
            set { useDbType = value; }
        }
    }

    /// <summary>
    /// UDbCommand 參數集合
    /// </summary>
    [Serializable]
    public class DbParameters : CollectionBase
    {
        /// <summary>
        /// 建構 Command 參數集合
        /// </summary>
        public DbParameters()
        {
        }

        /// <summary>
        /// 取得參數
        /// </summary>
        /// <param name="index">索引值</param>
        /// <returns></returns>
        public DbParameter this[int index]
        {
            get { return (DbParameter)List[index]; }
        }

        /// <summary>
        /// 取得參數
        /// </summary>
        /// <param name="parameterName">索引鍵</param>
        /// <returns></returns>
        public DbParameter this[string parameterName]
        {
            get
            {
                int index = IndexOf(parameterName);

                if (index == -1)
                    return null;

                return (DbParameter)List[index];
            }
        }

        /// <summary>
        /// 判斷參數名稱的索引
        /// </summary>
        /// <param name="parameterName">參數名稱</param>
        /// <returns></returns>
        public int IndexOf(string parameterName)
        {
            if (this.List == null)
                return -1;

            int count = this.List.Count;

            for (int i = 0; i < count; i++)
            {
                if (string.Compare(parameterName, ((DbParameter)List[i]).ParameterName) == 0)
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// 判斷參數名稱的索引
        /// </summary>
        /// <param name="parameter">DB Command 參數</param>
        /// <returns></returns>
        public int IndexOf(DbParameter parameter)
        {
            return List.IndexOf(parameter);
        }

        /// <summary>
        /// 將 Command 參數加至集合中
        /// </summary>
        /// <param name="parameter">DB Command 參數</param>
        public void Add(DbParameter parameter)
        {
            List.Add(parameter);
        }

        /// <summary>
        /// 將 Command 參數加至集合中
        /// </summary>
        /// <param name="parameterName">參數名稱，需自行填入參數的前置字元，MS SQL為「@」，Oracle 為「:」</param>
        /// <param name="parameterValue">參數值</param>
        /// <param name="type">資料庫型態</param>
        public void Add(string parameterName, object parameterValue, Type type)
        {
            DbParameter param = new DbParameter();
            param.ParameterName = parameterName;
            param.Value = parameterValue;
            param.Type = type;
            param.UseDbType = false;
            List.Add(param);
        }

        /// <summary>
        /// 將 Command 參數加至集合中
        /// </summary>
        /// <param name="paramaterChar">參數的前置字元，MS SQL為「@」，Oracle 為「:」</param>
        /// <param name="parameterName">參數名稱</param>
        /// <param name="parameterValue">參數值</param>
        /// <param name="type">資料庫型態</param>
        public void Add(string paramaterChar, string parameterName, object parameterValue, Type type)
        {
            Add(string.Format("{0}{1}", paramaterChar, parameterName), parameterValue, type);
        }

        /// <summary>
        /// 將 Command 參數加至集合中
        /// </summary>
        /// <param name="parameterName">參數名稱，需自行填入參數的前置字元，MS SQL為「@」，Oracle 為「:」</param>
        /// <param name="parameterValue">參數值</param>
        /// <param name="type">資料庫型態</param>
        public void Add(string parameterName, object parameterValue, DbType dbType)
        {
            DbParameter param = new DbParameter();
            param.ParameterName = parameterName;
            param.Value = parameterValue;
            param.Type = parameterValue.GetType();
            param.DbType = dbType;
            param.UseDbType = true;
            List.Add(param);
        }

        /// <summary>
        /// 將 Command 參數加至集合中
        /// </summary>
        /// <param name="paramaterChar">參數的前置字元，MS SQL為「@」，Oracle 為「:」</param>
        /// <param name="parameterName">參數名稱</param>
        /// <param name="parameterValue">參數值</param>
        /// <param name="type">資料庫型態</param>
        public void Add(string paramaterChar, string parameterName, object parameterValue, DbType dbType)
        {
            Add(string.Format("{0}{1}", paramaterChar, parameterName), parameterValue, dbType);
        }
    }
}