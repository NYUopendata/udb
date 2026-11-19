# WI-06-0003：legacy 表與現行候選模型的結構差距

使用者指定：「跟現在legacy表的結構差多少，我希望是沿用舊表，然後增加新表增強完善」。本輪據此重新審查持久化方向；**現有 `VerificationMigration` 的 25 張新表僅是隔離 API 原型，不是已核准的正式實體資料模型**。本輪不修改現行資料庫、不將舊資料寫入容器，也不宣稱新模型已可切換。

## 可核對的結構事實

- 現行來源的 [唯讀 snapshot](../../read-only/snapshot.json) 擷取於 2026-11-17，涵蓋此模組相關的 29 張 legacy 表、2 個 View；欄位、PK 與 28 個非 PK unique constraint 已核對。這是有時間點的 metadata，不代表今日未再變動。
- 隔離候選的 [`schema-inventory.json`](schema-inventory.json) 由 18 份 migration 與容器唯讀 catalog 對帳：25 張 `verification` 表、版本紀錄 v1～v18 一致。與上述 29 張 legacy 表的**同名表交集為 0**；`legacy-vs-candidate.json` 保留逐表欄位、鍵與來源指紋。
- `erd-maintain` 僅掃描 `IP_Web.Domain.ReportVerification`、`IP_Web.Service.ReportVerification`，未掃四個排除的 Qc Controller；[原始掃描](legacy-table-scan.json) 包含 SQL 別名誤判，因此僅以實際 catalog 中的表名做結構結論。既有 [schema 清冊](../../schema/inventory.md) 與 controller／service 分析補足引用，未據此判整庫 UNUSED。
- 四張核心 legacy 表的欄數：FORM 12、RESULT 11、SIGNATURE 13、NOTIFY 13；另有四張對應 LOG。舊 PK 為各表 `RPT_SEQ`，應用鍵及 unique constraint 另列於 `legacy-vs-candidate.json`。新模型改採 period／school／report 等組合鍵、rowversion 與 UTC；舊 `*_SERIAL_KEY`／文字 `TRX_DATE` 不能直接當新版號／UTC。

| 現有 legacy 主表 | 可沿用的責任 | 必須由擴充欄位或新表補足的事實 | 現有新模型的重疊 |
| --- | --- | --- | --- |
| `QA_OPENDATA_STAT_AUDIT_FORM` | 期別、階段、表冊設定及舊鍵 | 明確期程、穩定設定版本、同校適用集合與管理 Close 稽核；舊 UK 含 `CHECK_STATUS`，不保證同一期／階段／表冊只有一項有效設定 | `ReportConfig` 有重複主資料責任，應先評估改為舊表＋延伸紀錄；`VerificationStage` 可承接期程 |
| `QA_OPENDATA_STAT_AUDIT_RESULT` | 實際回報／問題碼／備註與舊結果鍵 | 有效檢核狀態、資料版本、撤回與不可變歷史、同校完成歸屬；舊表無直接期別，`UNIVERSITY_KEY` 可空，舊 UK 亦不按校期表冊唯一 | `ReportCheck`／`CheckResponseHistory` 的狀態與版本責任需重設與舊結果列的關聯，不能直接以結果列數算完成 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE` | 校期核章主紀錄、舊鍵及目前投影 | 多次上傳歷史、要求版本、有效檔案組、單檔實體刪除後的失效與摘要；舊 `HAVE_FILE` 不能單獨證明完成 | `SchoolSignatureEvidence`／`SignatureSubmission` 等應作版本與歷史延伸，舊表與延伸表需同交易對帳 |
| `QA_OPENDATA_STAT_AUDIT_NOTIFY` | 校期催辦彙總與舊鍵 | 收件／內容快照、逐次派送狀態及未知結果；`NOTIFY_COUNT` 不等於寄送成功數 | `ReminderRequest`／`ReminderAttempt` 可作派送帳本，不重複冒稱舊次數為成功 |
| `SYS_B_FILE` | 共用檔案 metadata 與舊 `DATA_KEY` 關聯 | checksum、核章組／要求版本、刪除紀錄及內容不可再讀；`DATA_KEY` 也可能指其他主檔 | 新附件紀錄應精確連結舊檔案鍵；不能把整個共用檔案庫搬到新模組 |
| `SYS_B_PERIOD`、`SBRD_UNIVERSITY_MTL` | 期別與學校主檔識別 | 期別作業時段、當期完整學校母體與來源版本 | 新期程／名單快照保留必要歷史，避免複製主檔 |
| 四張對應 `*_LOG` | 舊操作追溯 | 當次 actor、版本與原子交易證據；舊 LOG 不保證覆蓋每個新操作 | 新稽核帳本須與舊表更新同交易，不能以舊 LOG 存在推定新操作已提交 |

這不是「只需少量欄位調整」：舊表能承接主資料與相容查詢，但缺少已確認需求的版本、來源異動、重新檢核、核章替換、逐筆批次、解鎖及派送結果。因此建議**舊表作主資料，新增側表承擔不可變歷史與新規則**；哪些候選表合併、保留或移除，須以逐操作交易設計驗證後決定，不能把原 25 張全部照搬，也不能為了減表數犧牲已核定能力。

## 資料與相容性邊界

2026-11-17 唯讀基線顯示：有效 RESULT 有 2,208 筆 `UNIVERSITY_KEY` 為 NULL、10 筆找不到對應 FORM、9 筆核章聲稱有檔卻找不到 metadata；這些是來源資料對照風險，**資料修正另由資料單位重新提供，不由遷移程式猜補**。舊 UK 允許的資料形狀與新業務唯一性不同；新寫入可由側表及交易約束保護，舊資料需明確標成未映射／待對帳，不能靜默宣告完成。

正式資料庫目前只讀；本輪只有既有 snapshot 與隔離容器唯讀 catalog。後續先在**另一個可寫的容器測試庫**複製舊表結構與已取得的 unique constraint，再加最小側表，以合成學校／表冊驗證同交易寫入、重送、跨校拒絕、截止、撤回及核章失效。不能寫入 `VerificationLegacyReference`／`VerificationLegacyCatalog` 的唯讀對照庫，也不能在正式資料庫套用 DDL。正式切換位置、既有舊站是否同時寫入及歷史資料映射須另有放行證據。

## 後續設計門檻

1. 為每個 API 命令列出舊表列、側表列、舊鍵與新資源名的雙向映射及同一交易邊界；分清主資料、當前狀態、歷史與稽核權威。
2. 先重做 FORM／RESULT／SIGNATURE／NOTIFY／FILE 的寫入契約與 schema，不以目前 25 表原型作正式目標；保留既有 API 層已確認的業務規則與安全判準。
3. 對舊站可能持續寫入的期間建立單一權威與衝突／對帳方案；若無法保證，該期間不得把新 API 的側表狀態當作完整現況。
4. 以容器中舊表＋側表執行代表情境與故障回復；再取得 DBA／資料負責單位對 schema、索引、來源異常及切換回退的獨立複核。WI-06 及依賴它的正式驗收維持 PARTIAL。

本輪未改 M01～M20、BR、AC 或四個 Qc Controller 排除範圍；沒有把舊程式的不良做法當成新規則。
