# 已保存嘗試的判讀（W07e）

- 輸入為儲存層讀回的 RUN、Started，以及已保存回應的 artifact 參照。先驗兩份收據的檔案 hash、schema、RUN、attempt、request body hash，再依 RESULT 的 QC 識別取得凍結案件，核對 input hash。
- 依凍結設定重建請求，與收據 body 逐位元比對。分類使用原 choice／predicate 設定與閾值；備註須傳入結果儲存層讀回的同案分類，且選項必須為合法 job。此入口不讀最新部署設定、不自行改寫舊請求。
- 先判讀 HTTP／usage／收據報價，再解析分類或備註。HTTP 失敗／Unknown 不進語意解析；拒答記 Refused，格式或引文錯誤記 InvalidResponse，usage 與可計算費用仍保留。錯誤碼不包含原文或底層解析訊息。
- completion 的耗時、HTTP status、request ID、usage、費用及 response artifact 均由這次收據導出。模型分類保持原結果，K 仍由結果儲存層依原文合併；此入口不直接寫 SQL 或呼叫 HTTP。
- 回傳的 Assessment 是 HTTP／計價決策，Completion 是含語意解析後的終態；Assessment.Status 為空不等於成功。呼叫端須先 Finish，再以該次解析結果與來源參照更新 RESULT。

驗證包含 choice／predicate、兩種拒答、錯誤收據關聯、改動後重新計算 hash 的不符請求、檔案竄改、無效引用及解析失敗保留 usage。隔離 SQL 驗證收據→判讀→Finish→RESULT、重播版本不變與人工資料不變；三筆失敗／重試費用案例改用此入口產生 completion。

尚未完成實際 HTTP 派工、排程、跨程序續跑與 CLI。底層 Finish／Project 仍是儲存介面，可接受呼叫端提供的資料；後續執行器須使用此判讀入口，不得另行組裝矛盾的終態、費用或模型結果。備註輸入的 state 必須來自結果儲存層，本入口不取代其快照／版本驗證。
