# Python 成果承接契約（B04／W11）

依 D15、D19、AC13。W11a 固定連案與 report 指紋；尚未接入 manifest 檔案讀取、SQL report／commit 或 CLI，不構成 B04 驗收完成。

凍結 Python `prepared.samples` 以 `qc_key` 識別案件，未保存 `QC.RPT_SEQ`。批次來源另有 `target_table`、`provider`、`batch_id`；operation 來源有 `current_period_key`、`source_row_id`。缺少欄位保持未知，不新增 ROW_MAP／OPERATION 或使用教師鍵推測 QC。

| 條件 | report 判準 |
|---|---|
| QC 鍵無對應／多筆對應 | MissingQc／AmbiguousQc；先檢查整個 QC 鍵集合，不用教師或原文縮小歧義。 |
| 唯一 QC 的教師鍵、年度、學校代碼或雙方已知來源不同 | IdentityMismatch；有舊來源但現況為 NULL 則 UnverifiableSource。 |
| 唯一且同案，去年／今年原文改變，或已非 ACTIVE=Y、CHECK_STATUS=N | Stale，可保留歷史成果，但不得視為現行建議；不改人工狀態。 |
| 同案且上述條件未發生 | Ready，可進入後續檔案及成果驗證。 |
| 不同 case_id 指向同一 QC.RPT_SEQ | 全部 DuplicateTarget，不取第一筆、不覆寫；即使其中一筆身份不符也不得默默承接另一筆。 |
| 重複 case_id／重複候選 RPT_SEQ、無效必要欄位或 hash | 拒絕報告；不得產生可提交的核對指紋。 |

鍵值、原文採精確比較，不 trim 或正規化。未提供的舊來源保持 NULL；已知來源必須核對，不猜舊 NULL 批次。來源快照與候選集合先複製，依 case_id／RPT_SEQ 排序；報告以版本、manifest hash、舊規則 hash、來源 hash、候選 hash 及判定產生 ReportHash。歧義候選的異動也使指紋改變。

report 只列 case_id、QC.RPT_SEQ、狀態與 hash，不輸出教師鍵或原文。Eligible 包含 Ready 與 Stale；Stale 是 Eligible 子集。`Eligible + Exceptions = Total`；Eligible 不是已匯入成功數。commit 必須重讀檔案及 QC，重建 report 並核對 ReportHash，才可進入寫入；本輪尚未實作此提交步驟。

後續仍須驗證 manifest 與每個檔案 hash、Python 結果／規則與原文一致性、缺檔及成本不完整、重送與中斷恢復；僅寫 AI 表，零 HTTP。舊備註完整保留，不套新生成的 75 字限制或裁切；缺用量標 LegacyPython／Incomplete，不補造 ATTEMPT。正式 manifest 未到位時，可用合成包驗實作，但不得宣稱正式承接完成。
