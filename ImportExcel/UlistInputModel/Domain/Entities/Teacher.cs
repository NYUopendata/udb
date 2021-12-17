using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class Teacher
    {
        public string Id { get; set; }
        /// <summary>
        /// 學年度
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 自定義學校PK
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// 自定義單位識別碼
        /// </summary>
        public string UnitId { get; set; }

        /// <summary>
        /// 自定義單位名稱
        /// </summary>
        public string UnitName { get; set; }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        public string CollegeId { get; set; }

        /// <summary>
        /// 自定義學院名稱
        /// </summary>
        public string CollegeName { get; set; }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        public string ExternalDepartmentId { get; set; }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        public string DepartmentName { get; set; }

        public string Type { get; set; }

        public string EmployedState { get; set; }

        public PersonalInformation Information { get; set; }

        /// <summary>
        /// 聘書職級
        /// </summary>
        public ContractRank ContractRank { get; set; }

        /// <summary>
        /// 專兼任
        /// </summary>
        public EmploymentType EmploymentType { get; set; }

        /// <summary>
        /// 單位
        /// </summary>
        private string _Organ;

        public string Organ
        {
            get { return _Organ; }
            set { _Organ = value; }
        }

        public HighestEducation HighestEducation { get; private set; }

        /// <summary>
        /// 辦公室
        /// </summary>
        private string _Office;

        public string Office
        {
            get { return _Office; }
            set { _Office = value; }
        }

        /// <summary>
        /// 借調
        /// </summary>
        public string Secondment { get; set; }

        public Agent Agent { get; set; }
        public Contact Contact { get; private set; }

        public Teacher()
        {

        }

        internal Teacher(string teacherId, string name, string gender, string jobTitle, string contractRank)
        {
            Information = PersonalInformation.FromString(jobTitle, name, gender, teacherId);
            ContractRank = ContractRank.FromValue(contractRank);
        }
        internal Teacher(string teacherId, string name, string gender, string jobTitle, string contractRank,string expertise)
            :this(teacherId, name, gender, jobTitle, contractRank)
        {
            Information.UpdateExpertise(expertise);
        }

        public static Teacher CreateNew(string teacherId, string name, string gender, string jobTitle, string contractRank)
            => new Teacher(teacherId, name, gender, jobTitle, contractRank);

        public static Teacher CreateNew(string teacherId, string name, string gender, string jobTitle, string contractRank, string expertise)
            => new Teacher(teacherId, name, gender, jobTitle, contractRank, expertise);

        public static Teacher CreateManager(string teacherId, string name, string gender, string jobTitle, string contractRank, Contact contact, Agent agent)
            => CreateNew(teacherId, name, gender, jobTitle, contractRank)
            .UpdateType("Manager")
            .UpdateContact(contact)
            .UpdateAgent(agent);



        public static Teacher CreateTeacher(string teacherId, string name, string gender, string jobTitle, string contractRank,string employmentType, string secondment, string status, HighestEducation education,string expertise)
            => CreateNew(teacherId, name, gender, jobTitle, contractRank,expertise)
            .UpdateType("Teacher")
            .UpdateStatus(secondment, status, employmentType)
            .UpdateEducation(education);
        public Teacher UpdateType(string type)
        {
            Type = type;
            return this;
        }

        public Teacher UpdateStatus(string secondment, string status,string employmentType)
        {
            Secondment = secondment;
            EmployedState = status;
            EmploymentType = EmploymentType.FromString(employmentType);
            return this;
        }
        public Teacher UpdateEducation(HighestEducation education)
        {
            HighestEducation = education;
            return this;
        }
        public void UpdateEducation(string university, string department, string level)
        {
            HighestEducation = HighestEducation.FromString(university, department, level);
        }
        public Teacher UpdateAgent(Agent agent)
        {
            Agent = agent;
            return this;
        }
        public void UpdateAgent(string isAgency, string name)
        {
            Agent = Agent.FromString(isAgency, name);
        }
        public Teacher UpdateContact(Contact contact)
        {
            Contact = contact;
            return this;
        }
        public void UpdateContact(string areaPhone, string phone, string phoneExtension, string areaFax, string fax, string faxExtension, string email)
        {
            Contact = Contact.FromString(areaPhone, phone, phoneExtension, areaFax, fax, faxExtension, email);
        }
        public void UpdateUniversityId(string externalId)
        {
            ExternalId = externalId;
        }
        public void UpdateUnit(string id, string name)
        {
            UnitId = id;
            UnitName = name;
        }
        public void UpdateCollege(string id, string name)
        {
            CollegeId = id;
            CollegeName = name;
        }
        public void UpdateDepartment(string id, string name)
        {
            ExternalDepartmentId = id;
            DepartmentName = name;
        }
    }
}
