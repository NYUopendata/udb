// Test-only adapters. Original reader/AppService/projection bodies are generated separately.
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using ImportExcel;
using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel;
using ImportExcel.OpenDataInputModel.Shared;

namespace IPWeb.Ulist.LegacyOracle
{
    public sealed record OracleReferences(string PeriodKey, IReadOnlyList<(string Name, string Id)> Cities,
        IReadOnlyList<(string Key, string SchoolSystem, string DataId)> Systems);

    // These are in-memory cells, not an alternative Excel parser. The original GetCellValue body runs unchanged.
    public sealed class IRow
    {
        public IReadOnlyList<Cell> Cells { get; }
        public IRow(IEnumerable<string> values) => Cells = values.Select((v,i) => new Cell(v,i)).ToArray();
        public Cell GetCell(int index) => Cells[index];
    }
    public sealed record RichText(string String);
    public sealed record Cell(string Value, int ColumnIndex)
    {
        public RichText RichStringCellValue => new RichText(Value);
        public override string ToString() => Value;
    }
    internal static class Public
    {
        internal enum YN { N, Y }
        internal static readonly AsyncLocal<OracleReferences> References = new AsyncLocal<OracleReferences>();
        public static string GetCountID(string name) => References.Value.Cities.FirstOrDefault(c => c.Name == name).Id ?? "";
        public static string GetSchoolSystembyID(string id) => References.Value.Systems.FirstOrDefault(s => s.SchoolSystem == id).Key ?? "";
        public static string GetSchoolSystembyDataBaseCode(string id) => References.Value.Systems.FirstOrDefault(s => s.DataId == id).Key ?? "";
    }
    internal static class IPEntities
    {
        // Replace only the clock infrastructure, never a business calculation.
        public static string GetSysDateTime() => "1970/01/01 00:00:00";
    }

    public sealed partial class LegacyProjection
    {
        private readonly LegacyApplication app = new LegacyApplication();
        private string IMPORT_TYPE;
        private string DATA_SOURCE;

        /// <summary>
        /// Compare field projection, not parent selection or row eligibility. Each call has fresh parents/teacher state,
        /// preserving the user's independent teacher-row requirement. Database keys remain placeholders.
        /// </summary>
        public static IReadOnlyDictionary<string, object> Project(string sheet, string table,
            IReadOnlyDictionary<string, string> standard, string provider, string section, OracleReferences references,
            string delivery)
        {
            var previous = Public.References.Value;
            Public.References.Value = references;
            try { return new LegacyProjection { IMPORT_TYPE = section.ToUpperInvariant(), DATA_SOURCE = provider }.Run(sheet,table,standard,delivery); }
            finally { Public.References.Value = previous; }
        }

        private static (IRow Headers, IRow Row) PrepareCells(string sheet, IReadOnlyDictionary<string,string> standard, string delivery)
        {
            var fields = new Dictionary<string,string>(standard);
            string Raw(string key) => fields.TryGetValue(key,out var value) ? value : "";
            // The public standard has normalized header names. These aliases only adapt the old reader's labels.
            foreach (var key in new[] { "校庫行政主管唯一識別碼", "校庫學術主管唯一識別碼", "校庫教師唯一識別碼" })
                fields[key] = Raw("校庫人員唯一識別碼");
            fields["電子郵件信箱"] = Raw("電子郵件");
            fields["學術專長及研究"] = Raw("學術專長");
            if (sheet is "學院主管" or "院聘教師" or "系所主管" or "系聘教師") fields["單位名稱"] = Raw("學院名稱");
            // Explicit user-approved preprocessing that was performed manually before the old program.
            if (sheet == "校區") fields["公函發送地"] = delivery ?? "";
            if (sheet.EndsWith("主管",StringComparison.Ordinal) && new[] { "Y", "y", "是" }.Contains(Raw("是否代理").Trim()))
                fields["代理人姓名"] = Raw("教師姓名");
            return (new IRow(fields.Keys),new IRow(fields.Values));
        }

        private IReadOnlyDictionary<string, object> Run(string sheet, string table, IReadOnlyDictionary<string,string> standard, string delivery)
        {
            var (headers,row) = PrepareCells(sheet,standard,delivery);
            string Text(string key) => GetCellValue(row,headers,key);
            var period = Public.References.Value.PeriodKey;
            if (sheet == "學校")
            {
                AddUniversity(row,headers);
                AddUniversityRow(app.GetUniversity(Text("校庫學校唯一識別碼")),"school-key",period);
                return Result(InsertUniversityDataTable);
            }
            app.AddUniversity(new AddUniversityCommand { ExternalId=Text("校庫學校唯一識別碼"),BuildType="公立",Url="https://fixture.test" });
            var school = app.GetUniversity(Text("校庫學校唯一識別碼"));
            if (sheet == "沿革")
            { Details(row,headers); AddUniversityDetailRow(school.Histories.Single(),"school-key","history-key"); return Result(InsertUniversityDetailDataTable); }
            if (sheet == "校區")
            { AddArea(row,headers); AddUniversityAreaRow(school.Locations.Single(),"school-key"); return Result(InsertUniversityAreaDataTable); }
            if (sheet == "行政單位")
            { AddUnit(row,headers); AddUnitRow(school.UnitList.Single(),"school-key"); return Result(InsertUnitDataTable); }
            var collegeCommand = new AddCollegeCommand { ExternalId=Text("校庫學校唯一識別碼"),CollegeId=Text("校庫學院唯一識別碼"),CollegeName=Text("學院名稱") };
            app.AddCollege(collegeCommand); var college = school.Colleges.Single();
            if (table == "SYS_B_COLLEGE") { AddCollegeRow(college,"school-key"); return Result(InsertCollegeDataTable); }
            if (table == "SYS_B_COLLEGE_WRONG") { AddErrorCollegeRow(collegeCommand); return Result(InsertErrrorCollegeDataTable); }
            var departmentCommand = sheet == "學系" ? ReadDepartment(row,headers) : new AddDepartmentCommand
            { ExternalId=Text("校庫學校唯一識別碼"),CollegeId=Text("校庫學院唯一識別碼"),ExternalDepartmentId=Text("校庫學系唯一識別碼") };
            app.AddDepartment(departmentCommand); var department = college.Departments.Single();
            if (table == "SYS_B_DEPARTMENT") { AddDepartmentRow(department,period); return Result(InsertDepartmentDataTable); }
            if (table == "SYS_B_DEPARTMENT_WRONG") { AddErrorDepartmentRow(departmentCommand); return Result(InsertErrorDepartmentDataTable); }
            if (table == "SYS_B_COLLEGE_GROUP") { AddCollegeGroupRow(college,department,"group-key"); return Result(InsertCollegeGroupDataTable); }
            if (sheet == "學制")
            {
                var command = ReadProgram(row,headers);
                if (table == "SYS_B_DEP_DET_WRONG")
                { command.Comment="無法匯入資料列"; AddErrorSchoolSystemRow(command); return Result(InsertErrorSchoolSystemDataTable); }
                app.AddEduSystem(command); AddSchoolSystemRow(department,department.SystemList.Single()); return Result(InsertSchoolSystemDataTable);
            }
            ErrorRow<Teacher> created = sheet switch
            {
                "行政主管" => app.AddManager(CreateAddAdminManagerCommand(row,headers)),
                "行政教師" => app.AddTeacher(CreateAddAdminTeacherCommand(row,headers)),
                "學院主管" => app.AddManager(CreateAddCollegeManagerCommand(row,headers)),
                "院聘教師" => app.AddTeacher(CreateAddCollegeTeacherCommand(row,headers)),
                "系所主管" => app.AddManager(CreateAddDepartmentManagerCommand(row,headers)),
                "系聘教師" => app.AddTeacher(CreateAddDepartmentTeacherCommand(row,headers)),
                _ => throw new InvalidOperationException("UnsupportedOracleSheet")
            };
            var teacher = created.Data;
            switch (table)
            {
                case "SYS_B_TEACHER": AddTeacherRow(teacher,period); return Result(InsertTeacherDataTable);
                case "SYS_B_TEACHER_WRONG": AddErrorTeacherRow(teacher,period); return Result(InsertErrorTeacherDataTable);
                case "SYS_B_UNI_TEA": AddUniversityTeacherRow(teacher,"school-key","appointment-key"); return Result(InsertUniversityTeacherDataTable);
                case "SYS_B_COL_TEA": AddCollegeTeacherRow(college,teacher,"appointment-key"); return Result(InsertCollegeTeacherDataTable);
                case "SYS_B_DEP_TEA": AddDepartmentTeacherRow(department,teacher,"appointment-key"); return Result(InsertDepartmentTeacherDataTable);
                default: throw new InvalidOperationException("UnsupportedOracleTarget");
            }
        }
        private static IReadOnlyDictionary<string,object> Result(DataTable table)
        {
            if (table.Rows.Count != 1) throw new InvalidOperationException("OracleDidNotProduceSingleRow");
            return table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName,c => table.Rows[0][c] == DBNull.Value ? null : table.Rows[0][c]);
        }
    }
}
