# 2026-08 技專第二週期校務評鑑作業經驗

## Metadata

- item_type: `lessons-learned`
- status: `confirmed`
- owner: `OpenData`
- source_chain:
  - [`IE-20260831-1150626-TVEDB-CYCLE2-01`](../evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)
  - [校務評鑑匯入 Workflow](../operations/institutional-evaluation-import/README.md)
  - [校務評鑑 CLI contract](../../src/cli/docs/contracts/institutional-evaluation.contract.yaml)

## 結論

供應者交付的公開寬表不能直接套用既有固定批次 CLI。安全作法是先保存原檔與雜湊，以前一個已知基準和 production 有效快照交叉比對，再用批次 profile 產生 deterministic 七欄長表。JSON 預寫入只能證明寫入計畫，一般單元測試也不能證明 SQL Server 的 schema、BulkCopy、sequence 與交易實際可用；正式資料庫前必須先在可拋棄的 Docker MSSQL 建立 production-equivalent 基準，完成兩輪實寫、逐值查核、替換 rollback 與清場。真正替換既有有效資料時，仍須先修正 View 的有效列篩選，並在同一交易完成新列啟用、舊列停用與雙側 audit。

## 經驗與固定改進規則

| 觀察 | 影響 | 後續固定規則 |
| --- | --- | --- |
| 外部來源為 73 校寬表，既有 CLI 固定為另一批 20 列長表 | 直接執行會因週期、來源、分類與筆數錯誤而拒絕，若硬改檔案則失去來源鏈 | 每批以明示 `--profile` 綁定週期、來源、分類、值域、筆數與分布；外部原檔永不覆寫 |
| 73 校中只有 20 校有新結果 | 匯入完整 365 列會不必要地替換 265 個相同值業務鍵 | 先比對基準與現況，只產生有差異的業務鍵；本批固定為 20 校 × 5 項共 100 列 |
| 第一次產生的 XLSX 雖內容相同，重跑 SHA-256 仍不同 | 僅以列值驗證無法證明產物可重播 | 固定 Open XML core properties 與 ZIP entry 時間；正式轉換必須連續重跑並通過位元組級 parity |
| 校碼 `1036` 同時有現行健行科技大學與已失效清雲科技大學主檔 | 未排序的 `FirstOrDefault` 可能把同一來源解析成不同 key | 校務評鑑查詢必須限定精確校碼、`ACTIVE=Y`、`IS_OLD` 非 `Y`，並以單筆語意拒絕歧義 |
| JSON artifact 的 `committedRowCount` 是「已提交至 JSON provider」，不是資料庫 commit | 單看欄位名稱可能誤判已寫入 MSSQL | 同時核對 provider、`hasDatabaseSideEffects=false`，並在命令前後緊鄰查核主表、log、最大序號與 cycle 筆數 |
| 共用 `SEQ_RPT.NOW_VALUE` 在非緊鄰觀察間持續增加，但本表最大序號不變 | 只比較一個共享 sequence 可能把其他作業誤歸因於本命令 | 使用緊鄰 before/after 取樣；sequence、目標主表與 log 必須一起判讀，並保留並行漂移事實 |
| 上次流程雖有 JSON dry-run 與測試，沒有以本批 production-equivalent 基準在 Docker MSSQL 完成實寫驗收 | 可能直到正式資料庫才發現 schema、collation、seed、BulkCopy 或 SP 問題 | 固定新增 G1：fresh volume、365 筆基準、100 筆實寫、逐值查核、替換 rollback、清場、第二輪重跑與 teardown；正式寫入改為 G2 |
| 第一次容器基準把來源中的相容表意字 `⾧` 直接寫入 production 的 `VARCHAR(100)` 欄位模型 | 5 筆長庚科技大學基準校名在容器比較成 `?庚`，第一輪驗證失敗 | 原始來源字元不變；只對容器舊基準校名套用 Unicode NFKC，且須先以 production 唯讀比對證明全部 73 組名稱一致 |
| 替換 SP 第一次在真實 SQL Server parse 時出現 ambiguous column，預演工具又因同批重複宣告 marker 變數而失敗 | 靜態閱讀與一般測試沒有覆蓋 server-side parse 及完整交易批次 | G1 必須把 SP 部署到測試容器並執行完整 `BEGIN TRANSACTION`／`ROLLBACK`；失敗保留證據、修正後兩輪重跑 |
| CLI 的連線覆寫不是通用 `ConnectionStrings__*`，而是 `IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING` | 錯誤變數名稱會在 lookup 前安全失敗，但可能被誤判為資料問題 | workflow 明示 CLI 專用環境變數名稱；連線 secret 只來自未追蹤設定或環境，receipt 不記錄其值 |
| `ACTIVE=N` 候選列仍會進入現行 View，因為 View 未篩選有效列且把 `ACTIVE` 放入 `GROUP BY` | 本批即使不啟用，只做 G2 insert 也會讓 live View 從 73 列變成 93 列，形成未授權的發布影響 | G2 前必須純 SELECT 模擬候選加入後的 View；若輸出改變，先取得獨立 View DDL 核准並部署 `ACTIVE='Y'` 篩選，再回到 G2 |
| 現行 TVEDB 第二週期 View 沒有 `ACTIVE='Y'` | 新舊列即使正確切換，View 仍可能投影失效歷史群組 | G4 前先版本化並部署有效列篩選，證明部署前後目前 73 校輸出不變，再允許替換發布 |
| 本批 100 個業務鍵已有有效舊列且主表沒有 trigger | 分開啟用與停用會產生中間重覆狀態，且任一側可能漏 audit | G3、G4 同時核准後，以一個明確交易執行 100 筆新 `N→Y`、100 筆舊 `Y→N` 與 200 筆異動前 audit；先 ROLLBACK 預覽 |
| pymssql 在 autocommit 關閉時已建立隱含交易，再執行明示 `BEGIN` 會使 `@@TRANCOUNT=2` | 若只呼叫 driver `commit()`，可能無法證明 DDL 或資料究竟在哪個交易邊界提交 | pymssql 的治理 SQL 使用 autocommit connection，再由 SQL 明示單一交易；commit 前必須為 1，提交與新連線必須為 0，否則先回滾 |
| production 的 `NAME` 是 code page 950 `VARCHAR`；pymssql 直接讀取顯示單位元亂碼，但實際 bytes 正確 | 只看 client 解碼可能把正確資料誤判為亂碼，或反過來漏掉真實編碼問題 | 同時以 SQL Server `CONVERT(nvarchar)` 驗證文字及 `CONVERT(varbinary)` 比對來源 CP950 bytes；兩者均通過才算逐值驗收 |
| production replacement preflight 時，共用 `SEQ_RPT` 已被其他作業推進，但本次替換不配置新 key | 把共享 sequence 的舊快照當固定 assertion 會產生與本批無關的 false negative | 先判斷資源是否由本作業異動；替換 gate 以 200 筆目標列、完整業務鍵、log、View 與 transaction count 為準，共享 sequence 只記錄觀察值 |
| SQL Server 將 `CREATE OR ALTER PROCEDURE` 的 stored definition header 正規化為 `CREATE   PROCEDURE` | 直接比較原始 definition hash 會在內容等價時停止；若完全忽略 hash 又可能漏掉真實漂移 | 同時保存 asset／database raw hash，另做只容許 header 轉換的 canonical hash；其他任何差異仍拒絕執行 |

## 已納入的控制點

- contract 0.4.0 新增 Docker MSSQL G1 驗收並將 production 寫入移至獨立 G2；0.5.0 加入 G2 前的 live View 隔離條件；0.6.0 固定明示交易與 code page 驗證；0.7.0 再納入 production 全交易 rollback preview、共享 sequence 判讀與 procedure definition canonical 比對。0.3.0 的 profile dispatch 與舊 profile 相容性維持不變。
- workflow 改為 profile 驅動，不再固定假設 10 校、20 列或每校兩項。
- 保存批次專用 deterministic 轉換器、轉換 receipt、JSON 逐列驗證及緊鄰 DB 無副作用查核。
- Docker 測試庫使用正式 DDL 權威與 `Chinese_Taiwan_Stroke_CI_AS`，已完成兩輪 365＋100 筆實寫、逐值 parity、200 筆 audit rollback 預演、清場與 teardown。
- 雙側 audit 的原子替換 SP 已先完成 production 全交易 rollback preview，再依獨立 G3／G4「正式切換」核准提交；正式結果為 100 筆新版啟用、100 筆舊版停用、200 筆 audit、View 20 校更新／53 校不變，且兩次新連線驗證通過。
- View 正式 DDL 已放在 `core/operations/database/institutional-evaluation/`，完成 rollback 預演、production 部署與新連線 73 列語意 parity 驗證。
- G2 preflight 曾因 View 73→93 的預測影響在正式寫入前停止；View 安全條件完成後，G2 已新增 100 筆 `ACTIVE=N`，新連線逐值及 CP950 bytes 驗證通過。

## 尚待決定

- G3／G4 production 正式切換已完成；尚待 G6 reviewer 核對 evidence manifest、receipts 與限制後決定是否關閉本批。
- 外部原檔與衍生匯入檔是否納入 Git LFS 或其他受控文件庫。
