# 沿用 SIGNATURE、SIGNATURE_LOG 與 FILE 表達核章組

SIGNATURE 加 REQUIREMENT_REVISION、CURRENT_SUBMISSION_KEY、ROW_VERSION，保存校期目前要求與有效提交指標。SIGNATURE_LOG 加提交識別、當次要求版本、總表摘要、必要檔數、提交時間及IdentityServer操作者，逐次追加完整上傳歷史。FILE 加提交識別與內容摘要，保存組內各附件。提交識別使用 UK；同一要求版本不設唯一限制，容許截止前合法重傳。未新增資料表或外鍵。

舊 SECTION=NULL 列不回填猜測。只有明確 First 且已建立 REQUIREMENT_REVISION 的管理列受校期階段 filtered UK 保護；這不代表舊資料已補正，也不允許另建一筆來掩蓋舊資料歧義。正式升版前須對帳及補正來源校期。跨表組指標、校期與附件存在性仍由同交易驗證，UK不能代替它們。

隔離合成情境：同要求版本提交兩組、指向最新組，刪除目前組必要附件並解除目前指標，原組附件參照及兩組LOG仍保留。第一次fixture沿用同儲存路徑被舊UK_SYS_B_FILE拒絕；改採每次提交獨立位置後通過。實際服務須保證新路徑與舊內容保留，不能原地覆寫。

探針明確執行狀態更新，僅證明schema可表達上述生命週期，不是已有服務自動完成。實體檔案、刪除墓碑、授權、期程、檔數/大小驗證、核章與檢核並行、下載及HTTP均未驗收。刪除命令需整合前輪FILE_LOG墓碑與持久清理，不能照搬探針直接刪FILE。舊選單跨期與歷史下載邊界仍須驗證。固定容器DDL/資料已回滾，現行庫未寫入，WI-06 PARTIAL。

後續將FORM主從、RESULT_LOG、FILE_LOG及本候選組合成單一版本化隔離升版，驗證一起套用與帶資料回退，再接實際HTTP交易；不能只靠分別探針宣稱整合完成。
