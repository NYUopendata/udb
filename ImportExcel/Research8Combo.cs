using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ImportExcel
{
    public class Research8Combo_PROJECT_KIND: ComboBoxBase
    {
        public Research8Combo_PROJECT_KIND()
        {

        }

         public Research8Combo_PROJECT_KIND(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember);
        }

         public Research8Combo_PROJECT_KIND(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index);
        }

        internal override StringBuilder BuildSql()
        {
            string Sql = @"SELECT DATA_ID AS VALUE,DATA_NAME AS IDNAME 
FROM SSYS_COMBOBOX_LIST 
WHERE DATA_TYPE='RESEARCH8' AND ACTIVE='Y' AND DATA_ID IN('COOPERATION','DELEGATE') ORDER BY SORTING_CODE ";
            if (this.RowFilter != "")
                Sql = string.Format(Sql, " AND " + this.RowFilter);
            else
                Sql = string.Format(Sql, " ");
            StringBuilder sb = new StringBuilder(Sql);
            return sb;
        }
    }
    public class Research8Combo_OBJECT: ComboBoxBase
    {
        public Research8Combo_OBJECT()
        {

        }

         public Research8Combo_OBJECT(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember);
        }

         public Research8Combo_OBJECT(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index);
        }

        internal override StringBuilder BuildSql()
        {
            string Sql = @"SELECT DATA_ID AS VALUE,DATA_NAME AS IDNAME 
FROM SSYS_COMBOBOX_LIST 
WHERE DATA_TYPE='RESEARCH8' AND ACTIVE='Y' AND DATA_ID IN('G','E','O') ORDER BY SORTING_CODE ";
            if (this.RowFilter != "")
                Sql = string.Format(Sql, " AND " + this.RowFilter);
            else
                Sql = string.Format(Sql, " ");
            StringBuilder sb = new StringBuilder(Sql);
            return sb;
        }
    }
}
