# WI-14：Second 歷史資料的唯讀彙總與 X08 邊界

資料來源為指定現行 `IP_114_PRODUCTION` 的[固定彙總查詢](second-stage-profile.py)；[擷取結果](second-stage-profile.json)記錄資料庫識別、UTC 時間、7 次 SELECT 的 SQL 雜湊與結果。7 次查詢均成功；現行資料寫入 0、個人明細輸出 0。此擷取跨歷史期別，各查詢並非同一交易快照。

| 指標 | 唯讀結果 | 可支持的判斷 |
|---|---:|---|
| ACTIVE=Y 且 SECTION=Second 的表冊設定 | 321 筆，跨 13 期、61 種表冊 | 這是歷史設定數，未指定當期有效任務。 |
| 上述設定的 CHECK_STATUS | Processing 33、Finished 288 | 舊狀態值不是新內部任務完成狀態。 |
| `QA_OPENDATA_STAT_AUDIT_FORM_VIEW` 的 Second 使用者展開 | 4,569 列，對應 33 個表冊鍵、168 個使用者鍵 | View 限 Processing 並按舊 operator／群組／使用者鏈展開；個人可見列不能當任務母體。 |
| View 同一表冊鍵＋使用者鍵重複 | 0 群／0 多餘列 | 僅說明本次 View 輸出此組合未重複，不證明指派為作業小組或任務粒度。 |
| 與 active Second 設定相連的 active 結果 | 160 列，涉及 1 個表冊鍵、160 個不同操作者鍵 | 結果列與設定列不是一對一；操作者數不等於已核定任務數。 |
| 沒有 active 結果的 Second 設定 | 320 筆 | 不把跨期歷史設定一律判為「當期未完成」。 |
| 同一 Second 表冊鍵有多名結果操作者 | 1 組 | 寫入者與任務歸屬須分離；不能任取一人作完成者。 |

舊 [表冊 View](../../../../Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md) 的篩選為 ACTIVE、Processing、DataIdentifier operator，並展開群組使用者；`QaOpenDataStatFormController.Initial` 對學校加 First 限制，非學校分支按使用者鍵列出可見表冊。`QaOpenDataStatFormAuditService.GetProcessingAuditForm` 再以使用者鍵配對舊結果。這些靜態路徑與上述分布彼此一致，但沒有證明誰屬作業小組、誰可操作哪筆 Second 任務，也沒有證明可操作期程、資料版本或發布交接。

因此 X08 仍需內部檢核／發布維護方提供：指定期別的有效任務清單與唯一識別規則、任務對表冊／資料版本的關聯、作業小組成員與逐任務指派來源、可操作期程及完成後交付發布的版本與接收者。取得前，WI-14 的純進度投影只能以合成完整快照驗證；不得把 321 筆表冊、4,569 個可見列或 160 筆結果任一個當新 API 分母，也不得開啟正式 Second 寫入與發布入口。K10 的內部多選結果／重試契約仍獨立待審。
