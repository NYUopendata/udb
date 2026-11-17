# Verification 資料結構分析

status: candidate-static；現行 DB 比對：NOT_RUN。延續主目錄來源版本及排除範圍。

本輪套用 `erd-maintain` 的限定程式引用掃描與 schema 對照方法。技能預設 `scripts/config.json` 不存在；未嘗試其他環境或推測正式資料庫。此處是 repository 文件及 EF 模型的分析，不是現行 DB 結論。

## 產物與重現

- [欄位清冊](inventory.md)：20 個物件，包含四張核心表、四張 LOG、十張共用表及兩張 View。
- [靜態證據](static-evidence.json)：15 個限定程式檔的引用、模型欄位與來源 SHA-256。
- [重算腳本](collect.py)：repo 根目錄執行 `python3 external/as-is-candidates/verification/schema/collect.py`。

引用掃描使用技能的 `scan_file`，另以大寫識別字補抓直接 DbSet 方法呼叫及 new Entity；補抓標為 candidate，可能含註解／字串，不是完整語意分析。僅對選定範圍標 IN_USE／DEPENDENCY，不產生全庫 UNUSED 結論。EF 模型僅用於結構比對，不拿來證明業務引用。

## 核心發現

以下 S 記錄皆為文件／模型觀察；同編號 SD 為 open 的遷移處置，決定者角色為系統負責人與 DBA（姓名、期限待指派）。不得把缺少約束文件解讀為現行 DB 沒有約束。

| S / SD | 觀察 | 遷移影響與核對方式 |
|---|---|---|
| 01 | 四張核心表與 SYS_B_FILE 的 DDL 以 RPT_SEQ 為 PK；Repository 常依 *_KEY 查找，兩者不同 | 核對業務鍵唯一索引、重複值及 FK；不可直接把應用鍵當 DB 主鍵 |
| 02 | DDL 文件 RPT_SEQ 未列 IDENTITY，但 SSDL 標 StoreGeneratedPattern=Identity | 現行 sys.identity_columns 必查；未核對前不能拿文件 DDL 直接建新庫 |
| 03 | FORM.QA_OPENDATA_STAT_KEY 是 nvarchar(12)，RESULT 同名欄位是 nvarchar(50)；Result ViewModel 則限12字 | 以現有長度分布核對是否有超長、無法對應主表的歷史值；不得直接截短 |
| 04 | RESULT.UNIVERSITY_KEY 是 nullable varchar(12)，SIGNATURE 是非空 nvarchar(50)，NOTIFY 使用 UNIVERSTIY_KEY varchar(12) | 核對缺學校、字元集、長度、學校鍵與代碼映射；新契約需一致識別，舊拼字只留 adapter |
| 05 | RESULT 無獨立 PERIOD_KEY，經 QA_OPENDATA_STAT_KEY 連 FORM 才取得期別；SIGNATURE／NOTIFY 自帶 PERIOD_KEY 與 SECTION | 已確認的學校＋期別＋表冊業務鍵須正確展開；階段的識別方式仍需核對 |
| 06 | 主表有 *_SERIAL_KEY，LOG 也有，但不是 SSDL rowversion | 手動加1不能證明並行安全；應分清修改序號、稽核版本、資料供應版本與檢核輪次 |
| 07 | TRX_DATE 是長度19的文字；LOG 有 TRX_MODE、LOCAL_HOST_IP、LOCAL_HOST_NAME；SIGNATURE_LOG 的 SSDL 未見主表 ENTITY_STATUS | 日期格式／時區、歷史可重建程度需核對；IP 長度15不能容納一般 IPv6 字串，屬新契約差異候選 |
| 08 | SYS_B_FILE 只有 DATA_KEY、路徑、檔名、大小等；未見核章輪次／資料版本欄位 | 單看有檔案不能符合 M05／M09 的「修改後重新核章」；須設計附件與當次核章要求的關係 |
| 09 | 既有四張 LOG 未找到 ERD 單表文件；可從 SSDL 讀到欄位 | 補取現行 LOG DDL、索引與保存政策；現有欄位清冊不能代替 DB 驗證 |
| 10 | 進度 View 與表冊 View 在 SSDL 有模型 Key | View 模型 Key 不代表資料庫 PK；須驗證實際輸出唯一性與跨期 join，不能直接作新 entity identity |
| 11 | 核心表欄位未見管理者解鎖範圍／期限／原因、異動批次、再檢核輪次 | 已確認能力需要新持久化設計或找到既有外部承載者；不能宣稱加一個狀態欄就足夠 |

S01–08 的欄位來源見 inventory 與 static-evidence；程式與 ViewModel 錨點見上層 evidence.md。S11 僅限已讀核心模型，不宣稱整個舊系統不存在這些能力。

## 關聯圖：程式與 View 使用的邏輯關聯

箭頭代表查詢／業務關聯，**不表示已驗證的實體 FK 或基數**。

```mermaid
flowchart LR
    Period[SYS_B_PERIOD] --> Form[AUDIT_FORM]
    Report[SBR_REPORT_DISPLAY] --> Form
    Form --> Result[AUDIT_RESULT]
    School[SBRD_UNIVERSITY_MTL] --> Result
    School --> Signature[AUDIT_SIGNATURE]
    Period --> Signature
    Signature --> File[SYS_B_FILE: DATA_KEY]
    School --> Notify[AUDIT_NOTIFY: UNIVERSTIY_KEY]
    Period --> Notify
    User[SYS_B_USER / GROUP_MATCH] --> Operator[SBR_REPORT_OPERATOR]
    Operator --> FormView[AUDIT_FORM_VIEW]
    Form --> FormView
    Form --> Progress[FORM_CURRENT_STATUS]
    Result --> Progress
    Signature --> Progress
    Notify --> Progress
```

## 實際 DB 與資料驗證仍須完成

1. 由明確指定的環境取得 schema snapshot：PK／unique（含 filter）、FK、非唯一索引、default、check、identity、computed、collation、trigger、SP／function／job 與 View 定義。技能 extractor 未完整涵蓋所有項目，不能只跑它就宣稱完成。
2. 與 DDL 文件、EF SSDL 及 API 欄位三方逐欄比對；記錄來源版本與擷取時間，不覆寫舊證據。
3. 僅輸出去識別化統計：各表資料量、空值／長度／狀態碼、業務鍵重複、跨期重複、孤兒結果／附件／LOG、檔案大小與實體存在性。
4. 核對 DB 與 Repository 的 save/transaction 行為：結果＋LOG、核章＋metadata、通知次數是否在同一交易，外部檔案及郵件另驗證補償。
5. 新 schema 草案才依已確認能力設計：結果歸屬、供數異動範圍、再檢核、核章版本、管理者兩種解鎖範圍與稽核。先寫資料對照與歷史處理，再考慮建庫／搬移。
