# 行政1104資料修正與既有錯誤報表輸出

2026-11-05，依本次使用者指示先處理已執行一次的資料；通用CLI審查、續跑與日後人工功能暫停，不以此次修正宣稱完成。

## 本次核定規則

- 原始16,720案依分類拆為16,724項AI成果；各項保存ERROR_COLUMN、ERROR_ID、COMMENT、NEEDS_REVIEW。失敗備註保留NULL及AI原始複審建議，不把HTTP錯誤當作業務備註。
- AI_RESULT移除LOCAL_CHECK_JSON、MODEL_RESULT_JSON、FINAL_CODES_JSON、OPTION_REMARKS_JSON。原始完整快照保存於私人檔案，RUN新增RESULT_ARTIFACT_PATH與RESULT_ARTIFACT_SHA256供追溯。
- 不改寫AI原始分類來迎合人工。243案人工Excel承接是已完成的應急複審，本次整案採人工；其中118案同碼、125案改碼，均不得混入原AI判定。
- QCT及LOG的本批243筆新增REVIEW_COMPLETED=1；分類、備註、原異動人員及時間保留。其餘16,477案經使用者確認已複審且接受AI；以RUN.HUMAN_REVIEW_COMPLETED記錄本批完成，不補造人工修正列。
- 選取最後已結束的Completed或Partial批次。本批原RUN保留Partial；原本未記錄的FINISHED_AT採既有actions.importedAt，代表歷史成果承接完成時間，不冒稱模型呼叫完成時間。
- QC_TEACHER_EXPERTISE維持不變。ATTEMPT仍為0筆，不補造歷史呼叫；既有外鍵與RESULT_ID保留，額外4項取得新識別碼。人工的AI_RESULT_ID保留原案件來源追溯，並非人工改碼後的逐項配對鍵。

## 輸出

`QC_EXPERTISE_EFFECTIVE_RESULT`提供整合結果、來源及複審旗標。錯誤報表沿用`export-errors`及原欄序；排除A後共976項，AI 733、人工243。

存在此view時，專長報表使用`ExpertiseEffectiveErrorList.sql`；未安裝此修正的資料庫仍走原查詢。新查詢以QC_RPT_SEQ連案，支援正常與WRONG教師來源；檢核人員採LEFT JOIN，SYSTEM沒有使用者帳號也能輸出。

查詢先將整合成果存入連線內暫存表並建立案件索引，再依批次row map、來源、學年、學期及版本連結實體教師資料。直接將排名view展開至共用scope CTE曾造成逾時；此調整後兩來源完整export-errors皆成功。

驗證結果：

| 來源 | 所有報表檔案數 | 專長錯誤項數 | AI | 人工 |
|---|---:|---:|---:|---:|
| 高教 | 75 | 588 | 431 | 157 |
| 技專 | 76 | 388 | 302 | 86 |

兩來源彙總及分校的專長分類／備註逐筆一致，151個檔案雜湊全部核對通過，12項WRONG教師來源皆有教師資訊。更正：原555項是AI歷史複審建議，不是人工待辦。本批已全部複審，整合view的NEEDS_REVIEW=0、REVIEW_COMPLETED=1；AI_NEEDS_REVIEW另保留原始建議。既有報表欄序不增加旗標欄位，旗標可由view直接查詢。

Python資料轉換測試5項、.NET單元測試1423項通過；Release publish成功。輸出位於私有修正目錄下的HEDB與TVEDB，彙總檔分別為hedb_total.xlsx、tvedb_total.xlsx，另附分校與內部報表。本次使用該目錄的修正版CLI產出，未切換已安裝的current版本。

## 執行與限制

- 修正程式：`tools/expertise-result-repair/repair.py`，預設交易演練後回滾，明示`--apply`才提交。限本批16720案、243筆已驗證人工收據及空ATTEMPT；來源變更即停止。
- 提交前驗證完整逐項分類／備註／旗標、243案人工優先及QC不變；提交後以新連線複查欄位、筆數及外鍵。
- RUN的SCHEMA_VERSION改為2，舊v1審查讀取會拒絕。**不得對此庫執行舊v1 prepare/run/import-python或重跑06-expertise-review.sql**；通用儲存契約、續跑及三表搭配的程式升級仍依使用者指示擱置。
- 私有備份、交易演練及提交收據位於`/home/cys/.local/share/udb/ulist/expertise-ai/exports/20261105-corrected`，不納入Git。原快照SHA256：`6605e693848d99794e47b48ab67df57baa71b417a503905b125be4e9241d1a07`。
- 此處的人工整案優先是本批明確決策，不取代先前討論的未來逐項、逐欄人工功能規格。

## 人工完成狀態更正

使用者確認本批全數完成複審，人工空欄代表接受AI結果。RUN新增HUMAN_REVIEW_COMPLETED（預設0）與HUMAN_REVIEW_CONFIRMED_AT；僅本批RUN標示完成，確認時間是本次聲明記錄時間，不追溯虛造原審查時間。RESULT.NEEDS_REVIEW不改寫。243案採人工、16477案接受AI，待複審0；歷史備註失敗不再列為人工待辦。976項錯誤報表內容及既有Excel不變，無須重匯出。新批次不得因未填人工欄位就自動視為完成。
