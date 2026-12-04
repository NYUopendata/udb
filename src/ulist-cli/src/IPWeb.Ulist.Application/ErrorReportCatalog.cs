namespace IPWeb.Ulist.Application;

/// <summary>行政檢核表的固定欄位契約；不含SQL、來源資格或檔案分組政策。</summary>
public sealed class ErrorReportDefinition
{
    public string Id { get; }
    public string SheetName { get; }
    public IReadOnlyList<string> Headers { get; }
    internal ErrorReportDefinition(string id, string sheetName, params string[] headers)
    {
        Id = id;
        SheetName = sheetName;
        Headers = Array.AsReadOnly(headers.ToArray());
    }
}

/// <summary>前16表依FrmUlistErrorExport實際報表順序，其後為新版補齊的5表；未接線的CanNotImportDepartment不納入。</summary>
public static class ErrorReportCatalog
{
    public static IReadOnlyList<ErrorReportDefinition> All { get; } = Array.AsReadOnly(new ErrorReportDefinition[]
    {
        new("ExpertiseErrorList", "學術專長錯誤",
            "學年度", "校庫學校唯一識別碼", "學校代碼", "學校名稱", "單位名稱", "校庫教師唯一識別碼", "教師姓名", "學術專長", "錯誤欄位", "錯誤原因代碼", "錯誤原因名稱", "備註", "檢核人員", "檢核時間", "來源資料表"),
        new("CanNotImportManager", "學術主管無法匯入",
            "學年度", "學校統計處代碼", "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫單位唯一識別碼", "學系名稱", "教師名稱", "職稱", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因", "來源資料表"),
        new("CanNotImportEduSystem", "學制無法匯入",
            "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系名稱", "學制班別", "學制代碼", "學制名稱", "學位", "畢業學分", "一般修業年限", "最高修業年限", "學制狀態", "錯誤原因", "來源資料表"),
        new("CanNotImportTeacher", "教師無法匯入",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系名稱", "校庫教師唯一識別碼", "教師名稱", "性別", "聘書職級", "借調", "最高學歷", "學術專長及研究", "錯誤原因", "來源資料表"),
        new("UniversityWebAddressError", "學校網址連結無效",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "學校網址", "可存取", "錯誤原因", "來源資料表"),
        new("DepartmentNotHaveManager", "學系無任何主管",
            "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "錯誤原因", "來源資料表"),
        new("DepartmentInfoError", "學系資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "電子郵件", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "學系網址", "錯誤原因", "來源資料表"),
        new("DepartmentWebAddressError", "學系網址連結無效",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "學系網址", "可存取", "錯誤原因", "來源資料表"),
        new("EduSystemInfoError", "學制資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "班別名稱", "學制名稱", "學位", "畢業學分", "一般修業年限", "最高修業年限", "學制狀態", "補充說明", "錯誤原因", "來源資料表"),
        new("AdminManagerInfoError", "行政主管資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫行政主管唯一識別碼", "教師姓名", "單位名稱", "職稱", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因", "來源資料表"),
        new("CollegeNotHaveManager", "學院無任何學院主管",
            "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "錯誤原因", "來源資料表"),
        new("DepartmentManagerInfoError", "學系主管資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學系唯一識別碼", "單位代碼", "單位名稱", "校庫學術主管唯一識別碼", "教師姓名", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因", "來源資料表"),
        new("UnitTeacherInfoError", "一級行政單位教師資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫教師唯一識別碼", "教師姓名", "單位名稱", "聘書職級", "最高學歷", "學術專長及研究", "錯誤原因", "來源資料表"),
        new("DepartmentTeacherInfoError", "學系教師資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "教師姓名", "聘書職級", "學術專長", "最高畢業學歷學位", "錯誤原因", "來源資料表"),
        new("UnitInfoError", "行政單位及各類中心基本資料表欄位格式錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫單位唯一識別碼", "單位名稱", "單位類型", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "電子郵件", "單位網址", "是否獨立聘任教師", "是否有獨立研究成效者", "錯誤原因", "來源資料表"),
        new("UnitWebAddressError", "行政單位及各類中心網址連結無效",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫單位唯一識別碼", "單位名稱", "單位網址", "可存取", "錯誤原因", "來源資料表"),
        // New sheets (not in FrmUlistErrorExport): every SBR error kind the CLI writes now lands on exactly one sheet.
        new("UniversityInfoError", "學校資料錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "學校網址", "備註", "錯誤原因", "來源資料表"),
        new("CampusInfoError", "校區資料錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校區名稱", "郵遞區號", "地址", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "錯誤原因", "來源資料表"),
        new("CollegeInfoError", "學院資料錯誤",
            "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "錯誤原因", "來源資料表"),
        new("CollegeManagerInfoError", "學院主管資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學術主管唯一識別碼", "教師姓名", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因", "來源資料表"),
        new("CollegeTeacherInfoError", "院聘教師資料欄位格式錯誤",
            "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫教師唯一識別碼", "教師姓名", "聘書職級", "學術專長", "最高畢業學歷學位", "錯誤原因", "來源資料表"),
    });

    public static IReadOnlyList<ErrorReportDefinition> Supplemental { get; } = Array.AsReadOnly(new ErrorReportDefinition[]
    {
        new("SourceIssues", "來源問題", "來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列", "處置", "校庫學校唯一識別碼", "學校名稱", "規則", "欄位", "說明", "原值狀態", "欄位原值", "舊版資料表", "錯誤種類"),
        new("RejectedValues", "拒絕列原值", "來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列", "處置", "校庫學校唯一識別碼", "學校名稱", "原值狀態", "欄位", "原值"),
        new("ArchivedUrlChecks", "網址檢查紀錄", "來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列", "處置", "校庫學校唯一識別碼", "學校名稱", "欄位", "原始網址", "檢查網址", "結果", "HTTP狀態碼", "最終網址", "錯誤類型", "檢查時間UTC")
    });

    public static ErrorReportDefinition Get(string id) => All.Concat(Supplemental).SingleOrDefault(d => d.Id == id)
        ?? throw new ArgumentException("UnknownErrorReport");
}

/// <summary>每筆輸出列獨立保存；呼叫端已完成查詢與業務投影，寫檔時不去重。</summary>
public sealed class ErrorReportSheet
{
    public ErrorReportDefinition Definition { get; }
    public IReadOnlyList<IReadOnlyList<string?>> Rows { get; }
    public ErrorReportSheet(string reportId, IEnumerable<IEnumerable<string?>> rows)
    {
        Definition = ErrorReportCatalog.Get(reportId);
        Rows = Array.AsReadOnly(rows.Select(r => (IReadOnlyList<string?>)Array.AsReadOnly(r.ToArray())).ToArray());
        if (Rows.Any(r => r.Count != Definition.Headers.Count))
            throw new ArgumentException("ErrorReportRowWidthMismatch");
    }
}
