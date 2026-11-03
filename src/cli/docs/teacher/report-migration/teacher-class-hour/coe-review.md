# 教4-1 SOP 關卡補救審查

## 歷史缺口

`d7ff6400e` 已提交匯入實作，`16b3baf1d` 後補揭露：現存證據無法證明 Expected Graph 在實作前經審查鎖定，亦無各批 RED 在 fill 前的獨立 reviewer 簽核。九批 RED 的 build、discovery、test 原始 log 與 TRX 已封存，22 個新案例的失敗是 assertion failure；這些證據**不補足時序與審查缺口**。狀態保留 `historical_sequence_gap`，不改寫為原先 test-first 通過。

## COE 與本輪補救

成因是先前工作將有效執行結果與 SOP 的事前授權關卡混為一談，缺少獨立簽核紀錄。影響是無法宣稱該次實作依 SOP 完成事前 Expected／RED review；已核定資料語意、原件版本與最終程式行為須以本輪新 gate 與獨立資料驗收再核對。

本輪以 [current-gate-lock.json](current-gate-lock.json) 固定**當前**契約、Expected、mapping、欄位盤點與案例 SHA。鎖定後重新擷取 Observed 並比對；隔離副本補做缺少的 RED→GREEN 時，只標 `remediation_red_green`。即使補救全部通過，歷史缺口仍保留。資料驗收由原件直接建立獨立 oracle，並在隔離庫使用正式 schema／參照快照重播，不寫正式庫。

## 人工審查點

待主線 reviewer 核對：上述缺口分類及影響、鎖定檔案雜湊、補救 RED/Expected 與當前契約一致，並明確記錄是否准許後續 fresh Observed 與資料驗收採此**當前** gate 繼續。審查不會追認過去的事前關卡。

## 本輪 reviewer 結論

`/root` 於 2026-10-08T00:38:28.208212+00:00 核對五個鎖定檔案 SHA 與現檔一致，確認範圍修訂只納入使用者最新共用 SOP 驗收、未增加資料語意。准許此**當前 prospective gate** 用於 fresh Observed 與隔離資料驗收；`historical_sequence_gap` 保留，未追認原實作前 Expected／RED review。任一鎖定檔變動須重新審查。

## 補救執行與待審結論

[補救證據](remediation-evidence.json)在 detached 隔離 worktree，對最終提交版的 22 個案例逐案只替換一個可編譯行為 stub。22 次 build／discovery 均成功、真 assertion RED 各 1 failed／0 skipped；還原實作後各 1 GREEN；132 個原始 log／TRX 已封存。21 案與歷史 RED 案例同名，另 1 案是經正式 schema 證實 `RPT_SEQ IDENTITY(1,1)` 後取代的 table 案。舊 table 測試原 bytes 已由 agent 執行紀錄還原並封存於[原檔](evidence/historical-table-test.cs.txt)，SHA 與歷史 RED 記錄一致；其舊 API、45 個 bulk 欄及手填 `RPT_SEQ` 斷言與核定後 44 欄 bulk 映射不相容，故不能把該原檔聲稱為對最終程式 GREEN。

逐批比對歷史 RED 與最終提交版測試檔 SHA，九批中四批同版、五批曾演進；22/22 補救指**最終核定基準**，不代表歷史各批原檔 bytes 皆未變。原歷史九批 22 個 RED 的完整 log／TRX 另由[既有封存](evidence/behavior-red-logs-trx.tar.gz)保留。補救一律標 `remediation_red_green`，不能追認原實作前 reviewer 時序；`historical_sequence_gap` 永留。新的批次 key 切換缺陷另有[事前 RED→GREEN 及隔離 SQL 重播](key-switch-red-green.json)。第二 reviewer 已核對最終版 22/22 補救、原 table 測試復原與正式 Identity 取代、九批測試檔五批演進及本輪狀態修訂，准許當前 prospective gate 與限定範圍 closeout／scoped commit；不追認歷史事前關卡。
