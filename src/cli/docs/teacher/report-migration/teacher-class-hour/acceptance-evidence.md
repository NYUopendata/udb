# 教4-1 逐人明細匯入驗收

狀態：114 技專第三次 `教4-1` 與高教第三次 `教1` 的**逐人明細隔離驗收通過**。目標僅 `SIRD_TEACHER_STATISTICS`；81,682 筆原件列各一筆，兩來源均 `ACTIVE=N`。機器可讀的筆數、雜湊、欄位數、環境及重播結果見 [acceptance-facts.json](acceptance-facts.json)。原件含教師資料，完整 JSON 預覽保留於忽略版本控制的 `.local`；此目錄僅存無個資摘要和可重跑程式。

## 逐層對帳

| 層次 | 技專 | 高教 | 結果 |
| --- | ---: | ---: | --- |
| 原件直接讀 → Python 平面，逐格及原列號 | 30,429 列 × 20 欄 | 51,253 列 × 21 欄 | 1,684,893 格、0 差異；來源／manifest／輸出 SHA 核對 |
| 原件獨立 oracle → CLI JSON，45 目標欄＋5 筆列資訊 | 30,429 列 | 51,253 列 | 4,084,100 格、0 差異；JSON 前後隔離表 0 列、`SEQ_RPT=0` |
| JSON → 隔離 SQL，42 非動態欄 | 30,429 列 | 51,253 列 | 3,430,644 格、0 差異；`RPT_SEQ` 1–81,682、`TEACHER_KEY` 與 `SEQ_RPT` 連續，稽核日期格式有效 |

Oracle 的技專來源由 openpyxl 3.1.5 **直接讀 XLSX**，高教由 xlrd 2.0.2 **直接讀 BIFF XLS**；[原件／平面程式](oracle/verify_raw_flat.py)與[目標投影程式](oracle/verify_json.py)手寫核定欄序與業務轉碼，不載入受驗的 JSON mapping、共用 Python 正規化邏輯或 LibreOffice 轉檔中間檔。原件第 18 欄時數總和為技專 235,120.23、高教 295,893.88，零時數分別 369／2,419；高教 11 筆額外同值列均保留。manifest 的原列號、來源／轉檔／產物雜湊另逐項核對。

## 隔離資料庫與交易

在本機 `127.0.0.1:14349` 新建 `IPWEB_TEACHER_CLASS_HOUR_20261008`。目標表由[正式表唯讀 metadata](formal-schema-readonly-check.json)的 45 欄、型別、長度、precision、nullability 及 `RPT_SEQ IDENTITY(1,1)` 建立，無正式表索引／PK／unique；[隔離建庫程式](oracle/bootstrap_isolated.py)逐欄核對。`SYS_B_UNIVERSITY` 206 筆及 `SYS_RPT_MST` 46 筆由[已驗 2026-10-07 正式參照快照](../teacher-integration/formal-reference-bootstrap-2026-10-07.json)複製並核對全部列雜湊；`SYS_SEQ` 使用該快照隔離庫的 1 筆合成起始資料。參照表複製時未保留原索引／約束，故此為**正式值快照＋隔離 schema overlay**，不是正式庫驗收。

同庫不清空既存 81,682 筆重匯技專、高教，兩次均依契約以 exit 2 拒絕；全部列 SHA 與 `SEQ_RPT` 前後相同。[重匯程式](oracle/replay_transactions.py)保留同庫狀態。另將舊 `SYS_RPT_MST` key 設為 inactive、同年度／學期新 key 設為 active：舊 key 精確查重 0 筆，期間 JOIN 查得 30,429 筆；修正後 CLI 仍拒絕重匯，全部列 SHA／序號不變，參照狀態已復原。[key 切換 RED→GREEN 與隔離 SQL 證據](key-switch-red-green.json)記錄此修正。在第二隔離庫 `IPWEB_TEACHER_CLASS_HOUR_ROLLBACK_20261008` 先置一筆 sentinel，注入真 SQL `CHECK(CLASS_HOUR<=20)` 使第 51 原列的 BulkCopy 失敗；事後 sentinel、整表列雜湊與 `SEQ_RPT` 不變。移除注入約束後不清庫重試，30,429 技專列全數成功且 1,278,018 個非動態欄 0 差異，sentinel 仍在；資料庫 identity 失敗配置的空號依 SOP 不回補。[失敗／重試程式](oracle/verify_rollback_retry.py)記錄此流程。

## 關卡與限制

[COE 審查](coe-review.md)保留 `historical_sequence_gap`：原實作前 Expected 鎖定及 RED fill 前 reviewer 簽核無證，不能由本輪驗收倒填。主線 reviewer 已核准[當前 prospective gate](current-gate-lock.json)；其後[重新擷取的 Observed](fresh-observed-graph.json)七階段與 Expected 相符。隔離副本對最終提交版 22 個案例逐案完成真 assertion RED→GREEN，132 個 log／TRX 見[補救證據](remediation-evidence.json)。其中 21 案與歷史案例同名；舊 table 測試[原檔](evidence/historical-table-test.cs.txt)已還原，但因正式 `RPT_SEQ IDENTITY` 裁定而由現行 44 欄 bulk 測試取代。九批歷史測試檔僅四批 SHA 與最終提交版相同、五批曾演進；本輪補救不追認歷史 test-first，第二 reviewer 已准許限定範圍 closeout；歷史時序缺口仍列限制。

CLI 實際只載入隔離設定，驗收過程未寫正式庫；正式庫只查 metadata，正式參照使用已驗快照。報表 view 衍生平均、其他年度／版本及正式資料寫入不在此表冊核定範圍。CLI JSON 原始預覽及本機 SQL 隔離庫可依 [acceptance-facts.json](acceptance-facts.json) 的 SHA 與腳本重核；交付 repo 不含個資列。

最終回歸：CLI 測試專案 build 0 warning／0 error、unit 1,341/1,341、Python 285 passed 與 28 subtests passed；命令、exit code 與[完整 log／TRX 封存](evidence/final-regression-logs-trx.tar.gz)的 SHA 記於 [acceptance-facts.json](acceptance-facts.json)。
