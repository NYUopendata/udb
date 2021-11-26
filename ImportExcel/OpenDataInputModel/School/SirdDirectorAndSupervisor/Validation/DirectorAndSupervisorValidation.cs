using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Validation
{
    public class DirectorAndSupervisorValidation
    {
        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();
        private  List<ValidationResult> _errors;

        private DirectorAndSupervisor _entity;
        public DirectorAndSupervisorValidation(DirectorAndSupervisor entity)
        {
            _entity = entity;
            _errors = new List<ValidationResult>();
        }

        public bool Validate()
        {
            DateTime validateTime = DateTime.Parse($"{int.Parse(_entity.Year) + 1911}/10/15");
            if (string.IsNullOrEmpty(_entity.CorporateName))
            {
                var message = $"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},學校財團法人名稱：{ "空白"}";
                Console.WriteLine(message);
                _errors.Add(ValidationResult.CreateNew(nameof(_entity.CorporateName), message));
            }
            if (string.IsNullOrEmpty(_entity.Gender))
                Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},性別：{ "空白"}");
            if (string.IsNullOrEmpty(_entity.BeginDate) || string.IsNullOrEmpty(_entity.EndDate))
                Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},本屆任期起日{_entity.BeginDate}," +
                    $"本屆任期迄日：{_entity.EndDate}，本屆任期起日或本屆任期迄日：{ "空白"}");
            else
            {
                if (DateTime.Parse(_entity.EndDate.ToString()) < DateTime.Parse(_entity.BeginDate.ToString()))
                    Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},本屆任期起日{_entity.BeginDate}," +
                        $"本屆任期迄日：{_entity.EndDate}，本屆任期迄日<本屆任期起日");
                if (DateTime.Parse(_entity.BeginDate.ToString()) < validateTime.AddYears(-4))
                    Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},本屆任期起日{_entity.BeginDate}," +
                        $"本屆任期迄日：{_entity.EndDate},本屆任期起日超過現在日期4年前以上");

                if (DateTime.Parse(_entity.EndDate.ToString()) > validateTime.AddYears(4))
                    Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},本屆任期起日{_entity.BeginDate}," +
                        $"本屆任期迄日：{_entity.EndDate},本屆任期迄日超過現在日期4年後以上");
                bool TodayIsBetweenBeginDateAndEndDate = false;
                if (validateTime > DateTime.Parse(_entity.BeginDate.ToString()))
                    if (validateTime < DateTime.Parse(_entity.EndDate.ToString()))
                        TodayIsBetweenBeginDateAndEndDate = true;
                if (!TodayIsBetweenBeginDateAndEndDate)
                    Console.WriteLine($"姓名：{_entity.Name},類別：{_entity.JobTitle},學校代碼：{_entity.UniversityId},學校名稱:{_entity.UniversityName},本屆任期起日{_entity.BeginDate}," +
                        $"本屆任期迄日：{_entity.EndDate},本屆任期起迄日未包含現在日期");
                
            }
            return _errors.Count() == 0;
        }
    }
}
