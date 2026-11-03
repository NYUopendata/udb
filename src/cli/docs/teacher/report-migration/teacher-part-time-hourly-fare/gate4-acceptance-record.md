# 教13 Gate 4 隔離驗收

狀態：**Gate 4 資料驗收已執行，待主 agent 審查**。本批限 114 學年度技職司及高教司核定平面來源。原件未修改；正式 `HEIP_114_PRODUCTION` 僅 SELECT，寫入 0。隔離 SQL 僅在本機 `127.0.0.1:14352` 的五個 `IPWEB_TEACHER13_*_20261012` allowlist 新資料庫操作，未與教12資料庫混用。

## 原件至目標對帳

[獨立 oracle](oracle/replay_gate4.py) 直接讀兩份核定原始 XLSX，另用隔離庫學校參照取得校鍵，不讀 normalized 產物、不使用受驗 mapping 或 CLI 轉換碼產生預期值。Gate 2 原件／平面 2,178 格零差；本關卡原件 198 列／2,178 格對 CLI JSON 原格零差，792 筆四職級目標的 9,504 個 JSON 欄值零差。隔離 SQL 792 筆以五欄自然鍵定位，八個業務欄逐筆核對零差；`HAVE_DATA`、`ACTIVE`、serial 與其餘技術欄另由 [16 欄斷言](evidence/gate4-sql-invariants.json) 驗證。TVEDB／HEDB 薪額總和分別 423,050／312,450，合計 735,500，三個完整隔離庫逐司同值。機器紀錄見 [重播](evidence/gate4-replay.json)與[總額](evidence/gate4-amount-totals.json)。

隔離目標表以正式 schema 唯讀查得的 16 欄型別、長度、NOT NULL、`RptSeq` identity 與兩個 index 建立；現行 206 筆學校主檔參照、唯一 114 上學期期間與 `SEQ_RPT` 起值唯讀擷取後在本機建立所需欄位子集。參照表是功能子集，並非正式參照表全 schema 複本。正式目標 schema／參照的唯讀事實與隔離庫實跑結果分開記錄於 [bootstrap](evidence/gate4-bootstrap-main.json)及[正式唯讀](evidence/gate4-formal-readonly.json)。

## 隔離交易案例

| 案例 | 交易前 → 後 | 結果 |
| --- | --- | --- |
| 首匯 | 0 → 792，`SEQ_RPT` 321703883 → 321704675 | TVEDB 456、HEDB 336；792 新列 `ACTIVE=N`，逐欄對帳零差。 |
| 保留既存全重匯 | 792 → 792，資料 hash 與序號不變 | 792 同值忽略，寫入 0，原 `ACTIVE` 不變。 |
| 部分既存 | 預植兩筆 `ACTIVE=Y`，2 → 792，序號增加 790 | 兩筆全欄保持、790 新列 `ACTIVE=N`，逐欄對帳零差。 |
| 既存薪額異值 | 預植一筆不同薪額，1 → 1 | 792 列整批拒絕，資料 hash 與序號不變。 |
| 既存自然鍵雙筆 | 目標正式 unique index 含流水鍵，隔離預植同自然鍵兩筆；2 → 2 | CLI 明確整批拒絕且指出來源列，資料 hash 與序號不變。 |
| 真 SQL 故障／重試 | CHECK constraint 強制薪額不符：0 → 0、`SEQ_RPT` 321703883 不變；解除後 0 → 792、序號至 321704675 | 故障列標 `rolled_back`，未回報 written；解除後重試成功，逐欄對帳零差。資料庫 identity 的失敗配置空號不要求回補。 |
| 來源重複／錯薪額 | 主庫 792 → 792 | 合成 normalized 複製來源列 2 到 3，公開 CLI 指出 `tvedb:2`／`tvedb:3` 並整批拒絕；第 19 列空薪額與第 20 列非整數分別定位欄位，皆零寫入。合成產物只留 `/tmp/udb-teacher13-gate4`，SHA 見[負例](evidence/gate4-negative.json)。 |

上述每次交易前後的列數、全列 SHA、`ACTIVE` 分布與 `SEQ_RPT` 值、每次 CLI exit／輸出 SHA，均在 `evidence/gate4-replay.json`；故障案 `before`、`afterFault`、`retry`、`afterRetry` 分別列明。原始 CLI JSON 輸出留本機 `/tmp/udb-teacher13-gate4`，受版控摘要只放必要計數、SHA 與原列定位。測試與證據檔 SHA 入口見 [Gate 4 索引](evidence/gate4-evidence.json)。

此為隔離 raw 匯入驗收，不表示正式匯入、發布、112／113 年或衍生檢視已完成。Gate 5 清單與 scoped commit 尚待主 agent 放行。
