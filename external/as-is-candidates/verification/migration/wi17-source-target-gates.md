# WI-17 來源與目標對照門檻（隔離搬移前）

本表把已取得的唯讀 schema 與去識別化統計，對照新服務隔離 schema 的必要資訊。這是演練輸入的判準，不是已核定的歷史映射，也沒有從正式庫匯出明細或附件。現行資料庫僅准唯讀；所有目標寫入限明確核對的隔離容器。

| 舊來源與鍵 | 可觀察欄位及候選新概念 | 缺口／隔離判準 |
|---|---|---|
| `QA_OPENDATA_STAT_AUDIT_FORM.RPT_SEQ`；應用鍵為 `QA_OPENDATA_STAT_KEY`＋`QA_OPENDATA_STAT_SERIAL_KEY` | `PERIOD_KEY`、`SECTION`、`FORM_KEY`、`CHECK_STATUS` 可協助建立 `VerificationStage`／`ReportConfig` 的來源對照 | 同期、階段、表冊有 2 組重複；`CHECK_STATUS=Finished` 是舊作業設定狀態，不能直接生成校方完成。若來源鍵無法唯一連到期別與階段，隔離而不任選一筆。 |
| `QA_OPENDATA_STAT_AUDIT_RESULT.RPT_SEQ`；舊 UK 為 `AUDIT_RESULT_KEY`＋`AUDIT_RESULT_SERIAL_KEY`＋`QA_OPENDATA_STAT_KEY`＋`ERROR_ID` | `UNIVERSITY_KEY`、`COMMENT`、`TRX_USER_KEY`、`TRX_DATE` 是 `ReportCheck`／`CheckResponseHistory` 的候選來源事實 | 本表沒有 `PERIOD_KEY`；須由已核定的 FORM 關聯取得期別及階段。NULL 或找不到學校、找不到 FORM、重複結果、文字時間或停用操作者，都不能自行補值、選最新一筆當目前完成，或生成假的 IdentityServer subject。原 `RPT_SEQ` 與原欄位需在來源 manifest 保留。 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE.RPT_SEQ`；舊應用鍵為 `AUDIT_SIGNATURE_KEY`＋`AUDIT_SIGNATURE_SERIAL_KEY` | `PERIOD_KEY`、`UNIVERSITY_KEY`、`SECTION`、`HAVE_FILE` 與原操作者是 `SchoolSignatureEvidence` 的候選來源 | 929 筆 `SECTION` 為 NULL；不推斷為 First。`HAVE_FILE=Y` 不證明目前要求版本、完整核章組或 bytes 存在；不得直接寫成目前有效 `SignatureSubmission`，更不得更新校級綠燈。 |
| `SYS_B_FILE.RPT_SEQ`；應用鍵為 `FILE_KEY`＋`FILE_SERIAL_KEY` | `DATA_KEY`、`FILE_ID`、`FILE_NAME`、`FILE_PATH`、`FILE_SIZE` 是附件 manifest 候選 metadata | 需以舊上傳服務的精確關聯證據連到簽章記錄，再由授權附件樣本驗證實體檔、長度、SHA-256、組別與刪除歷史。9 筆 `HAVE_FILE=Y` 卻無 metadata，不等同實體檔遺失。路徑不可直接當新服務存取路徑。 |
| 四類來源的 `*_LOG` | 可供舊操作時間、先後及修改追溯 | 文字 `TRX_DATE` 不是已知 UTC，也不能把 LOG 自動轉成新 `AuditEvent` 的有效 actor／requestId；須保留來源序列、狀態及原始值，待 Q08 核定歷史留存和歧義處理。 |

## 來源規模與資料風險

[現行唯讀快照](../read-only/README.md)記錄 FORM 886 筆、RESULT 69,230 筆、SIGNATURE 1,251 筆；RESULT 學校＋表冊重複 893 組、多出 2,423 筆，NULL 學校鍵 2,208 筆，找不到 FORM 10 筆，找不到學校 2,218 筆。這些群組可能重疊，不能把數量相加當待修正總數。統計不是交易一致的全庫快照，不作增量水位或正式搬移筆數。

## 演練輸入與逐列對帳條件

1. 取得經授權、去識別化且**來源版本固定**的 FORM、RESULT、SIGNATURE、LOG 與附件 manifest；標明擷取時間、來源版本、原 PK／應用鍵、去識別化方法及每列原始值雜湊。沒有附件 bytes 的列只能記 `METADATA_ONLY`，不能產生有效提交。
2. 在目標寫入前先列 `MAPPABLE`／`AMBIGUOUS`／`MISSING_REFERENCE`／`FILE_UNVERIFIED` 等隔離原因。分類只表示機械事實；Q08 未核定前，重複、NULL SECTION、缺校或缺期別均不得選定有效結果。隔離清單須保留原來源鍵與原因，供資料負責人簽認。
3. 對每一筆擬搬移資料，先核對來源鍵、期別／階段／學校／表冊歸屬、原狀態、備註、原操作者、資料版本、歷史序號與附件 SHA-256。目標端保存可追溯來源鍵；總筆數與加總僅作輔助，不能替代逐列逐欄與 checksum。
4. 首輪與次輪增量分別記錄輸入 manifest、目標 checkpoint、成功／隔離／失敗鍵、逐列差異與回退結果。第二輪需證明原成功鍵不重複生成目前有效結果或附件，來源更新不使既有校期歸屬漂移。任何不能解釋的差異停止演練並保留原始證據，只回復隔離目標。

新 schema 的 `CheckResponseHistory` 要求可信 `ActorSubject`、`DataRevision`、`ResponseRevision`；`SignatureSubmission` 要求 `AttemptId`、`RequirementRevision`、`SummaryEtag`、`ManifestHash` 與已確認附件。舊表沒有足夠欄位直接生成這些值，因此搬移工具不得把未知欄位設預設值來滿足約束。應由 Q08 與資料負責人核定歷史保留及隔離模式，再決定是否需要獨立的匯入來源結構；不能用原生成功提交表偽裝舊證據。

## 仍缺的入口

- Q08：重複結果、舊碼、缺校／缺期別、NULL SECTION、停用操作者及歷史保留的具體處置。
- X01：正式來源部署版本與可重現快照／增量界線、去識別化樣本及附件 bytes 授權；現有 schema 一致性不證明部署版本一致。
- 附件實體、內容雜湊、資料負責人簽認及回退窗口尚無證據。此文件不宣稱 WI-17-A01/A02、AC10/13/14 或 E3/E4/E10 通過。
