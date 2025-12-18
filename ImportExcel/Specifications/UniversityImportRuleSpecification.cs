using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using IP_Web.Domain.Specifications;

namespace ImportExcel.Specifications
{
    public class ImportRuleViolation
    {
        public ImportRuleViolation(string universityKey, string dataKey, string tableName, string errorDataForm, string errorDataKind, string comment)
        {
            UniversityKey = universityKey;
            DataKey = dataKey;
            TableName = tableName;
            ErrorDataForm = errorDataForm;
            ErrorDataKind = errorDataKind;
            Comment = comment;
        }

        public string UniversityKey { get; }
        public string DataKey { get; }
        public string TableName { get; }
        public string ErrorDataForm { get; }
        public string ErrorDataKind { get; }
        public string Comment { get; }
    }

    public class UniversityImportRuleEvaluator
    {
        private readonly UniversityHasManagerSpecification _universityHasManagerSpecification = new UniversityHasManagerSpecification();
        private readonly UniversityHasAreaSpecification _universityHasAreaSpecification = new UniversityHasAreaSpecification();
        private readonly UniversityHasCollegeSpecification _universityHasCollegeSpecification = new UniversityHasCollegeSpecification();

        private readonly ContactPhoneIsValidSpecification _contactPhoneIsValidSpecification = new ContactPhoneIsValidSpecification();
        private readonly ContactFaxIsValidSpecification _contactFaxIsValidSpecification = new ContactFaxIsValidSpecification();
        private readonly EmailIsValidSpecification _emailIsValidSpecification = new EmailIsValidSpecification();
        private readonly PersonalNameIsValidSpecification _nameIsValidSpecification = new PersonalNameIsValidSpecification();
        private readonly ExpertiseIsCleanSpecification _expertiseIsCleanSpecification = new ExpertiseIsCleanSpecification();
        private readonly ExpertiseLengthIsValidSpecification _expertiseLengthIsValidSpecification = new ExpertiseLengthIsValidSpecification();

        private readonly LocationHasPostCodeSpecification _locationHasPostCodeSpecification = new LocationHasPostCodeSpecification();
        private readonly LocationAddressIsCleanSpecification _locationAddressIsCleanSpecification = new LocationAddressIsCleanSpecification();

        private readonly UnitWebsiteIsValidSpecification _unitWebsiteIsValidSpecification = new UnitWebsiteIsValidSpecification();


        private readonly DepartmentWebsiteIsValidSpecification _departmentWebsiteIsValidSpecification = new DepartmentWebsiteIsValidSpecification();
        private readonly DepartmentHasManagerWhenRecruitingSpecification _departmentHasManagerWhenRecruitingSpecification = new DepartmentHasManagerWhenRecruitingSpecification();
        private readonly DepartmentHasSchoolSystemSpecification _departmentHasSchoolSystemSpecification = new DepartmentHasSchoolSystemSpecification();


        private readonly SchoolSystemRequiredYearIsValidSpecification _schoolSystemRequiredYearIsValidSpecification = new SchoolSystemRequiredYearIsValidSpecification();
        private readonly SchoolSystemMaxRequiredYearIsValidSpecification _schoolSystemMaxRequiredYearIsValidSpecification = new SchoolSystemMaxRequiredYearIsValidSpecification();
        private readonly SchoolSystemRequiredCreditIsValidSpecification _schoolSystemRequiredCreditIsValidSpecification = new SchoolSystemRequiredCreditIsValidSpecification();

        public IEnumerable<ImportRuleViolation> Evaluate(Organization organization, string universityKey)
        {
            var violations = new List<ImportRuleViolation>();
            if (organization == null)
                return violations;

            if (!_universityHasManagerSpecification.IsSatisfiedBy(organization))
            {
                violations.Add(new ImportRuleViolation(universityKey, string.Empty, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管"));
            }

            if (!_universityHasAreaSpecification.IsSatisfiedBy(organization))
            {
                violations.Add(new ImportRuleViolation(universityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區"));
            }

            foreach (var teacher in organization.EmployeeList)
            {
                if (teacher?.Type == "Manager")
                {
                    if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_PHONE", "行政主管電話格式"));
                    if (!_contactFaxIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_FAX", "行政主管傳真格式"));
                    if (!_emailIsValidSpecification.IsSatisfiedBy(teacher.Contact.Email))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_MAIL", "行政主管電子郵件格式"));
                    if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_STRING", "行政主管姓名亂碼"));
                }

                if (IsTeacher(teacher))
                {
                    if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師姓名亂碼"));
                    if (!_expertiseIsCleanSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長亂碼"));
                    if (!_expertiseLengthIsValidSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                        violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長字數超過"));
                }
            }

            foreach (var area in organization.Locations)
            {
                if (!_locationHasPostCodeSpecification.IsSatisfiedBy(area))
                    violations.Add(new ImportRuleViolation(universityKey, area.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_AREA_ID", "郵遞區號錯誤"));
                var locationContact = BuildTelecomContact(area?.Phone, area?.Fax);

                if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(locationContact))
                    violations.Add(new ImportRuleViolation(universityKey, area.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_PHONE", "校區電話格式錯誤"));
                if (!_contactFaxIsValidSpecification.IsSatisfiedBy(locationContact))
                    violations.Add(new ImportRuleViolation(universityKey, area.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_FAX", "校區傳真格式錯誤"));
                if (!_locationAddressIsCleanSpecification.IsSatisfiedBy(area))
                    violations.Add(new ImportRuleViolation(universityKey, area.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_STRING", "校區地址亂碼"));
            }

            foreach (var unit in organization.UnitList)
            {
                var unitContact = BuildContact(unit?.AREA_PHONE, unit?.PHONE, unit?.EXTENSION, unit?.AREA_FAX, CleanFaxNumber(unit?.FAX), string.Empty, string.Empty);

                if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(unitContact))
                    violations.Add(new ImportRuleViolation(universityKey, unit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_PHONE", "單位電話格式"));
                if (!_contactFaxIsValidSpecification.IsSatisfiedBy(unitContact))
                    violations.Add(new ImportRuleViolation(universityKey, unit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_FAX", "單位傳真格式"));
                if (!_emailIsValidSpecification.IsSatisfiedBy(unit?.E_MAIL))
                    violations.Add(new ImportRuleViolation(universityKey, unit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_MAIL", "單位電子郵件格式"));
                if (!_unitWebsiteIsValidSpecification.IsSatisfiedBy(unit))
                    violations.Add(new ImportRuleViolation(universityKey, unit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_WEBSITE", "網址格式錯誤"));
            }

            if (!_universityHasCollegeSpecification.IsSatisfiedBy(organization))
            {
                violations.Add(new ImportRuleViolation(universityKey, string.Empty, "SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院"));
                return violations;
            }

            foreach (var college in organization.Colleges)
            {
                bool hasManager = false;
                bool totalDepartmentIsNotRecruit = false;

                foreach (var teacher in college.Employees)
                {
                    if (teacher.Type == "Manager")
                        hasManager = true;

                    if (teacher?.Type == "Manager")
                    {
                        if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_PHONE", "學院主管電話格式"));
                        if (!_contactFaxIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_FAX", "學院主管傳真格式"));
                        if (!_emailIsValidSpecification.IsSatisfiedBy(teacher.Contact.Email))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_MAIL", "學院主管電子郵件格式"));
                        if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼"));
                    }

                    if (IsTeacher(teacher))
                    {
                        if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師姓名亂碼"));
                        if (!_expertiseIsCleanSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師學術專長亂碼"));
                        if (!_expertiseLengthIsValidSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                            violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "學院聘教師學術專長字數超過"));
                    }
                }

                if (!college.Departments.Any())
                {
                    violations.Add(new ImportRuleViolation(universityKey, college.CollegeKey, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系"));
                }

                foreach (var department in college.Departments)
                {
                    if (!_departmentWebsiteIsValidSpecification.IsSatisfiedBy(department))
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_WEBSITE", "網址格式錯誤"));
                    var departmentContact = BuildContact(department?.Area_Phone, department?.Phone, department?.EXTENSION, department?.Area_Fax, CleanFaxNumber(department?.Fax), string.Empty, department?.Email);

                    if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(departmentContact))
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_PHONE", "學系電話格式"));
                    if (!_contactFaxIsValidSpecification.IsSatisfiedBy(departmentContact))
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_FAX", "學系傳真格式"));
                    if (!_emailIsValidSpecification.IsSatisfiedBy(department?.Email))
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_MAIL", "學系電子郵件格式"));

                    foreach (var teacher in department.Employees)
                    {
                        if (teacher?.Type == "Manager")
                        {
                            if (!_contactPhoneIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_PHONE", "學系主管電話格式"));
                            if (!_contactFaxIsValidSpecification.IsSatisfiedBy(teacher.Contact))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_FAX", "學系主管傳真格式"));
                            if (!_emailIsValidSpecification.IsSatisfiedBy(teacher.Contact.Email))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_MAIL", "學系主管電子郵件格式"));
                            if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_STRING", "學系主管姓名亂碼"));
                        }
                        if (IsTeacher(teacher))
                        {
                            if (!_nameIsValidSpecification.IsSatisfiedBy(teacher.Information))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師姓名亂碼"));
                            if (!_expertiseIsCleanSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長亂碼"));
                            if (!_expertiseLengthIsValidSpecification.IsSatisfiedBy(teacher.Information?.Expertise))
                                violations.Add(new ImportRuleViolation(universityKey, teacher.Id, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長字數超過"));
                        }
                    }

                    if (!_departmentHasManagerWhenRecruitingSpecification.IsSatisfiedBy(department))
                    {
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_DEP_M", "學系無任何主管"));
                        totalDepartmentIsNotRecruit = true;
                    }

                    foreach (var edu in department.SystemList)
                    {
                        if (!_schoolSystemRequiredYearIsValidSpecification.IsSatisfiedBy(edu))
                            violations.Add(new ImportRuleViolation(universityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                        if (!_schoolSystemMaxRequiredYearIsValidSpecification.IsSatisfiedBy(edu))
                            violations.Add(new ImportRuleViolation(universityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                        if (!_schoolSystemRequiredCreditIsValidSpecification.IsSatisfiedBy(edu))
                            violations.Add(new ImportRuleViolation(universityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                    }

                    if (!_departmentHasSchoolSystemSpecification.IsSatisfiedBy(department))
                        violations.Add(new ImportRuleViolation(universityKey, department.DepartmentKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制"));
                }

                var collegeManagerContext = new CollegeManagerContext(college, totalDepartmentIsNotRecruit);
                if (collegeManagerContext.DepartmentRequiresManager && !hasManager && !collegeManagerContext.IsExempted)
                {
                    violations.Add(new ImportRuleViolation(universityKey, college.CollegeKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_COL_M", "學院無任何學院主管"));
                }
            }

            return violations;
        }

        private static Contact BuildTelecomContact(Telecom phone, Telecom fax, string email = "")
        {
            if (phone == null && fax == null && string.IsNullOrEmpty(email))
                return null;

            return Contact.FromString(phone?.AreaNumber, phone?.Number, phone?.Extension, fax?.AreaNumber, fax?.Number, fax?.Extension, email);
        }

        private static Contact BuildContact(string areaPhone, string phone, string phoneExtension, string areaFax, string fax, string faxExtension, string email)
        {
            if (string.IsNullOrEmpty(areaPhone) && string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(areaFax) && string.IsNullOrEmpty(fax) && string.IsNullOrEmpty(email))
                return null;

            return Contact.FromString(areaPhone, phone, phoneExtension, areaFax, fax, faxExtension, email);
        }

        private static string CleanFaxNumber(string fax)
        {
            if (string.IsNullOrEmpty(fax))
                return fax;

            var hashIndex = fax.IndexOf('#');
            return hashIndex >= 0 ? fax.Substring(0, hashIndex) : fax;
        }

        private static bool IsTeacher(Teacher teacher)
            => teacher?.Type == "Teacher";
    }

    #region Specifications

    public class UniversityHasManagerSpecification : ISpecification<Organization>
    {
        public bool IsSatisfiedBy(Organization entity)
            => entity?.EmployeeList.Any(x => x.Type == "Manager") == true;
    }

    public class UniversityHasAreaSpecification : ISpecification<Organization>
    {
        public bool IsSatisfiedBy(Organization entity)
            => entity?.Locations.Any() == true;
    }

    public class UniversityHasCollegeSpecification : ISpecification<Organization>
    {
        public bool IsSatisfiedBy(Organization entity)
            => entity?.Colleges.Any() == true;
    }

    public class ContactPhoneIsValidSpecification : ISpecification<Contact>
    {
        public bool IsSatisfiedBy(Contact entity)
            => entity == null || entity.CheckPhone();
    }

    public class ContactFaxIsValidSpecification : ISpecification<Contact>
    {
        public bool IsSatisfiedBy(Contact entity)
            => entity == null || entity.CheckFax();
    }

    public class EmailIsValidSpecification : ISpecification<string>
    {
        public bool IsSatisfiedBy(string email)
            => EmailValidation.IsValidEmail(email);
    }

    public class PersonalNameIsValidSpecification : ISpecification<PersonalInformation>
    {
        public bool IsSatisfiedBy(PersonalInformation entity)
        {
            if (entity == null)
                return true;
            return !entity.ErrorName();
        }
    }

    public class ExpertiseIsCleanSpecification : ISpecification<Expertise>
    {
        public bool IsSatisfiedBy(Expertise entity)
        {
            if (entity == null)
                return true;
            return !entity.Validate();
        }
    }

    public class ExpertiseLengthIsValidSpecification : ISpecification<Expertise>
    {
        public bool IsSatisfiedBy(Expertise entity)
        {
            if (entity == null)
                return true;
            return !entity.Validate();
        }
    }

    public class LocationHasPostCodeSpecification : ISpecification<Location>
    {
        public bool IsSatisfiedBy(Location entity)
            => !string.IsNullOrEmpty(entity?.Address.PostCode) && entity.Address.PostCode != "NULL";
    }

    public class LocationAddressIsCleanSpecification : ISpecification<Location>
    {
        public bool IsSatisfiedBy(Location entity)
        {
            if (entity == null)
                return true;
            return !entity.Address.Detail.Contains("?") && !entity.Name.Contains("&#");
        }
    }

    public class UnitWebsiteIsValidSpecification : ISpecification<Unit>
    {
        public bool IsSatisfiedBy(Unit entity)
            => entity == null || EmailValidation.WebSiteIsValid(entity.WEB_ADDRESS);
    }


    public class DepartmentWebsiteIsValidSpecification : ISpecification<Department>
    {
        public bool IsSatisfiedBy(Department entity)
            => entity == null || EmailValidation.WebSiteIsValid(entity.Web_Address);
    }

    public class DepartmentHasManagerWhenRecruitingSpecification : ISpecification<Department>
    {
        private readonly string[] _schoolSystemTypes = new[] { "一般系所", "院設班別/學位學程" };

        public bool IsSatisfiedBy(Department entity)
        {
            if (entity == null)
                return true;

            bool hasManager = entity.Employees.Any(x => x.Type == "Manager");
            if (hasManager)
                return true;

            return !entity.SystemList.Any(x => x.Stop.Equals("Y") && _schoolSystemTypes.Contains(x.SchoolSystemType));
        }
    }

    public class DepartmentHasSchoolSystemSpecification : ISpecification<Department>
    {
        public bool IsSatisfiedBy(Department entity)
            => entity?.SystemList.Any() == true;
    }


    public class SchoolSystemRequiredYearIsValidSpecification : ISpecification<SchoolSystem>
    {
        public bool IsSatisfiedBy(SchoolSystem entity)
        {
            if (entity == null || entity.Stop != "Y")
                return true;

            return entity.Required_Year != 0 && !entity.Required_Year.Equals(decimal.Zero);
        }
    }

    public class SchoolSystemMaxRequiredYearIsValidSpecification : ISpecification<SchoolSystem>
    {
        public bool IsSatisfiedBy(SchoolSystem entity)
        {
            if (entity == null || entity.Stop != "Y")
                return true;

            return entity.Max_Required_Year != 0 && !entity.Max_Required_Year.Equals(decimal.Zero);
        }
    }

    public class SchoolSystemRequiredCreditIsValidSpecification : ISpecification<SchoolSystem>
    {
        public bool IsSatisfiedBy(SchoolSystem entity)
        {
            if (entity == null || entity.Stop != "Y")
                return true;

            var isEmptyComment = entity.Comment.Contains("不分");
            return entity.Required_Credit != 0 && !entity.Required_Credit.Equals(decimal.Zero) || isEmptyComment;
        }
    }

    #endregion

    internal static class EmailValidation
    {
        public static bool IsValidEmail(string emailAddress)
        {
            if (string.IsNullOrEmpty(emailAddress))
                return false;
            if (emailAddress.Contains("無"))
                return true;
            try
            {
                var mail = new MailAddress(emailAddress);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool WebSiteIsValid(string website)
        {
            if (string.IsNullOrEmpty(website))
                return false;
            if (website.Contains("無"))
                return true;
            return Uri.TryCreate(website, UriKind.Absolute, out Uri _);
        }
    }

    internal class CollegeManagerContext
    {
        public CollegeManagerContext(College college, bool departmentRequiresManager)
        {
            College = college;
            DepartmentRequiresManager = departmentRequiresManager;
        }

        public College College { get; }
        public bool DepartmentRequiresManager { get; }
        public bool IsExempted => College?.Name.Contains("不分院") == true;
    }
}
