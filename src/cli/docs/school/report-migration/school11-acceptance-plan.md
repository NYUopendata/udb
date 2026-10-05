# 校1-1 離線 SQL 驗收計畫

執行結果：2026-10-05已完成，見[驗收紀錄](school11-acceptance-2026-10-05.md)。本頁其餘內容保留原計畫與當時阻擋；正式metadata／reference未驗的限制仍有效。

狀態：bundle及新隔離庫／全部readonly smoke PASS；SOP補救及新gate PASS。首HEDB JSON遇Shape CP950失敗，僅sentinel1／SEQ0，表冊雙輪／rollback尚未完成；等待[0.6字元映射候選](school11-target-encoding-amendment-proposal.md)的NBSP決策，不重建／reset。

## 輸入及邊界

- 實來源：11410第三次高教1846列、技專1173列。原檔hash見source observations；逐cell normalized parity、無blank資料列、synthetic resolved-grain重複0見normalization evidence。
- 本地bundle：`src/cli/.local/school11/bootstrap`；manifest SHA-256 `b51c038bfbd9e7e847cab6835338622890a0df5e8ba4010de0d19f8e267b93f1`。Root已核6 SQL artifact hashes、17欄、identity／collation／coverage。
- 目的庫 `IPWEB_SCHOOL11_ACCEPTANCE_20261003`，容器 `udb-acceptance-school-20261003`，loopback14345，已建立並通過readonly smoke；既有accounting containers不可reset／stop。
- 139所學校碼與名称來自兩source；UNI- key、CURRENT／ACTIVE／nonold／FIXTURE類型均模擬。學制4個HEDB code與4個TVEDB name各自獨立synthetic key，沒有推定跨profile code-name關係。
- 7 baseline tables供共享bootstrap；實際callsite只用SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL、SYS_SYSTEM_DET、SYS_SEQ、target。其他baseline不算业务依賴。
- ERD的RPT_SEQ沒有identity metadata；02明示overlay IDENTITY(101,3)，不由SYS_SEQ反算。正式schema、正式reference均NOT_VERIFIED。

## 驗收器設計

長期oracle應位於`tools/acceptance`，與`tools/excel/normalize_excel.py`分離。由原始xlsx＋manifest＋readonly reference snapshot建expected，不使用CLI輸出生成expected，JSON與SQL只是各自actual。任務mutation及本次日期專用建庫腳本維持`.local`／COE，不混入長期tests。

| 驗證 | 必須觀察的事實 |
| --- | --- |
| 連線防護 | 顯式覆寫最高優先IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING；只允許127.0.0.1:14345及指定DB，SQL先核DB_NAME、server/port；不輸出credential。JSON也需同一lookup防護。 |
| Schema | sys.columns全17欄ordinal/type/length/nullability、PK與identity獨立查sys.identity_columns(seed101/increment3)；CP950 collation及column codepage。 |
| 原始來源 | 原/normalized/manifest hashes；原檔獨立openpyxl讀取，原本型態blank檢查、source cell parity；全部3019列逐值比較，不只計數。 |
| Rules oracle | 文字學校碼padleft保留1R03、snapshot一對一lookup、header順序lastwins、raw-year五欄firstwins、年度Int32、完整sourcePath分類。unknown/missing與正式snapshot差異另列。 |
| JSON | 新檔策略、17欄完整、text range及NULL literal、empty remark、固定serial/HAVE_DATA/ACTIVE/Robot；identity ordinal placeholder與keyplaceholder明列，不誤當已commit。 |
| 首輪及次輪 | 兩profile各執行两輪，途中不reset；每輪合計3019，兩輪6038。既有sentinel不可變；業務key唯一／單調、SYS_SEQ精確增加prepared count；DB RPT_SEQ按獨立identity規格，不要求等於key。 |
| 全欄／數值 | 排序依實際identity取每次insert分段，完整17欄比對；clock須合法19字格式且在該次effect時間窗內、同批一致。YEAR與serial等真整數欄可彙總；費用是文字，禁止decimal化掩蓋ranges。 |
| 回滾再試 | 只在專屬庫加入可控會觸發實際bulk失敗的constraint，先記target+sentinel+SYS_SEQ快照；failure後target與SEQ不變，identity gaps允許。解除測試constraint後retry成功；不修正式DB。 |

## 長期單目標 tests 規劃

### Process／replay 證據介面（contract0.5）

每個 process receipt 必填 `kind`（json/sql/failure/retry）、`profile`、`round`、`argv`、實際 `exit`、本地 wall-clock `started`／`finished`（yyyy/MM/dd HH:mm:ss），以及 `stdout`、`stderr`、`outcome`、`before`、`after` artifact 的 path／sha256。stdout 必須可解析且等於 outcome；snapshot 含完整17欄 rows 與 sequence。所有 path 必須可讀且 hash吻合，不能以 manifest 中的 PASS 取代過程。receipt 中失敗唯一 constraint 名必須以 `CK_ACCEPTANCE_` 開頭；其實際名稱需匹配 UnexpectedImportError，PrepareWrite已成功且Commit未成功。

receipt 另必填明確 `timezone: Asia/Taipei`，不能把未標時區的主機時間混比。snapshot需完整row keys及integer sequence，重複RPT_SEQ拒絕而非dict覆蓋。成功exit0／failure exit2，timeout、parse failure不是bulk rollback證據；前五stage順序需完整。identity seed/increment與collation由明示reviewed acceptance profile傳入oracle，不含本次101/3的隱藏預設。

replay manifest 保存動態 profile inventory 與有序 receipts。各 profile 的兩輪 SQL、JSON、一次真正bulk failure及其retry都不可缺；相鄰 snapshot 必须完整連續，既存 sentinel不可變。各次增量由獨立 raw source expected 導出，不能從JSON反推expected，也不硬編1846／1173。SQL identity允許失敗消耗的間隙，但必須來自101/3實際schema。

transport 僅允許明確 `unix:///var/run/docker.sock`，拒DOCKER_HOST遠端及DOCKER_CONTEXT改道。先inspect比對container名與單一127.0.0.1 port，再exec sqlcmd查DB_NAME／MachineName／local_tcp_port；比對前不可讀business snapshot。密碼只從環境繼承SQLCMDPASSWORD、不出現在argv、SQL文字或oracle報告。查詢採固定readonly清單、不接受任意SQL參數。新檔report策略不得覆寫來源或既有證據。

Oracle先stub→behavior RED再fill：來源profile分類、fee range保留、raw-year grain、錯表頭／錯hash、empty/physicalblank区分、schema欄位錯序、identity與SYS_SEQ不相等、兩輪diff、sentinel污染、回滾diff。每項只鎖一項規則，不放日期路徑、任務phase、migration完成數等短期斷言。MSSQL整合需可選專屬localconnection，缺少時明確skip而非PASS。

## 待決及禁止升格

COE補救／oracle／bootstrap與readonly smoke已核定，但實source Shape字元映射需完成0.6決策與獨立review。續跑須新attempt與舊sentinel／SEQ0完整校驗，不再次插sentinel；全部gate完成後仍需Root review才可本地commit，禁止push。共用sequence極限int overflow為基線風險，只驗安全小初值。
