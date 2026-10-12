# ACCOUNTING_FINANCIAL_SITUATION Test Plan

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-02
- Changelog:
  - 1.3.0 / 2026-04-24: Marked upsert test plan implemented after red-first persistence tests, green suite, and dual-mode MSSQL acceptance.
  - 1.2.0 / 2026-04-24: Added upsert AAA/GWT coverage for existing-year update, LOG snapshot, and mixed insert/update behavior.
  - 1.1.0 / 2026-04-24: Marked test plan implemented after red-first, green tests, dual-sheet MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for W2 `財1-6-113` plus `財1-6-114` migration.

## GWT Scenarios

- Given a W2 `財1-6` source workbook that matches the approved financial-situation report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財1-6` workbook, when the user requests a non-writing import, then only non-empty business situation items become reviewable rows without database side effects.
- Given a source row with trace explanation text, when the report is imported, then the same source row produces a `TRACE` situation row with `COUNT = 0`.
- Given a source row with business result or comment notes, when the row expands, then every produced situation row carries the same business note values.
- Given a report missing school code, year, audit range, or a required situation column, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted expanded rows are committed to the report table, when keys are assigned, then each expanded row receives the legacy report key shape, ordered `RPT_SEQ`, and `ACTIVE = N`.
- Given existing 113 findings already exist in the report table, when the normalized workbook is committed, then each matched row is snapshotted to LOG and updated in place without allocating a new key.
- Given new 114 findings do not exist in the report table, when the normalized workbook is committed, then each row is inserted with first-version serial key and no LOG row is written.
- Given a mixed batch contains both matched and unmatched findings, when the batch is committed, then inserted and updated counts are reported separately and the transaction commits as one unit.
- Given a normalized workbook has been committed to the report table, when final acceptance runs, then every compared table value, every numeric column total, and the expected LOG/sequence behavior matches the source-derived business data.

## AAA Test Cases

- Arrange a workbook using the current official `財1-6` normalized header vocabulary; Act import without writing; Assert only non-empty situation cells expand into rows.
- Arrange a workbook with `建議改進事項`, `收回事項`, and trace explanation; Act import; Assert situation order is `IMPROVE`, `RECOVER`, `TRACE`.
- Arrange a workbook with `結果` and `備註`; Act import; Assert each produced row carries the same business note values.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing `本部持續追蹤改善結果說明`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange a matched 113 finding with old `RESULT` and `COMMENT`; Act commit; Assert the old row is inserted into LOG and the main row updates `RESULT`, `COMMENT`, and serial key only.
- Arrange an unmatched 114 finding; Act commit; Assert a new key is allocated and `InsertedRowCount = 1`.
- Arrange one matched and one unmatched finding; Act commit; Assert `InsertedRowCount = 1`, `UpdatedRowCount = 1`, and sequence allocation count equals one.
- Arrange source data and committed table rows for `財1-6-113`; Act final acceptance; Assert source row count, expanded row count, row values, numeric totals, unchanged sequence position, and LOG snapshot count match.
- Arrange source data and committed table rows for `財1-6-114`; Act final acceptance; Assert source row count, expanded row count, row values, numeric totals, advanced sequence position, and zero LOG rows match.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_FINANCIAL_SITUATION` table columns in order.
- LOG data model constructor parameters must equal `ACCOUNTING_FINANCIAL_SITUATION_LOG` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- LOG DataTable column names must equal the LOG table columns in order, including `LOG_DATE`.
- Nullable text columns must materialize as database nulls, not implicit empty strings.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys only for insert rows and must keep insert, LOG snapshot, and update inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.

## 2.0 SH01 packet

- Given公立source blank、0、負整數與trace文字，When產生可寫列，Then只省略blank，保留zero／負数及順序；公立FACTOR=null，RESULT優先結果欄。
- Given私校V、完整標籤或無標籤total，When展開，ThenNONE固定存在、positive total依核對／fallback產生明細，TRACE保留tracking text；partial mismatch在Rules失敗且不commit。
- Arrange兩筆相同school來源；Act Rules/Shape；Assert中間兩筆來源且最後完整保留重複順序，不去重。
- Arrange公立缺AuditRange且Year不合法；Act Rules；Assert先MissingCellValue且lookup未發生。公立ReadRawRow先驗Year／University／AuditRange required，再normalize／lookup／year／counts。
- Arrange私校Year不合法且AuditRange空；Act Rules；Assertlookup已發生、InvalidYear先於缺AuditRange。私校順序是University required→normalize→lookup→Year required/parse→AuditRange required→total/標籤。
- Arrange多列不同錯誤；Act Rules；Assert每列首個例外的全部issues按來源順序收集，後續列照常驗證。
- Technical：Rules來源粒度、六具名nullable counts及trace存在旗標；Shape立即materialize、不得lookup/parser，Seed七bindings/executor不變。公共traceRules N→N、Shape N→M，prepared M。
- Persistence regression：保留既有單校全部N列更新、incoming第一列文字、non-N排除、更新不配號。現有9 unit／7 functional不是全項acceptance證明。
- Acceptance：三份normalized XLSX逐欄oracle；第一輪insert、第二輪update main/log完整快照與三項sums、serial/key/sequence/date。JSONbefore/after只排除artifactPath。schema enforcement差距與MT01另列，不宣稱完整SOP sign-off。

- Arrange total=2且detail為建議改進事項：0件；Act展開；Assert IMPROVE=2（sum=0 fallback）。total<=0不解析標籤，overflow沿既有UnexpectedImportError；不新增範圍語意。
