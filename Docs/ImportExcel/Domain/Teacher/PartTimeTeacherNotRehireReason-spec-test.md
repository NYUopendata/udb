# PartTimeTeacherNotRehireReason spec test

## 新規格
```yaml
specification:
  name: PartTimeTeacherNotRehireReasonImport
  domain: Teacher

  responsibility:
    - Import part-time teacher not-rehire reasons from a tabular source
    - For each input row, produce a fixed set of 18 reason records

  non_responsibility:
    - Infer or auto-complete missing reasons
    - Aggregate or merge rows
    - Partially persist results

  success_semantics:
    - All input rows are expanded and persisted
    - No partial success is observable

  failure_semantics:
    atomicity: all-or-nothing
    fail_fast_on:
      - invalid_year
      - missing_university
      - invalid_reason_identifier
```

```yaml
contract:
  architectural_pattern:
    - Command / Handler
    - Deterministic pipeline

  invariants:
    - Each input row expands into exactly 18 reason records
    - Reason identity is defined by exact header string
    - Expansion order and count are fixed and non-configurable

  forbidden:
    - Partial success
    - Silent coercion of invalid values
    - Dynamic reason discovery
    - Header aliasing or fuzzy matching

  stability_assumptions:
    - Reason headers are fixed at 18 entries
    - Reason identifiers are stable and ordered
    - University identity must exist prior to import
```

```yaml
model_structure:
  input_model:
    PartTimeTeacherNotRehireReasonDto:
      Year: string (required)
      UniversityId: string (required)
      ReasonCounts:
        type: map<string, int>
        allowed_keys:
          - 僅規劃單一學期開課
          - 課程調整無開課需求
          - 兼任教師專業與課程不符
          - 原開設課程改由專任教師授課
          - 原開設課程改由其他兼任教師授課
          - 轉任校內專任教師
          - 轉任校內其他職務
          - 無繼續任教意願
          - 教學滿意度不佳
          - 因學生選課人數未達開課標準
          - 轉任其他學校(機關或組織)專任職務
          - 兼任教師本職機關未同意授課
          - 未能配合課程安排時間
          - 兼任教師個人健康因素
          - 兼任教師個人生涯規劃
          - 經學校聘任程序審議後，未通過聘任
          - 死亡
          - 其他因素

  output_model:
    NotRehireReasonRecord:
      Year: int
      UniversityKey: string
      ReasonId: int
      Count: int
```

```yaml
pipeline:
  ParseInput:
    input: RawRow
    output: Result<ParsedRow, ValidationError>
  ValidateRow:
    input: ParsedRow
    output: Result<ValidatedRow, ValidationError>
  ExpandReasons:
    input: ValidatedRow
    output: Fixed18<ReasonRecord>
  PersistAll:
    input: List<Fixed18<ReasonRecord>>
    output: CommitResult
  ImportPipeline: ParseInput >> ValidateRow >> ExpandReasons >> PersistAll
```

## 補充段落（OMFS）：Input Mapping（底層解析行為）

```yaml
omfs_input_mapping:
  mapping_location:
    - ImportExcel/Base/FrmImportBaseForm.cs
    - ImportExcel/OpenDataInputModel/Shared/Services/ExcelToCommandParserService.cs
  header_matching: 以 [Header] 字串做完全比對；不做 fuzzy matching
  aliasing: 只有 [Header] 含多個值時才視為 alias；本功能目前每個欄位僅一個 header
  fallback: 只有在屬性沒有 [Header] 時才會用 property name 對應欄位
  missing_column: 欄位缺失則該屬性不綁定
  empty_cell: 去掉引號與空白後若為空字串，值型別會用預設值、參考型別為空字串
  conversion: 使用 TypeDescriptor 轉型，失敗會拋 FormatException
  error_handling: 目前 ProcessSummary 會攔截例外且不顯示，可能造成 fail-fast 行為被 UI 隱藏
```
