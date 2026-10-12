# 教12 Gate 3 Observed Graph

狀態：Gate 3 實作與局部測試觀測；待主審。依 [鎖定契約](contract-candidate.md)和 [Expected Graph](expected-graph.md)比對。尚未執行隔離 SQL 資料驗收。

```mermaid
flowchart TD
  F[兩份 Python normalized XLSX<br/>manifest／validation report／mapping] --> C[Program dispatch<br/>teacher-unqualified-acad-director import]
  C --> V[Command options/schema<br/>Importer artifact SHA／來源標識／列映射／sheet／8 欄／11+12 列]
  V --> B[ContractBoundary 114／校碼／主管轉碼／單位／備註<br/>兩來源重鍵拒絕]
  B --> U[DapperUniversityQueryService<br/>來源主檔查唯一 UNIVERSITY_KEY]
  U --> T[MOE／serial 1／HAVE_DATA Y／新列 ACTIVE N]
  T --> J[JSON preview<br/>23 ready／written 0]
  T --> P[SQL 交易：UPDLOCK HOLDLOCK 讀既存<br/>同值忽略／異值整批拒絕]
  P --> S[缺鍵才 SEQ_RPT 配號及 BulkInsert<br/>同交易 Commit／Dispose rollback]
  S --> R[JSON 原列八格與狀態]
```

| Expected 節點 | Observed 程式路徑 | Gate 3 證據與界線 |
| --- | --- | --- |
| Python／契約產物 | 共用 `normalize_excel.py` 產出兩份；CLI 只讀產物、mapping、manifest、報告 | 23 列／200 格原件與產物字面化比對 0 差，詳 Gate 2 證據；CLI 核對鎖定來源 SHA 的 manifest 聲明、mapping SHA、產物及報告 hash，不重開原件；原件獨立 oracle 留 Gate 4 |
| Validate | `TeacherUnqualifiedAcadDirectorCommand`、`TeacherUnqualifiedAcadDirectorImporter.ReadSource` | 真 CLI JSON 預覽 exit 0，23 ready、0 written；只讀來源主檔。錯來源／manifest 行為由 21 項教12測試覆蓋 |
| ApplyBusinessRules／ShapeTarget | `TeacherUnqualifiedAcadDirectorContractBoundary`、`Importer.PrepareUniversityKeys` | 114、四碼 ASCII 大寫英數、三類主管、空備註 `''`、同來源或跨來源重鍵；參照鍵唯一檢查；異常保留整批已載入原列 |
| PrepareWrite／Commit | `SqlTeacherUnqualifiedAcadDirectorPersistence`、`TeacherUnqualifiedAcadDirectorTableGateway` | 單一 `SqlAccountingDbContext` 交易，讀既存帶鎖；比較 COMMENT 字面、serial、HAVE_DATA；異值零配號；缺鍵配號及 BulkInsert；SQL 故障回報 rollback。此路徑目前僅編譯及架構檢查，真 SQL 故障／retry 待 Gate 4 隔離庫 |
| ProjectResult | `Importer.ResultJson`、command validation JSON | 預覽 23 ready／0 written；既存衝突與 SQL rollback 路徑保留原八格、原列、原因；隔離資料列命運待 Gate 4 驗證 |

Gate 3 局部證據：`evidence/gate3-final-build.log`／`.exit`（exit 0、0 error、既有 warning 51）、`evidence/gate3-final-unit.log`／`teacher12-gate3-final-unit.trx`（21／21 pass）、`evidence/gate3-final-architecture.log`／`teacher12-gate3-final-architecture.trx`（37／37 pass）、`evidence/gate3-json-preview-with-readonly-lookup.log`／`.exit`（23 ready、零寫入）、`evidence/gate3-source-hashes.txt`。Gate 2 的 RED v3 原始證據未覆寫。`InvalidDataException` 為 sealed，因此填實作時將資料列錯誤型別收斂為帶原列的 `TeacherUnqualifiedAcadDirectorValidationException : IOException`；原 RED 中四處預期例外型別調整，行為條件及其他 assertion 不變。

正式庫仍只作 SELECT 對照；本紀錄不代表正式資料寫入或隔離庫首匯、重匯、rollback 驗收。
