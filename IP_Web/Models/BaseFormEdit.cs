using System.Data;

namespace IP_Web.Models
{
    public class BaseFormEdit
    {
        private DataSet dsMaster;                               //主要編輯資料  DataSet
        private DataSet dsLog;                                  //log編輯資料  DataSet
        private DataSet dsAttr;                                 //屬性編輯資料 DataSet
        private DataSet dsAttrOriginal;                         //屬性編輯資料 DataSet 的初始Table
        private DataSet dsOther = new DataSet();                //其它自行加入的資料 DataSet

        private DataTable dtMaster;   //主要編輯資料  DataTable
        private DataTable dtLog;      //log編輯資料  DataTable
        private DataTable dtAttr;     //屬性編輯資料 DataTable

        internal bool isReadOnly = true;

        #region Attribute : CurrentFormMode

        /// <summary>
        /// 目前編輯畫面所屬的狀態，會修改Group的Text
        /// </summary>
        public BaseForm.FormMode CurrentFormMode
        {
            get;
            set;
        }

        #endregion Attribute : CurrentFormMode
    }
}