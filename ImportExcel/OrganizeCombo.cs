using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ImportExcel
{
    public class OrganizeCombo : ComboBoxBase
    {
         public OrganizeCombo()
        {

        }

         public OrganizeCombo(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember);
        }

         public OrganizeCombo(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index)
        {
            this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index);
        }

        internal override StringBuilder BuildSql()
        {
            string Sql = @"SELECT DATA_ID AS VALUE,DATA_NAME AS IDNAME 
FROM SSYS_COMBOBOX_LIST 
WHERE DATA_TYPE='RESEARCH10' AND ACTIVE='Y' ORDER BY SORTING_CODE ";
            if (this.RowFilter != "")
                Sql = string.Format(Sql, " AND " + this.RowFilter);
            else
                Sql = string.Format(Sql, " ");
            StringBuilder sb = new StringBuilder(Sql);
            return sb;
        }
    }
}
