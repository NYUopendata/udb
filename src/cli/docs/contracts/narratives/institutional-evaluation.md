# 校務評鑑 CLI 匯入

## 情境連結

本功能將既有校務評鑑 Excel 匯入流程移轉至 CLI，並以明示的來源 profile 維持各批次的業務粒度。未指定 `--profile` 時沿用 `hedb-cycle3-114h2`，以相容 2026-07 的高教第三週期作業；115.08.28 提供之技專第二週期差異批次必須明示 `tvedb-cycle2-1150626`，不得套用舊批次規則。

## 來源連結

CLI 接受首列為 `週期、起、迄、學校代碼、學校名稱、項目、值` 的七欄長表。每一來源列代表一組分類與值；學校代碼是識別碼而非數值，必須保留前導零。

`tvedb-cycle2-1150626` 的外部來源是 73 校、四項評鑑結果加備註的公開寬表，不能直接交給 CLI。受控轉換只選取與目前有效快照不同的 20 校，依來源學校順序及契約分類順序展開為 100 列；空白備註依既有資料表示法轉為 `-`。來源快照、SHA-256、差異清單與轉換結果必須共同保存在同一 evidence ID 下。

## 處理流程連結

流程讀取正規化後的活頁簿，驗證必要標題與 profile 不變條件，將每個學校代碼正規化為四碼，透過 `UniversityQueryService` 解析學校身分，並為每個來源列建立一筆目標資料列、準備寫入計畫、經選定的提供者提交，再投影為結構化結果。驗證失敗時不得進入後續寫入階段。

校務評鑑的學校查詢必須以正規化代碼精確比對，並限定 `ACTIVE='Y'` 且 `IS_OLD` 不為 `Y`。結果必須恰為一筆；零筆視為找不到，多筆視為主檔歧義，兩者都不得任意選擇資料列或建立寫入計畫。

各 profile 的固定規則如下：

| Profile | 週期 | 資料來源 | 學校／列數 | 每校分類 |
| --- | --- | --- | --- | --- |
| `hedb-cycle3-114h2` | 第三週期，112–114 | `HEDB` | 10 校／20 列 | 評鑑認可結果、備註 |
| `tvedb-cycle2-1150626` | 第二週期，113–117 | `TVEDB` | 20 校／100 列 | 校務治理與發展策略、教師教學品質之確保與支援、學生學習品質之確保與成效提升、自我改善與精進、備註 |

技專批次的 80 筆評鑑值只允許「通過」與「有條件通過」，並應精確為 69 筆「通過」與 11 筆「有條件通過」；另有 20 筆值為 `-` 的備註。外部 73 校寬表的其他值不屬於轉換後 20 校差異批次的 CLI 輸入值域。此分布來自已保存的來源快照，不是由檔名或舊資料推測。

## 持久化連結

目標為 `SIRD_INSTITUTIONAL_EVALUATION`。寫入計畫為每筆準備完成的資料配置一個報表序號，並保留來源列順序。MSSQL 的實體 `RPT_SEQ` 必須由受鎖定的現有最大值加一開始，以避免與既有報表資料列衝突；JSON 使用可重現的零起始計畫序號。JSON 提供者不得產生資料庫副作用；MSSQL 必須在單一交易內完成序號配置與批次新增，且新列一律先建立為 `ACTIVE=N`。

技專第二週期不是追加發布：100 個業務鍵目前各有一筆有效舊值。CLI import、啟用新列、停用舊列與 View 修改屬不同治理 gate。G1 只允許在可丟棄的 Docker `Test` 資料庫進行 MSSQL 實寫驗收；正式資料庫候選列寫入必須另取 G2。後續新舊替換必須使用具 audit、可預覽與可回滾的原子作業，且正式 View 在可證明只輸出 `ACTIVE=Y` 前不得發布。

## 驗收連結

既有高教 profile 仍驗證 20 筆來源、十所學校、每校兩項、九筆六年效期與一筆三年效期結果。2026-08-31 從既有 session 重建的 2026-07-13 至 2026-07-14 證據只能標為 `reconstructed-partial`，不得視為目前狀態證明。

技專 profile 的 G1 必須證明：來源 SHA-256 固定、20 校 × 5 項恰為 100 列、profile 規則全數通過、JSON 計畫無資料庫副作用、學校 key 解析唯一，並在 Docker `Test` 資料庫建立 365 筆舊有效基準後真正執行 `--target mssql`。容器驗收須逐列比對新 100 筆、確認舊 365 筆不變、執行具 200 筆交易內 audit 的替換 `ROLLBACK` 預覽、清除至空狀態，再完整重跑第二次。只有上述 evidence 完整時 G1 才通過；正式資料庫寫入仍須另取 G2。

`IE-20260831-1150626-TVEDB-CYCLE2-01` 已於 2026-08-31 完成上述 G1：兩輪基準與新列 semantic SHA-256 分別一致、兩輪替換 rollback 均回復原狀、最後主表／log／sequence 為 0，專用 container 與 volume 已移除。此結果只證明 disposable Test MSSQL；完成當時 production 尚未寫入，仍須取得獨立 G2 決定。

舊有效基準的 `name` 欄位依正式表 `VARCHAR(100)` 行為使用 Unicode NFKC；2026-08-31 唯讀比對已確認正規化後的 73 組校名與 production 完全一致。外部來源仍保留原字元，正規化只用於容器中的既有資料快照重播。

2026-08-31 的 production 唯讀查核已確認既有有效快照為 73 校 × 5 項共 365 列，且與新來源的差異精確為本批 100 個業務鍵；但 View 缺少有效列篩選，因此即使 G1 容器驗收通過，也不得推定正式寫入、替換或發布已核准。

同日 G2 雖取得窄範圍核准，執行前純 SELECT 進一步證實：現行 View 將 `ACTIVE` 納入分組但未篩選有效列，因此插入 100 筆 `ACTIVE=N` 會立即新增 20 個群組，使 live 輸出由 73 列變為 93 列。這不再只是後續啟用風險，而是候選 insert 本身的發布影響；流程已在寫入前停止，production 副作用為 0。必須先取得獨立 View DDL 決定並證明部署前後目前 73 列不變，或取得明確接受 73→93 影響的擴張授權，才可重試 G2。

使用者其後明確核准 View 安全修正及成功後沿用 G2。受治理 DDL 先在 production 交易中 `ROLLBACK` 預演，再以單一明示交易提交；新連線確認 definition hash、73 列、`ACTIVE=Y` 分布及輸出語意雜湊均符合預期。G2 隨後提交 100 筆 `ACTIVE=N`，`RPT_SEQ=3887–3986`；新連線逐值驗證 20 校、五分類、69／11／20 值分布、100 個唯一 key 與來源順序完全一致。既有 365 筆有效列、20 筆 log 及 73 列 View 均未改變；啟用與舊列停用尚未執行。

production 的 `NAME` 欄位是 code page 950 `VARCHAR`。pymssql 直接文字解碼可呈現單位元亂碼，不能單獨作為資料錯誤證明；正式驗收須同時使用 SQL Server 端 `CONVERT(nvarchar, name)` 比對文字，並以 `CONVERT(varbinary, name)` 對照來源 CP950 bytes。本批兩種查核均為 100／100 完全一致。

2026-09-01 已完成 production 原子替換的全交易 `ROLLBACK` 預演。交易內新 100 筆由 `N→Y`、配對舊 100 筆由 `Y→N`，200 筆異動前 audit 完整，View 維持 73 列且 20 校符合新版來源、53 校不變；回滾後同連線及新連線均完全回到預演前，替換 SP 也未持久化。此結果只解除可執行性風險，不代表 G3／G4 正式 commit 已核准。

使用者其後以「正式切換」明確核准 G3／G4。2026-09-01 09:21:05（Asia/Taipei）在 `db-100/HEIP_114_PRODUCTION` 提交同一受治理原子作業：新版 100 筆 `N→Y`、舊版 100 筆 `Y→N`、200 筆 `Update` audit；cycle active／inactive 維持 365／100，log 由 20 增為 220，View 維持 73 列且 20 個目標校符合新版候選。交易內、提交後第一個新連線及獨立程序第二次新連線的目標列、Patch log、View 與 SP definition hash 均一致，`@@TRANCOUNT=0`。本批 G3／G4 已完成，下一狀態為 G6 evidence review。

預演的第一次定義核對因 SQL Server 將 `CREATE OR ALTER PROCEDURE` 儲存為 `CREATE   PROCEDURE` 而停止，且在 procedure 執行前完整回滾。治理驗證須同時保存原始 definition hash，並只允許此一 header 正規化後的 canonical hash 相等；其他差異仍必須拒絕。替換不配置新序號，因此共享 `SEQ_RPT` 的並行變動只作環境觀察，不能取代 200 筆目標列、業務鍵、log、View 與交易邊界的驗證。

## 版本 0.7.0

- production 正式替換前，必須把受治理 SP 的 DDL 與 100／100／200 替換執行置於同一明示交易完成 `ROLLBACK` 預演，並以新連線證明狀態完全回復。
- 預演需驗證 View 仍為 73 列、20 個目標校符合新版來源且 53 個非目標校不變；通過後仍須另取 G3／G4 正式 commit 核准。
- SQL Server stored module definition 必須保存 raw hash，並只針對 `CREATE OR ALTER PROCEDURE` header 的伺服器正規化進行 canonical 比對；其他差異一律停止。
- 替換不使用 sequence 配置，共用 `SEQ_RPT` 漂移只能記錄為資訊，正式判定以本批目標列與業務不變條件為準。
- SQL `COMMIT` 成功後立即保存 pending receipt；同程序的新連線驗證若失敗，receipt 仍須保留已提交狀態與交易內 hash，供獨立 `verify` 恢復驗證。

## 版本 0.6.0

- 固定 View 安全 DDL 的治理位置、獨立核准、交易回滾預演、提交及新連線語意 parity 條件。
- 明定 driver 交易計數：commit 前只能為 1，提交與新連線必須為 0；任何隱含巢狀交易都須在 commit 前停止。
- 正式寫入後的 `VARCHAR` 中文驗收不得只依 client 解碼，必須增加 server-side Unicode 及資料庫 code page 原始 bytes 比對。

## 版本 0.5.0

- 將「`ACTIVE=N` 即不會發布」改為必須驗證的假設，不再視為保證。
- G2 前新增 live View 候選隔離條件；純 SELECT 模擬若顯示輸出改變，必須在 production 寫入前停止。
- 允許在此阻塞情境先處理獨立 View 安全 gate，再返回已核准但尚未執行的 G2。

## 版本 0.4.0

- 將 G1 收斂為 Docker SQL Server 隔離 MSSQL 驗收；JSON 預寫入與一般測試只是其前置證據。
- 要求在容器中建立 365 筆舊有效基準、實寫 100 筆新候選列、逐列驗證、替換 `ROLLBACK` 預覽、清除及第二次可重現執行。
- 將正式資料庫候選列寫入移至獨立 G2，避免把測試通過解讀為 production 寫入授權。

## 版本 0.3.0

- 新增 `--profile` 與 `tvedb-cycle2-1150626` 技專第二週期差異批次。
- 將固定週期、資料來源、分類、筆數與值域改由 profile 決定，預設行為維持舊 profile。
- 學校查詢限定唯一的啟用非舊校列，避免校碼 `1036` 在現行與歷史主檔間任意取值。
- 明定外部寬表至七欄長表的 20 校、100 列最小差異轉換與治理 gate。

## 版本 0.2.0

- 學校代碼先正規化為四碼，再由單一 `UniversityQueryService` 邊界精確解析。

## 版本 0.1.0

- 建立高教第三週期固定批次的初始 CLI 匯入契約。

## 參考來源

- [校務評鑑匯入契約](../institutional-evaluation.contract.yaml)：本文件的正式契約來源。
- [學校查詢服務](../../../src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs)：學校身分解析邊界。
- [校務評鑑持久化作業](../../../src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlInstitutionalEvaluationPersistence.cs)：交易與序號配置實作佐證。
- [`IE-20260831-1150626-TVEDB-CYCLE2-01`](../../../../../core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)：本批來源、差異、資料庫唯讀預檢與後續 receipts。
- [`IE-20260713-14-OPERATION` 重建證據](../../../../../core/evidence/institutional-evaluation/2026-07-13-14-institutional-evaluation-operation/README.md)：舊 profile 的部分重建證據與限制。
- [校務評鑑認可結果匯入與發布 Workflow](../../../../../core/operations/institutional-evaluation-import/README.md)：人員與 AI／Agent 的正式操作入口。
