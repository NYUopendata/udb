# Filter Provider Sample

## 目的

這份 sample 示範如何把舊報表 controller 內的 `Initial()`、`ViewBag`、`DropDownList`、`SystemComboBoxList` 等查詢條件組裝邏輯，收斂成新架構中的 `IReportFilterProvider`。

重點是把「畫面組裝式 filter 初始化」改成「可被 API 回傳的 filter schema」。

## 想解決的問題

舊架構中，單張報表的查詢條件通常在 controller 的 `Initial()` 內完成，例如：

- 年度清單
- 設立別
- 學校類別
- 學校名稱
- 學制班別

這些資料會被塞進：

- `ViewBag.PeriodList`
- `ViewBag.BuildTypeList`
- `ViewBag.universityTypeList`
- `ViewBag.universityList`
- `ViewBag.heipEduSystemList`

這種模式的問題是：

- filter 結構只存在 MVC view world
- API 無法直接重用
- Web 若換成通用容器，無法再依賴 `ViewBag`

## 新架構收斂方式

```text
old Initial()
-> legacy filter source adapter
-> IReportFilterProvider
-> ReportFilterDto[]
-> report.api /filters endpoint
```

## 建議介面

```csharp
public interface IReportFilterProvider
{
    Task<IReadOnlyList<ReportFilterDto>> GetFiltersAsync(ReportContext context, CancellationToken ct);
}
```

## DTO 建議

```csharp
public sealed class ReportFilterDto
{
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public IReadOnlyList<ReportFilterOptionDto> Collection { get; init; }
        = Array.Empty<ReportFilterOptionDto>();
}

public sealed class ReportFilterOptionDto
{
    public string Display { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}
```

## `StatStudent` sample

```csharp
public sealed class StatStudentFilterProvider : IReportFilterProvider
{
    private readonly IStatStudentLegacyFilterAdapter _adapter;

    public StatStudentFilterProvider(IStatStudentLegacyFilterAdapter adapter)
    {
        _adapter = adapter;
    }

    public Task<IReadOnlyList<ReportFilterDto>> GetFiltersAsync(ReportContext context, CancellationToken ct)
    {
        var filters = new List<ReportFilterDto>
        {
            _adapter.BuildAcademicYearFilter(),
            _adapter.BuildBuildTypeFilter(),
            _adapter.BuildUniversityTypeFilter(),
            _adapter.BuildUniversityFilter(),
            _adapter.BuildDepartmentNameFilter(),
            _adapter.BuildEducationSystemFilter()
        };

        return Task.FromResult<IReadOnlyList<ReportFilterDto>>(filters);
    }
}
```

## adapter 範例

```csharp
public interface IStatStudentLegacyFilterAdapter
{
    ReportFilterDto BuildAcademicYearFilter();
    ReportFilterDto BuildBuildTypeFilter();
    ReportFilterDto BuildUniversityTypeFilter();
    ReportFilterDto BuildUniversityFilter();
    ReportFilterDto BuildDepartmentNameFilter();
    ReportFilterDto BuildEducationSystemFilter();
}
```

```csharp
public sealed class StatStudentLegacyFilterAdapter : IStatStudentLegacyFilterAdapter
{
    public ReportFilterDto BuildAcademicYearFilter()
    {
        var years = LoadAcademicYears();
        return new ReportFilterDto
        {
            Type = "select",
            Title = "學年度",
            Collection = years
                .Select(x => new ReportFilterOptionDto
                {
                    Display = x,
                    Value = x
                })
                .ToList()
        };
    }

    public ReportFilterDto BuildBuildTypeFilter()
    {
        return new ReportFilterDto
        {
            Type = "select",
            Title = "設立別",
            Collection = new[]
            {
                new ReportFilterOptionDto { Display = "公立", Value = "PUBLIC" },
                new ReportFilterOptionDto { Display = "私立", Value = "PRIVATE" }
            }
        };
    }

    public ReportFilterDto BuildUniversityTypeFilter()
    {
        return new ReportFilterDto
        {
            Type = "select",
            Title = "學校類別",
            Collection = LoadUniversityTypes()
                .Select(x => new ReportFilterOptionDto
                {
                    Display = x.Display,
                    Value = x.Value
                })
                .ToList()
        };
    }

    public ReportFilterDto BuildUniversityFilter()
    {
        return new ReportFilterDto
        {
            Type = "select",
            Title = "學校名稱",
            Collection = LoadUniversities()
                .Select(x => new ReportFilterOptionDto
                {
                    Display = x.Name,
                    Value = x.Key
                })
                .ToList()
        };
    }

    public ReportFilterDto BuildDepartmentNameFilter()
    {
        return new ReportFilterDto
        {
            Type = "text",
            Title = "系所名稱",
            Collection = Array.Empty<ReportFilterOptionDto>()
        };
    }

    public ReportFilterDto BuildEducationSystemFilter()
    {
        return new ReportFilterDto
        {
            Type = "select",
            Title = "學制班別",
            Collection = LoadEducationSystems()
                .Select(x => new ReportFilterOptionDto
                {
                    Display = x.Display,
                    Value = x.Value
                })
                .ToList()
        };
    }
}
```

## 舊系統來源對位

`StatStudentController.Initial()` 目前會準備：

- `PeriodList`
- `BuildTypeList`
- `universityTypeList`
- `universityList`
- `heipEduSystemList`

新架構下，這些來源不再回寫到 `ViewBag`，而是轉成：

- `ReportFilterDto[]`

## 設計重點

### 1. filter provider 不直接 render UI

它只負責定義：

- filter type
- title
- option collection

前端怎麼 render 是 `report.web` 的責任。

### 2. text / select / future types 可擴充

當前 sample 用：

- `select`
- `text`

未來可擴成：

- `date`
- `range`
- `checkbox-group`
- `hidden`

但都應透過同一個 DTO 契約表達。

### 3. legacy source 可以留在 adapter 內

像：

- `DropDownList.GetCurrentUniversityList()`
- `SystemComboBoxList.GetBuildTypeList()`
- `GetHeipEduSystemAllList()`

這些都可以只存在 adapter 內部，不直接外漏。

## 與舊架構差異

### 舊架構

- controller 先查資料
- 塞進 `ViewBag`
- partial view 自己決定怎麼 render

### 新架構

- provider 生出標準 filter schema
- API 回傳 filter schema
- `report.web` 根據 schema render filter UI

## 測試重點

至少要驗證：

1. legacy filter source 是否能完整投影成 `ReportFilterDto`
2. option display/value 是否正確
3. 空集合與 text filter 是否能正確表達
4. provider 不應依賴 `HttpContext` / `ViewBag`

## 最後結論

`IReportFilterProvider` 是把舊 MVC filter 初始化模式，轉成 API-first metadata 的關鍵元件。

若這層做好：

- `report.web` 可完全擺脫 `ViewBag`
- `report.api` 可統一提供 filter schema
- 新人不必先看 controller 才知道這張報表有哪些查詢條件
