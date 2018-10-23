using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace IP_Web.Models
{
    [Serializable]
    public class UDbCommand
    {
        private string cmdText;
        private DbParameters parameters;
        private DataRowState rowState;

        /// <summary>
        /// 取得或設定資料庫 SQL 指令
        /// </summary>
        public string CommandText
        {
            get { return cmdText; }
            set { cmdText = value; }
        }

        /// <summary>
        /// 取得資料庫 SQL 指令的參數集合
        /// </summary>
        public DbParameters Parameters
        {
            get
            {
                if (parameters == null)
                    parameters = new DbParameters();

                return parameters;
            }
        }

        /// <summary>
        /// 取得或設定此 Command 要執行的狀態，當使用 UDbCommands 更新資料時才需使用
        /// </summary>
        public DataRowState CommandState
        {
            get { return rowState; }
            set { rowState = value; }
        }

        /// <summary>
        /// 取得易讀取的 SQL 指令
        /// </summary>
        public string Sql
        {
            get { return ToString(); }
        }

        /// <summary>
        /// 建構資料指執行指令物件
        /// </summary>
        public UDbCommand()
        {
        }

        /// <summary>
        /// 將此資料庫指令物件，轉成可閱讀的 SQL 指令
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string sql = cmdText == null ? string.Empty : cmdText;
            int paramCount = Parameters.Count;

            //改成用迴圈來處理 Parameter 的值，因為程式可能產生例如 @COL_NAME1 跟 @COL_NAME10 的參數，
            //如果用 foreach 的話，@COL_NAME10 可能會轉成 @COL_NAME1 的值，後面再加上0，
            //例如 @COL_NAME1 的值是 'ABC'，則 @COL_NAME10 會變成「'ABC'0」，這樣執行會報錯
            for (int i = paramCount - 1; i >= 0; i--)
            {
                DbParameter param = parameters[i];
                sql = sql.Replace(param.ParameterName, string.Format("'{0}'", param.Value.ToString().Replace("'", "''")));
            }

            //foreach (UDbParameter param in Parameters)
            //{
            //    sql = sql.Replace(param.ParameterName, string.Format("'{0}'", param.Value.ToString().Replace("'", "''")));
            //}

            return sql;
        }

        internal static UDbCommand GetUDbCommand(DataRow dr, string[] pkColumnName, bool setCommandText)
        {
            UDbCommand cmd = new UDbCommand();
            cmd.CommandState = dr.RowState;

            switch (dr.RowState)
            {
                case DataRowState.Added:
                    SetDataRowAddCommand(dr, pkColumnName, cmd, setCommandText);
                    break;

                case DataRowState.Modified:
                    SetDataRowModifyCommand(dr, pkColumnName, cmd, setCommandText);
                    break;

                case DataRowState.Deleted:
                    SetDataRowDeleteCommand(dr, pkColumnName, cmd, setCommandText);
                    break;

                default:
                    return null;
            }

            return cmd;
        }

        internal static void SetDataRowAddCommand(DataRow dr, string[] pkColumnName, UDbCommand cmd, bool setCommandText)
        {
            DataTable dt = dr.Table;
            string strSql = @"INSERT INTO {0}
({1})
VALUES
({2})";
            StringBuilder sbColumns = new StringBuilder();
            StringBuilder sbParaCols = new StringBuilder();

            int clMCount = dt.Columns.Count;

            for (int i = 0; i < clMCount; i++)
            {
                if (setCommandText)
                {
                    if (i > 0)
                    {
                        sbColumns.AppendLine(",");
                        sbParaCols.AppendLine(",");
                    }

                    sbColumns.Append(dt.Columns[i].ColumnName);
                    sbParaCols.AppendFormat("{0}{1}", DBParameterChar.ParamChar, dt.Columns[i].ColumnName);
                }

                cmd.Parameters.Add(DBParameterChar.ParamChar, dt.Columns[i].ColumnName, dr[dt.Columns[i]], dt.Columns[i].DataType);
            }

            if (setCommandText)
                cmd.CommandText = string.Format(strSql, dt.TableName, sbColumns.ToString(), sbParaCols.ToString());
        }

        internal static void SetDataRowModifyCommand(DataRow dr, string[] pkColumnName, UDbCommand cmd, bool setCommandText)
        {
            if (pkColumnName.Length == 0)
                throw new Exception("Table must have Primary Key !");

            DataTable dt = dr.Table;
            int clMCount = dt.Columns.Count;

            StringBuilder sbSqlM = new StringBuilder(string.Format("UPDATE {0} SET ", dt.TableName));

            for (int i = 0; i < clMCount; i++)
            {
                if (setCommandText)
                {
                    if (i > 0)
                        sbSqlM.AppendLine(",");

                    sbSqlM.AppendFormat("{0} = {1}{0} ", dt.Columns[i].ColumnName, DBParameterChar.ParamChar);
                }

                cmd.Parameters.Add(DBParameterChar.ParamChar, dt.Columns[i].ColumnName, dr[dt.Columns[i]], dt.Columns[i].DataType);
            }

            if (setCommandText)
            {
                for (int i = 0; i < pkColumnName.Length; i++)
                {
                    if (i == 0)
                        sbSqlM.Append("WHERE ");
                    else
                        sbSqlM.Append("\nAND ");

                    sbSqlM.AppendFormat("{0} = {1}{0}", pkColumnName[i], DBParameterChar.ParamChar);
                }
            }

            if (setCommandText)
                cmd.CommandText = sbSqlM.ToString();
        }

        internal static void SetDataRowDeleteCommand(DataRow dr, string[] pkColumnName, UDbCommand cmd, bool setCommandText)
        {
            if (pkColumnName.Length == 0)
                throw new Exception("Table must have Primary Key !");

            dr.RejectChanges();
            DataTable dt = dr.Table;
            int clMCount = dt.Columns.Count;

            StringBuilder sbSqlM = new StringBuilder(string.Format("DELETE FROM {0} ", dt.TableName));

            for (int i = 0; i < pkColumnName.Length; i++)
            {
                if (setCommandText)
                {
                    if (i == 0)
                        sbSqlM.Append("WHERE ");
                    else
                        sbSqlM.Append("\nAND ");

                    sbSqlM.AppendFormat("{0} = {1}{0}", pkColumnName[i], DBParameterChar.ParamChar);
                }

                cmd.Parameters.Add(DBParameterChar.ParamChar, pkColumnName[i], dr[pkColumnName[i]], dt.Columns[pkColumnName[i]].DataType);
            }

            if (setCommandText)
                cmd.CommandText = sbSqlM.ToString();

            dr.Delete();
        }

        /// <summary>
        /// 依 DataTable 的狀態，取得 UDbCommand 的集合
        /// </summary>
        /// <param name="dt">欲更新資料的 DataTable</param>
        /// <param name="pkColumns">資料表的主索引欄位</param>
        /// <returns></returns>
        public static List<UDbCommand> GetUDbCommands(DataTable dt, string[] pkColumns)
        {
            List<UDbCommand> lstCmd = new List<UDbCommand>();

            //UDbCommand cmd = null;

            foreach (DataRow dr in dt.Rows)
            {
                UDbCommand cmd = GetUDbCommand(dr, pkColumns, true);

                if (cmd != null)
                    lstCmd.Add(GetUDbCommand(dr, pkColumns, true));
                //cmd = new UDbCommand(dr, pkColumns);
                //lstCmd.Add(cmd);
            }

            return lstCmd;
        }

        /// <summary>
        /// 依 DataTable 的狀態，取得 UDbCommand 的集合
        /// </summary>
        /// <param name="dt">欲更新資料的 DataTable</param>
        /// <param name="module">直接與資料庫連線的模組，為CClient 或是 SAPServer</param>
        /// <returns></returns>
        public static List<UDbCommand> GetUDbCommands(DataTable dt, IServer module)
        {
            if (module == null)
                return null;

            List<string> lstPk = new List<string>();

            //if (!UDbCommand.DicTableStructs.ContainsKey(dt.TableName))
            //{
            //    DataTable dtTmp = module.GetDataSetSchema(dt.TableName).Tables[0];

            //    if (!DicTableStructs.ContainsKey(dt.TableName))
            //        DicTableStructs.Add(dt.TableName, dtTmp.Clone());
            //}

            //DataTable dtUpdate = DicTableStructs[dt.TableName].Clone();
            DataTable dtUpdate = module.GetDataSetSchema(dt.TableName).Tables[0];

            for (int i = 0; i < dtUpdate.PrimaryKey.Length; i++)
            {
                lstPk.Add(dtUpdate.PrimaryKey[i].ColumnName);
            }

            int rowCount = dt.Rows.Count;
            DataRow dr = null;

            for (int i = 0; i < rowCount; i++)
            {
                dr = dt.Rows[i];

                switch (dr.RowState)
                {
                    case DataRowState.Added:
                    case DataRowState.Modified:
                    case DataRowState.Deleted:
                        dtUpdate.ImportRow(dr);
                        break;
                }
            }

            List<UDbCommand> lstCmd = new List<UDbCommand>();

            UDbCommand cmd = null;

            //int index = 0;
            foreach (DataRow dr1 in dtUpdate.Rows)
            {
                cmd = GetUDbCommand(dr1, lstPk.ToArray(), true);

                if (cmd != null)
                    lstCmd.Add(cmd);

                //if (index > 0 && cmd.CommandText.Equals(lstCmd[index - 1].CommandText))
                //    cmd.CommandText = "";

                //index++;
            }

            return lstCmd;
        }
    }
}