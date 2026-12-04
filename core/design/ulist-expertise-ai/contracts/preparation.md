# 準備與部署設定契約 v1（W06a）

依D01、D02、D06、D07與AC02、AC06、AC10、AC16。此邊界提供純準備邏輯與設定載入，SQL讀取及真正CLI接線另驗。

- 操作者不指定分類／備註方法及模型。部署檔為程式目錄下 `config/expertise-review.json`；可由 `ULIST_REVIEW_SETTINGS_FILE` 明示替代位置。缺檔、空值、未知／重複欄位或不支援版本拒絕，不讀模型fallback、不寫DB或呼叫API。
- 設定schemaVersion=1；decision含method、model及predicate才使用的threshold；remarks含method、model。model必須明確且非空、無前後空白、控制字元或範例placeholder。choice不能帶threshold；predicate須大於0.5且不超過1，不能配single。方法版本與字數規則版本參與簽章。
- 執行設定execution含timeoutSeconds（1..600）、maxAttempts（1..10）、responsesWorkers（1..32）；缺省分別45、3、8。這些設定亦凍結保存，後續允許調整時須留下作業紀錄，不改原方法／模型。
- 設定檔不放密鑰。解析錯誤只回穩定錯誤碼，不回顯檔案原文或模型值。
- prepare驗年度>0、section為first/second/third、來源HEDB/TVEDB/all、至少一個明確批次及expected-count>=0。批次去重排序；SQL讀取須先驗每個批次存在及年度／section／來源符合，再回傳完整候選集合，不能先過濾掉不合法案件而偽造正確筆數。
- 候選案件QC.RPT_SEQ唯一、period唯一且非空；每案匹配年度／section／來源／批次，ACTIVE=Y、CHECK_STATUS=N，DATA_SOURCE只接受SYS_B_TEACHER或SYS_B_TEACHER_WRONG。筆數精確一致才建立快照；零案可建立空集合快照，但SQL仍須驗期間與批次存在。
- 快照保留完整原文及來源供本地追溯；API投影只有遮蔽後去年／今年專長。姓名、教師來源識別與校名按凍結Python順序遮蔽，protocolVersion=2再遮蔽教師鍵；人工答案不進輸入模型。
- 規則包schemaVersion=1，包含非空context、options及standards；A與REVIEW定義必須存在，每個選項有名稱與規則。不修改準則、不猜未知類別；K保留供本地與備註使用，Decision送出時移除。
- 正規化JSON以ordinal欄名排序、UTF-8保存，SHA256包含原文／來源集合、規則、實際設定及協定版本。同內容不同輸入排列得到同RUN_KEY；任一原文、規則、模型或方法改變產生新RUN_KEY。時間與輸出路徑不參與語意識別。
- prepare產物對外不可變；續跑讀已保存的設定／規則快照，不重新載入部署檔。原文hash與API輸入hash分開，不能拿遮蔽後內容冒充原始案件指紋。

W07b：protocolVersion現行預設2，包含75字純文字指令與教師鍵遮蔽；正式prepare拒絕舊協定1。舊版本1設定及快照可原樣重建／讀回，既有RUN_KEY不改；新請求不以舊協定送出。此為既有內部版本欄位遞增，不新增使用者參數。
