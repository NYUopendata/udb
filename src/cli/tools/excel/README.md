# Shared Excel normalization readiness

`normalize_excel.py` always reports structural normalization separately from the input contract. The existing `success` fields continue to mean that normalization and its artifact checks succeeded; they do not mean that a CLI import or database write is ready.

A mapping may declare required non-empty fields using normalized output headers:

```json
"targetRequirements": {
  "requiredNonEmptyFields": ["學年度", "學校代碼"]
}
```

The gate reports `inputContractStatus` as `passed`, `blocked`, or `unchecked`. A missing normalized header is `RequiredFieldAbsent`; blank cells are `RequiredValueBlank`, with output row and source row numbers. Literal `0` is a non-empty value and passes this check. Mappings without `targetRequirements` are `unchecked`.

`importReadiness` is `blocked` when the input contract is blocked. Otherwise it is `requires_cli_validation`; the normalizer does not verify CLI lookup data, the target schema, or database readiness. Automated callers can pass `--require-input-contract` to exit non-zero for both blocked and unchecked mappings. Without that option, exit behavior and normalization success semantics remain unchanged.

## 直接依設定整理原件

選欄與調整欄序使用既有 `columnMapping`，來源欄號從 1 起算。來源缺少標準欄時使用 `null`，並以 `missingColumns` 說明；工具只留空，不代填數值。以下是 mapping 的部分欄位：

```json
{
  "headers": ["學年度", "學校代碼", "學制名稱", "代表單位"],
  "columnMapping": [1, 2, 7, null],
  "missingColumns": [
    {"outputColumn": 4, "reason": "來源未提供代表單位，依本批契約留空"}
  ],
  "valueTransforms": [
    {
      "operation": "mapText",
      "outputColumns": [3],
      "mapping": {"五年制專科班": "五專(日)"},
      "unmapped": "preserve",
      "reason": "本批來源學制代碼與參照名稱已核對"
    }
  ]
}
```

`mapText` 精確比對宣告文字；未列值保留。文字 `NULL` 轉空白也須明示對應欄位。數值預設、負值規則、參照解析與業務加總交由 CLI 處理，不用文字映射將 `--` 補成 `0`。不同來源格式先整理為同一標準格式，再交給 CLI。

學生、教職、研究、校務的報告均保留 `sourceDataRows` 完整原列、`normalizedDataRows`、欄位映射及轉換紀錄。manifest 綁定原件、config、標準檔與 validation report 的 SHA256。XLS 另記錄共用 LibreOffice 轉檔的路徑與 SHA256，原件路徑仍保留。這些紀錄供來源追溯，不取代獨立原件驗收，也不是資料庫寫入收據。

既有 `physicalProjection` 的實體欄順序、缺格、metadata 常數及排除列紀錄照原契約處理；不得為了符合舊中介檔而偽造實體儲存格。此模式不與 plain 選欄、文字轉換混搭。

本批48張來源設定與操作索引見 [115年度第一次來源設定](../../config/current-source/1151103/README.md)。原始檔直接交給共用工具，不再先產生每張表專用的「格式轉接.xlsx」。

## 資料來源標記（2026-11-24）

mapping 的 `target.dataSource`（`HEDB`、`TVEDB`、`STAT`、`ACCOUNTING`、`MOE`）會帶到標準化產物：輸出檔名以來源標記開頭（`高教-`、`技專-`、`統計處-`、`會計處-`、`教育部-`；前綴本已以該標記開頭時不重複加），manifest 另記 `dataSource`。CLI 依契約 `shared.data_source_resolution` 先採 manifest `dataSource`，其次檔名標記，最後才用各命令原有的原件路徑判斷；互相矛盾或判斷不出來即拒絕匯入，不再寫入空白來源。未設定 `target.dataSource` 的 mapping，檔名與 manifest 維持原樣。
