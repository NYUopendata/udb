using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity;
using Infrastructure.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Validation
{
    public class EmploymentCounselorValidation
    {
        private EmploymentCounselor _entity;
        public EmploymentCounselorValidation(EmploymentCounselor entity)
        {
            _entity = entity;
        }

        public bool Validate()
        {
            if (_entity.Counselist.Value < 0 || _entity.EmploymentCounselist < 0)
            {
                Console.WriteLine($"學年度：{_entity.Period.Year},學期：{_entity.Period.Semester},學校代碼：{_entity.University.Id},學校名稱：{_entity.University.Name},專兼任：{_entity.Regular.Value},是否具有專業證照：{_entity.HaveLicense.Value},輔導人員：{_entity.Counselist.Value},就業輔導人員數：{_entity.EmploymentCounselist.Value},錯誤原因：人數<0");
                return false;
            }
            return true;
            //if (requirementList.Any(x => x.YEAR == create.YEAR
            // && x.SEMESTER == create.SEMESTER
            // && x.UNIVERSITY_ID == create.UNIVERSITY_ID && x.SERVICE_KIND == create.SERVICE_KIND && x.HAVE_LICENSE == create.HAVE_LICENSE))
            //{
            //    
            //}
        }
    }
}
