# 研3 Contract 候選審查（歷史設計證據）

本文件保留Gate1之前的決策與failure baseline，不代表當前執行狀態。Current Contract1.0.1、latest observed-graph-amended2.json與root-acceptance-review.md為完成權威；下文raw/type完全一致已由amendment.md限縮修訂。

日期：2026-10-04。工作目錄 `/home/cys/core/projects/udb-research`；開始時 HEAD `13776dfb4`。本次使用者明示開始研3，取代研2歷史 handoff 的「不開始研3」限制；研2未決事項不因本次工作而消失。

## 已核對證據

- Legacy Form、mapping、AuthorizationItem、ResearchAuthorization、ResearchAuthorizationReport 及 `Public.GetUniversity`。
- 17份獨立來源唯讀查驗，982筆；來源 hash、標題、件數合計、numeric XML token、列數與型別記錄於 [source-audit.json](source-audit.json)。共3份完整11欄、14份10欄；全17份七件數皆為合法 Int32，無 numeric 小數 token。
- 三份完整來源：技專113第三次61列→427列；高教113第二／第三次各62列→各434列。這是展開預期，尚未完成 CLI 或資料庫驗證。
- 目標 DDL 15欄，COUNT 為 int，代表單位 nullable；未提供 identity／collation metadata。未連正式資料庫。
- 目前共用學校 QueryService 有額外 ACTIVE／IS_OLD／CURRENT predicate，不適合直接用於研3。
- worktree SOP 1.19.0 的 RPT_SEQ 說明落後；已讀主 worktree 修正：DB identity 與業務 sequence 分離，離線 overlay 不代表正式 metadata。本次只在研3文件引用該規則，不覆寫共用 SOP 或其他 dirty 產物。

## 本輪決策（2026-10-05，取代較早115年尋檔）

D01使用者指定11410最新第三次高教/技專兩份，已定位並fresh audit：資料年度113，61+62=123來源列、預期427+434=861列。兩原hash與歷史audit相同；高教多代表單位必須保留source grain。D02已核准任何無效件數整批InvalidCount/exit2且原file/row/physical column/header/raw結構化呈現，合法signed Int32/0正常展開。D03已核准新隔離identity(101,3)/CP950/source-derived SIM reference；正式schema/reference仍未驗。原0.3候選與當時待決歷史在history/2026-10-05-candidate-0.3.0，原source-audit.json不改。

精度契約修正：原候選numeric binary64_G15會把1.0000000000000001轉成1，違反D02，故本候選明訂ReadSource保留原XML token＋numeric flag，Rules以精確十進位digits/exponent判整數及Int32範圍，不使用浮點/G15/decimal舍入。數值1.0與文字1.0分流；來源驗證按raw/type/coordinate完全相同，無正規化數值變換。

診斷契約：專屬ResearchAuthorizationIssue與per-import DiagnosticState保存sourceFile/sourceRow/sourceColumn/field/rawValue；Rules在throw既有AccountingImportException前capture定位，Importer使用同一diagnostic state投影public outcome，不擴大共用ValidationIssue或Seed框架。其他一般錯誤由既有error mapping轉nullable-coordinate issue。完整models/type清單在candidate，沒有第八stage或另一executor。

Schema及sequence：使用現有IAccountingDbContext/ISysSequenceService，adapter擁有完整15欄live guard，再同transaction鎖SEQ_RPT讀值與容量檢查才配號/bulk。來源/business/shaped/data model分離。JSON preview key=000000000000、RPT_SEQ=0；collision比對原始/normalized/manifest，即使輸入在Read後被刪除仍不允覆寫。未知校仍存dash、全校query零filter；DataTable CaseSensitive=false比對採CurrentCulture IgnoreCase/Kana/Width，不補碼，重複snapshot取首筆且正式tie-order不保證。

## 缺口、契約與測試

| 靜態缺口／風險 | 契約處置 | 測試 |
| --- | --- | --- |
| 10欄來源缺 legacy 要求的代表單位 | D01來源分流 | B17 |
| mapping以固定offset取件數，欄序变化可能錯讀 | exact unique header mapping | B16、B18 |
| int.TryParse失敗無警告地取0 | D02核准整批拒絕政策 | B09–B11 |
| 共用查詢含legacy沒有的條件 | 專屬全表readonly snapshot query | B12–B15 |
| 同校不同單位／年度或重複列被誤合併 | 保留source row grain | B03–B05 |
| DDL缺identity／collation | D03離線假設與正式證據分離，schema guard | B21、B22及schema tests |
| 無效件數可能出現在批次後段 | 在持久化前拒絕整批，保留來源定位且診斷不跨次殘留 | B10、B11 |

此為靜態 failure baseline，未執行 net4.8 legacy，也不是可執行 RED。CLI 尚無研3實作；需要在 Contract 鎖版後建立可編譯骨架與行為測試，取得有效 RED，再鎖 Expected Graph。

## 條件式守則

| 守則 | 判定 | 理由 |
| --- | --- | --- |
| materialized header parity | skip | 兩選定來源均11欄flat，normalized對照原值，不作presentation transform |
| verification-only totals | skip | 目前七欄皆為實際持久化件數，無額外subtotal |
| same-pipeline companion summary | skip | Form只寫單一raw table，本輪不遷移每師比率view或教師分母 |
| identifier／text parity | apply | 保留前導零、英數ID及無篩選查詢；Big5容量依D03 |
| bootstrap config precedence | apply | 專屬隔離設定，禁止從repo預設連線進行驗收寫入 |

## Gate 狀態

D01/D02/D03已收斂，完整candidate1.0.0、BDD與fresh兩來源audit待root審查。未建立研3runtime/tests，未執行骨架RED/Expected/Observed/GREEN/DB acceptance；只有static absence baseline，不能充當有效RED。收到root Gate1才鎖contract與建立stub。
