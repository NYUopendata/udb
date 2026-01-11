# PaymentOfAcademicResearch spec test

## 新規格
```yaml
specification:
  name: PaymentOfAcademicResearchImport
  domain: Teacher

  responsibility:
    - Import academic research payment adjustment data from a tabular source
    - Map each input row into one report record and persist to the target table
    - Resolve period key and university key using query services

  non_responsibility:
    - Fuzzy header matching or aliasing
    - Auto-fill missing period or university identity
    - Partial persistence

  success_semantics:
    - All input rows are mapped and persisted in a single batch

  failure_semantics:
    atomicity: all-or-nothing
    error_aggregation: collect row-level errors and output via Console.WriteLine
    fail_on:
      - invalid_year_format
      - null_adjustment_value
      - unexpected_mapping_exception
```

```yaml
contract:
  architectural_pattern:
    - Command / Handler
    - Deterministic pipeline

  invariants:
    - One input row expands to exactly one output row
    - serial_number is fixed to 1
    - payment mapping:
        "調高": h
        "調低": l
        default: "-"
    - agreement mapping:
        "全部同意": all
        "部分同意": part
        "部分完成": part
        "全部不同意": denied
        "全部完成": finished
        default: "-"
    - adjustment mapping:
        "是": Y
        "否": N
        default: uppercased input

  forbidden:
    - Partial success
    - Dynamic header discovery
    - Silent auto-generation of missing period/university identities

  stability_assumptions:
    - DataSource is derived from file name via FrmImportBaseForm.Initial
    - Period key resolution depends on IPeriodQueryService (may be empty if not found)
    - University lookup uses IUniversityQueryService and may return empty key without validation
```

```yaml
model_structure:
  input_model:
    PaymentOfAcademicResearchDto:
      Year: string (required)
      Semester: string (required)
      UniversityId: string (required)
      Adjustment: string (required)
      Payment: string (optional)
      Agreement: string (optional)

  output_model:
    PaymentOfAcademicResearchRecord:
      SerialNumber: int (fixed 1)
      PeriodKey: string
      DataSource: string
      UniversityKey: string
      Adjustment: string
      Payment: string
      Agreement: string
```

```yaml
pipeline:
  ParseInput:
    input: RawRow
    output: Result<PaymentOfAcademicResearchDto, ValidationError>
  ValidateBatch:
    input: IEnumerable<PaymentOfAcademicResearchDto>
    output: Result<ValidatedBatch, ValidationError>
  MapRow:
    input: PaymentOfAcademicResearchDto
    output: PaymentOfAcademicResearchRecord
  PersistAll:
    input: List<PaymentOfAcademicResearchRecord>
    output: CommitResult
  ImportPipeline: ParseInput >> ValidateBatch >> MapRow >> PersistAll
```

## 補充段落（OMFS）：Input Mapping（底層解析行為）

```yaml
omfs_input_mapping:
  mapping_location:
    - ImportExcel/Base/FrmImportBaseForm.cs
    - ImportExcel/OpenDataInputModel/Shared/Services/ExcelToCommandParserService.cs
  header_matching: 以 [Header] 字串做完全比對；不做 fuzzy matching
  aliasing: 只有 [Header] 含多個值時才視為 alias；本功能每個欄位僅一個 header
  fallback: 只有在屬性沒有 [Header] 時才會用 property name 對應欄位
  missing_column: 欄位缺失則該屬性不綁定
  empty_cell: 去掉引號與空白後若為空字串，值型別會用預設值、參考型別為空字串
  conversion: 使用 TypeDescriptor 轉型，失敗會拋 FormatException
  error_handling: ProcessSummary 會攔截例外且不顯示，可能造成 fail-fast 行為被 UI 隱藏
```
