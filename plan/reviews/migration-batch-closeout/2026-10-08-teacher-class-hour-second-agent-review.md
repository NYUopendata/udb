# 教4-1 第二個 agent review

狀態：三項 finding 已修復並完成第二 reviewer 複核；同意本表**當前 prospective gate 與限定範圍 closeout／scoped commit**。歷史 `historical_sequence_gap` 保留。範圍與問題參照[review prompt](2026-10-08-teacher-class-hour-second-agent-review-prompt.md)。

## Findings

1. 中：`TeacherClassHourTableGateway.BatchExists` 只比 `RPT_MST_KEY` 與資料來源；同年度／學期有效報表主檔換鍵後，可能漏判舊批。須依契約的年度／學期／來源查重，並測 key 切換。
2. 中：驗收事實檔記錄的 `verify_raw_flat.py` SHA 與現檔不符。固定腳本後須重跑原件→平面及原件→JSON 對帳，不可只更新雜湊。
3. Gate：COE 有 `historical_sequence_gap` 與補救計畫，但尚無隔離 stub 的 `remediation_red_green` 執行證據。當前 lock 不追認歷史 Expected／RED 事前關卡。

其餘已核對：原件 oracle 與受驗 mapping/正規化程式分離；原件→JSON→隔離 SQL 的逐列核對路徑與保留資料重匯、注入失敗後重試有相應檢查；runtime 七階段走 tracked pipeline。正式參照為既有快照，隔離複製未保留參照索引／約束；正式資料與正式寫入未驗。

## 修復與覆核

1. `BatchExists` 改以舊批 JOIN `SYS_RPT_MST` 的年度／學期與來源查重，保留目標表 `TABLOCKX,HOLDLOCK`；新測試有事前 RED→GREEN，隔離 SQL 換 key 重匯 exit 2，既存 81,682 列及序號不變。
2. 固定獨立 oracle 腳本後，重跑原件→平面及原件→JSON：1,684,893 格與 4,084,100 格均 0 差異；所有腳本、摘要封包 SHA 均與現檔一致。
3. 隔離副本對最終提交版 22 案逐案取得可編譯、可發現、真 assertion RED→GREEN，132 個完整 log／TRX 封存。21 案與歷史同名；原 table 測試 bytes 已精確還原，因正式 `RPT_SEQ IDENTITY` 裁定改為 44 欄 bulk 版本。九批歷史 test-file SHA 只有四批與最終版一致、五批曾演進；此補救不追認原實作前 Expected／RED review。

第二 reviewer 已依主線 `/root` 轉達核對新版 contract SHA 與其餘四個鎖定檔，確認修訂只更新隔離驗收狀態及初次無表的時間界線，未改來源或資料語意。最終 build 0 warning／error、CLI unit 1,341 passed、Python 285 passed／28 subtests；證據見[本表驗收](../../../src/cli/docs/teacher/report-migration/teacher-class-hour/acceptance-evidence.md)。准許限定範圍 scoped commit；正式資料寫入與報表 view 不在本次結論。
