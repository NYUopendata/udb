# 一覽表匯入與錯誤回報 Context

## Metadata

- item_type: `knowledge`
- status: `draft`
- owner: `OpenData`
- 更新：2026-11-09（115學年第1次提供作業後）
- source_chain:
  - [115學年第1次匯入 COE](../../../Docs/COE/2026-11-09-ulist-115-first-import.md)
  - [一覽表匯入作業流程](../../operations/ulist-import/README.md)
  - [設計決定](../../design/ulist-cli-migration/decisions.md)、[錯誤報表設計](../../design/ulist-cli-migration/error-export.md)、[行政覆核契約](../../design/ulist-cli-migration/administrative-review.md)
  - [標準化與額外補償](../../../tools/ulist-normalize/README.md)、[ulist CLI](../../../src/ulist-cli/README.md)

本文件給人員與 AI／Agent 在處理一覽表匯入、錯誤回報與行政覆核前先讀，說明資料怎麼流動、哪裡是權威、哪些規則已被使用者確認。操作步驟見流程文件，問題與教訓見 COE。

## 1. 資料流

| 階段 | 做什麼 | 產出 | 權威 |
|---|---|---|---|
| 來源收件 | 高教一份多工作表 xlsx；技專12份單表 xlsx | 原檔與 SHA-256、source-manifest | 原檔不改寫 |
| 標準化 | Python 去前後空白、整格 NULL→`-`，轉為12張標準表 | standard.xlsx、provenance、manifest | `tools/ulist-normalize` |
| 校區比對 | CLI 唯讀查上一期公開 SECOND 的校區 | 校區比對報告 JSON | CLI |
| 額外補償 | 取代往年匯入前的人工調整（見第4節） | 補償後套件、compensation-log | `compensate_ulist.py` |
| validate／commit | CLI 檢查、投影、品質規則、網址檢查；commit 寫入正式庫 | 匯入批次、SBR 錯誤、receipt | ulist CLI |
| 錯誤匯出 | `export-errors` 依批次產生總表、分校檔、internal、supplemental | Excel 與 error-export.json | ulist CLI |
| 行政覆核 | 行政在匯出 Excel 上判斷真錯誤／誤報 | `*-行政.xlsx` | 行政 |
| 覆核回寫與再匯出 | 把覆核結果寫回 SBR 的 ACTIVE，再匯出 | 覆核後匯出資料夾 | SBR_IMPORT_ERROR |

匯入後業務資料 ACTIVE=N（尚未公開）；公開是另一個決定。

## 2. 資料表與語意

- **ULIST_IMPORT_BATCH／SELECTION／SOURCE_RESULT／ISSUE／ROW_MAP**：批次帳本。ROW_MAP 記錄每個目標列屬於哪個批次與來源列，是批次範圍、移除與錯誤匯出的依據。
- **SBR_IMPORT_ERROR（+_LOG）是錯誤的唯一位置**，包含網址錯誤。`ACTIVE='Y'`＝匯出，`'N'`＝不匯出（誤報或行政判定排除）。任何更動都要寫 LOG。
- 舊的三張網址表（University／Department／UnitWebAddressError）不再被匯出讀取，保留待決定去留。
- **SYS_B_UNI_TEA、SYS_B_DEP_TEA、SYS_B_COL_TEA 同時存主管與教師**，以 TEACHER_TYPE 區分（Manager／President／V_President 為主管，Teacher 為教師）。依表名操作錯誤時一定要加 TEACHER_TYPE 條件。
- 學校層級錯誤（例如無校本部、學校無任何學院）的 DATA_KEY 為空白，以 UNIVERSITY_KEY 對應學校。
- 資料庫名稱是 `IP_114_PRODUCTION`，實際承載115學年資料。

## 3. 錯誤報表

- **總表與分校檔**：前16張依舊版 FrmUlistErrorExport 的順序與欄位；之後新增學校、校區、學院、學院主管、院聘教師5張。沒有資料的表與檔案不產生。
- **internal**：學術主管／學制／教師無法匯入、學系無任何主管、學院無任何學院主管。其中三張「無法匯入」只留在 internal，不放總表與分校檔（2026-11-09）。
- **supplemental**：來源問題、拒絕列原值、網址檢查紀錄，供追查，不寄學校。
- **網址錯誤只在三張「網址連結無效」表呈現**，資料來自 SBR 的網址檢查錯誤（ACTIVE=Y）；欄位格式表不含網址連線錯誤，只含「網址格式錯誤」等格式問題。
- 網址可達性受網路影響，同一批網址兩次檢查結果會不同；以行政覆核清單為準，不重新檢查。

## 4. 已確認的業務規則（使用者決定）

| 規則 | 內容 | 來源 |
|---|---|---|
| 覆核 Y/N | 黃色頁籤工作表是覆核過的：留下的列＝真錯誤（Y），消失的列＝誤報（N）；非黃色頁籤維持原狀 | 2026-11-09 |
| 網址錯誤 | 只有 `*-行政.xlsx` 列出的才是真錯誤 | 2026-11-09 |
| 郵遞區號 | 6碼數字（U15） | decisions.md |
| 匯入前補償（U19） | 電話區碼、電話號碼、傳真區碼、傳真號碼、電子郵件、網址空白→「無」；公函發送地依上一期（名稱不符時以地址比對，補完全校須恰好一筆Y）；沒標校本部時依上一期補；整校無校區時新增上一期校本部一列（行政依學校官網核對）。CLI 不取代值、照原規則檢查 | decisions.md |
| 空中大學（U20） | 不檢查「學院無任何學院主管」 | decisions.md |
| 校區身分（U24） | 學校＋校區名稱＋地址；技專「校庫校區唯一識別碼」實為分類代碼，不作身分 | decisions.md |
| 聘書職級（U25） | RANK 存學校填的中文原字；空白、「-」存「無」；代碼表外的職級（實習指導教師、助教、部派護理教師、教官）照原字，不併成「無」。往年手寫 UPDATE 在 plan-work/語法/一覽表/大專校院教師學術專長彙整表.sql，已不需要 | decisions.md |
| 往年人工調整改進程式（U25） | 技專學制狀態 正常→Y、已停招→N；技專單位類別空白→一般系所；聘書職級空白→無（CLI）；縣市別代碼不在代碼表時依縣市別名稱補上一期代碼，名稱對不到再用上一期同校區的代碼（Python 補償；5035 把「彰化市」填在縣市別名稱）。114 以前這些都是人工整合檔或匯入後庫內修改，沒有紀錄 | decisions.md、COE D7–D10 |
| 分機（U26） | 校區、學系、行政單位、主管的分機空白、`-`、NULL→「無分機號碼」，由 Python 補償負責，與往年公開值一致；教師表不處理 | decisions.md |
| 備註、系統補充（U27） | 沿革、學制備註空白→「-」；學制系統補充空白→「-」只限來源有此欄（高教），技專維持空白；由 Python 補償負責 | decisions.md |
| 誤報 | 115學年第1次的學校、校區、學院資料錯誤經行政判定全是誤報；海外校區郵遞區號／電話格式為誤報（issue #337） | 2026-11-09 |

## 5. 位置

- 原始來源與當次作業紀錄：`external/plan-work/匯入資料/<期別>/一覽表/<提供日>/`（含高教、技專、批次移除紀錄、重新匯入版本）。
- 交付行政的網路硬碟：`\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\一覽表\<年度>\原始資料來源\檢核相關\系統\<提供日>\`；本機掛載於 `~/mnt/openinfo`。
- 本機 CLI 版本：`~/.local/share/udb/ulist/releases/<版本>`，`current` 指向使用中版本。
- 行政覆核證據與回條：`~/.local/share/udb/ulist/administrative-review/`（含個資，不進 Git）。

## 6. 環境注意事項

- 連線要加 `Encrypt=True;TrustServerCertificate=True`，否則會出現 TLS 憑證不受信任（-2146893019）。
- 連線 secret 只放在未追蹤設定或環境變數，不寫入證據與 Git。
- OpenInfo 帳號看不到磁碟空間與 errorlog；資料檔空間不足（1101）需管理者處理。
- CLI 不自動建立 ledger 表，新環境要先部署 DDL。
- 資料庫已有本學年資料時，校區比對必須明示 `--baseline-year／--baseline-semester`，否則找不到本學年 SECOND 而失敗。
- 網路硬碟上被開啟（例如 LibreOffice）的檔案無法覆蓋或刪除；發布前先確認沒有開著。
- AI／Agent 對正式資料庫的寫入可能被權限設定擋下；改由使用者執行附斷言與回條的腳本。
