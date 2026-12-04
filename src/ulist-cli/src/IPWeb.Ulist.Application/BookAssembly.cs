using System.Globalization;
using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.Application;

public sealed record BookRequest(ImportScope Scope, string Source);
public sealed record BookRow(IReadOnlyDictionary<string,string> Values)
{
    public string this[string column] => Values.TryGetValue(column, out var value) ? value : throw new ArgumentException("MissingBookColumn");
}
public sealed record BookSnapshot(BookRequest Request, string ImportFingerprint, string Collation, IReadOnlyList<string> Providers,
    IReadOnlyList<BookRow> SourceSchools, IReadOnlyDictionary<string,IReadOnlyList<BookRow>> Tables, string ContentHash, string QueryRulesHash = "");
public sealed record BookCell(string Text, string Alignment);
public sealed record BookTable(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<BookCell>> Rows);
public sealed record BookCampus(string Name, string Address, string Phone, string Fax);
public sealed record BookCollege(string Key, string Name, BookTable Managers);
public sealed record BookSchool(long RowId, string Key, string SourceRowId, string Provider, string Name, string Website,
    string HistoryDates, string Comment, IReadOnlyList<BookCampus> Campuses, BookTable Administrators,
    IReadOnlyList<BookCollege> Colleges, BookTable OtherUnits);
public sealed record BookSchoolDisposition(string SourceRowId, string Key, string Status, string Reason, int Instances);
public sealed record BookFilePlan(string FileName, IReadOnlyList<BookSchool> Schools);
public sealed record BookPlan(BookSnapshot Snapshot, int UniversitiesPerFile, IReadOnlyList<BookFilePlan> Files,
    IReadOnlyList<BookSchoolDisposition> Results);
public interface IBookQueryService
{
    Task<BookSnapshot> ReadAsync(BookRequest request, CancellationToken cancellationToken = default);
}

/// <summary>將一次載入的書冊查詢快照組成內容；不查資料庫，不改變SQL已決定的排序及重複次數。</summary>
public sealed class BookAssemblyService
{
    public BookPlan Build(BookSnapshot snapshot, int universitiesPerFile = 10)
    {
        if (universitiesPerFile < 1) throw new ArgumentException("InvalidUniversitiesPerFile");
        var source = snapshot.SourceSchools.ToDictionary(r=>r["UNIVERSITY_KEY"], StringComparer.Ordinal);
        var campuses = Group("Campuses"); var history = Group("History"); var administrators = Group("Administrators");
        var colleges = Group("Colleges"); var other = Group("OtherUnits");
        var academic = snapshot.Tables["AcademicManagers"].ToLookup(r=>(r["UNIVERSITY_KEY"],r["COLLEGE_KEY"]));
        var schools = new List<BookSchool>(); var ids = new HashSet<long>();
        foreach (var row in snapshot.Tables["Universities"])
        {
            var id = long.Parse(row["ROWID"], CultureInfo.InvariantCulture); var key = row["UNIVERSITY_KEY"];
            if (id <= 0 || !ids.Add(id) || !source.TryGetValue(key,out var origin)) throw new ArgumentException("InvalidBookSchoolIdentity");
            var areas = campuses[key].Select(a=>
            {
                var contact = BookCampusContactDisplay.Apply(a["AREA_PHONE_NUMBER"],a["PHONE"],a["EXTENSION"],a["AREA_FAX_NUMBER"],a["FAX"]);
                return new BookCampus(a["AREA_NAME"],$"({a["ADDRESS_NUMBER"]}){a["ADDRESS"]}",contact.Phone,contact.Fax);
            }).ToArray();
            var collegeRows = colleges[key].Select(c=>new BookCollege(c["COLLEGE_KEY"],c["COLLEGE_NAME"],Table(academic[(key,c["COLLEGE_KEY"])],
                ["院系所名稱","學制","職稱","姓名","電話號碼","分機","傳真號碼","E-Mail"],
                ["DEPARTMENT_NAME","DEP_DET_NAME","JOB_TITLE","TEACHER_NAME","PHONE","EXTENSION","FAX","EMAIL"],
                ["Left","Left","Center","Center","Center","Center","Center","Left"],true))).ToArray();
            schools.Add(new(id,key,origin["SOURCE_ROW_ID"],origin["PROVIDER"],row["UNIVERSITY_NAME"],row["WEB_ADDRESS"],
                string.Join('、',history[key].Select(h=>h["DATE"])),row["COMMENT"],areas,
                Table(administrators[key],["職稱","姓名","電話號碼","分機","傳真號碼","E-Mail"],
                    ["ORGAN","TEACHER_NAME","PHONE","EXTENSION","FAX","EMAIL"],["Left","Center","Center","Center","Center","Left"],false),
                collegeRows,Table(other[key],["單位名稱","職稱","姓名","電話號碼","分機","傳真號碼","E-Mail"],
                    ["ORGAN","JOB_TITLE","TEACHER_NAME","PHONE","EXTENSION","FAX","EMAIL"],["Left","Center","Center","Center","Center","Center","Left"],true)));
        }
        var counts = schools.GroupBy(s=>s.Key).ToDictionary(g=>g.Key,g=>g.Count());
        var results = snapshot.SourceSchools.Select(r=>new BookSchoolDisposition(r["SOURCE_ROW_ID"],r["UNIVERSITY_KEY"],
            counts.ContainsKey(r["UNIVERSITY_KEY"])?"Selected":"Excluded",
            counts.GetValueOrDefault(r["UNIVERSITY_KEY"]) switch { 0=>"LegacySchoolSelectionExcluded",1=>"Selected",_=>"LegacyDictionaryMultiplicity" },
            counts.GetValueOrDefault(r["UNIVERSITY_KEY"]))).ToArray();
        var files = schools.Chunk(universitiesPerFile).Select(chunk=>new BookFilePlan($"{chunk[0].RowId}-{chunk[^1].RowId}.docx",chunk)).ToArray();
        return new(snapshot,universitiesPerFile,files,results);
        ILookup<string,BookRow> Group(string table)=>snapshot.Tables[table].ToLookup(r=>r["UNIVERSITY_KEY"],StringComparer.Ordinal);
    }

    private static BookTable Table(IEnumerable<BookRow> rows, string[] headers, string[] columns, string[] alignment, bool faxLineBreak)
    {
        return new(headers, rows.Select(row=>(IReadOnlyList<BookCell>)columns.Select((column,i)=>
        {
            var value = row[column];
            if (column is "PHONE" or "EXTENSION" or "FAX") value = BookContactDisplay.Apply(value,column=="FAX" && faxLineBreak);
            if (headers[i].Contains("職稱",StringComparison.Ordinal)) value = BookJobTitleDisplay.Apply(value);
            return new BookCell(value,alignment[i]);
        }).ToArray()).ToArray());
    }
}
