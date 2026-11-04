# 案件結果彙整契約 v1（W06d）

- RESULT彙整以完整projection快照重送；包含原始分類、已取得的逐選項備註及各job的attempt／response收據來源。MODEL_RESULT_JSON保存版本1 projection，FINAL_CODES_JSON及OPTION_REMARKS_JSON由Domain計算，不接收任意SQL欄位值。
- 分類以凍結今年原文重算K，保留D+K與錯誤／拒答+K；不允許把已合併K的結果再當模型輸入。備註只接受最終分類選項，依凍結去識別輸入驗引文及當前AI備註規則；single多分類不派備註且呈需複核。
- 每個已取得的分類／備註均須對應已保存的同RUN、同RESULT、同stage/option attempt及可驗response收據。ok對應Succeeded、refusal對應Refused、error對應RetryableFailure/FatalFailure/InvalidResponse；Started/Unknown/ArtifactPending不能當已解析結果。
- 整份相同projection重送不寫入、rowversion不變；有變更必須符合預期rowversion。已成功job的結果與來源不可覆寫或移除，已存在的失敗job不可因快照不完整而消失。
- 所有寫入沿原lease session，鎖順序RUN→RESULT→ATTEMPT。檔案查核不放交易內；不改原文、LOCAL_CHECK、QCT或QC狀態；提交不明依RESULT_ID與projection對帳，不重送HTTP。
- 本邊界驗證projection形狀、Domain衍生結果、來源綁定與儲存，不證明分類／備註與原始API封包等價；W07必須以固定Python封包回放驗證解析器，執行器僅能提交該解析器產物。

- 讀回同時核對LOCAL_CHECK版本／字數、原文與逐案hash，以及RUN_KEY對應的scope／input／rules／settings hash；發現不一致只拒絕，不自動修補或改寫凍結資料。

## W06f 容量回歸修正

AI備註保存於nvarchar(max) JSON；200個非BMP碼點（400個UTF-16單位）須完整寫入、讀回及重播，不截斷。201碼點仍拒絕且RESULT不變。人工nvarchar(200)容量驗證僅適用人工寫入邊界，不得套到AI projection；AI儲存不改QCT或QC人工狀態。本修正沿用W02契約，修正W06d誤用人工容量檢查。

## W07a 使用者變更

新AI成功備註改為75碼點內且禁止表情符號；前節W06f記錄的是變更前的200碼點契約。現行SQL驗收以75個非BMP漢字完整保存、76字／200字／表情符號拒絕且RESULT不變為準。人工容量檢查不變，原W06f歷史證據保留。
