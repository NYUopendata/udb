# 高教學10-2標準明細契約修訂

使用者於2026-11-04要求修正舊新行為差異。本次僅處理當期高教HE-S22，原件17053列，年114。既有聚合格式及append寫入契約保留，不新增upsert。

- Python依JSON欄位規格輸出既有15欄標準明細；機構數缺欄保留空字串，學制取原第7欄文字，五年制專科班別名改為五專(日)。不得預先彙總或套用舊檢驗dropna排除新學制。
- CLI明示institution-details-v1與HEDB，驗證manifest、來源／產物／config雜湊及canonical逐格。原始23欄差異不得寫入CLI。
- ApplyBusinessRules按年、校碼、系碼、系名、學制與行業彙總機構數及八項人次；機構數依Legacy缺值解析為0，不推測名稱／統編唯一機構數。每筆原列保留至群對照。
- 當期數值TryParse失敗補0並警告，負值依Legacy保留並警告；聚合超出SQL int拒絕。既有strict格式規則不變。文字NULL轉空後識別欄仍須符合原有必要規則。
- 每個群輸出1主8子，既有Id規則及ShapeTarget系名NFKC處理保持；字形差異由root獨立核對。SQL兩表同交易append，完整重匯應由unique拒絕且完整回滾，不更新既存資料。
- 診斷預設輸出canonical完整原列與欄位／原值／替代值／原因；無診斷不建空檔，後續失敗保留已有診斷。root以本批adaptation ledger回復最初XLSX23欄及原列號；不得冒稱canonical就是原始檔。
- Legacy呼叫FrmStudentInternshipInstitution→CreateCommand→Count.TryParse→BatchInsert，未呼叫Count.Validate；不存在機構去重計數。舊Pythonstudent21僅八欄合計檢驗，不提供機構數推導。

Expected Graph（fill前鎖定）：Command→request profile；ReadSource→manifest及標準列驗證；Validate→標準headers；ApplyBusinessRules→數值政策／參照／原列群聚合；ShapeTarget→主子模型；PrepareWrite→indices/audit；Commit→既有atomic兩表append；SeedPipeline完成或失敗→診斷匯出。來源格式語意與欄位別名留Python mapping。

驗收：有效RED覆蓋缺機構數補0、同鍵明細聚合、負值保留；既有strict拒絕作控制。root以實際原件獨立oracle逐格核對輸出及SQL，保留既存資料測真失敗rollback/retry與重匯拒絕；正式匯入及ReportVerification由root執行。未宣稱機構數0代表真實沒有機構。
