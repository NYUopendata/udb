# 完整分析範圍與完成口徑

status: candidate；依使用者補充，Controller 功能、驗證、Service 實作與 table schema 均納入。排除原指定四個 Qc Controller，範圍不變。

| 層次 | 必須分析 | 目前進度 |
|---|---|---|
| Controller／繼承入口 | 每個 action 的輸入、隱含身分／期別、結果、狀態轉移及 UI 呼叫；區分輔助方法與正式入口 | review/01 已補四個Controller與Master/Detail入口、public輔助方法、共用SysFile矩陣；實際路由可達性未執行 |
| 驗證與授權 | Attribute、ModelState、Before/After hooks、Service.Validation、DB 約束；哪些只有前端做、哪些入口繞過 | 已辨識主要差異，所有路徑負向驗證未執行 |
| Service 實作語意 | WHERE／JOIN、排序、分頁、NULL／空集合、轉換、重複、版本／期別、批次、交易、例外、稽核、外部副作用 | review/01 T01–T14已回填五個Qa Service、共用寫入鏈及核章檔案判斷語意；正式等價與負向測試未執行 |
| Repository／共用骨幹 | CRUD／SaveChanges、交易邊界、實體／LOG、使用者與學校映射、Session／Filter 授權 | 已補RepositoryBase、IPContextFactory、IPContextManager、SysUserService的靜態行為；SessionExpireFilter實作、完整遞移圖與交易實證未完成 |
| Table schema／View | 欄位、型別長度、NULL、鍵／索引／關聯、生成規則、狀態值、View SQL；再對照 SP／trigger／job | schema/ 20個物件，review/04另補SYS_B_FILE_LOG及邏輯映射；simulation/仍為前輪18表＋2View，未測新補物件；正式DB未核對 |
| 業務與遷移驗證 | 保留行為、已確認差異、獨立預期值、資料版本、故障與重試、切換及回退 | 已回填M01–M20；保留E1–E15並補AC01–AC32，含期程／全校下載／禁止代填／Second內部流程／撤回／批次部分成功；前輪18項SQL模擬範圍不變，正式入口仍NOT_RUN |

Service 的「語法分析」重點是實際行為，而非逐行翻譯 C# 或複製實作。每個能力最後要能說明：誰在什麼條件下，以哪些資料執行什麼規則，成功／失敗各改變什麼，如何證明新舊等價或由核定差異解釋。

現有分析仍屬第一輪候選材料；業務確認不等於現況 DB 驗證完成，來源文件完整也不等於遷移可開工。

本輪已進一步形成[分層審查稿](review/README.md)，API依Google AIP整理，已確認規則、技術提案與業務待決分開。文件補齊不改變正式入口驗收NOT_RUN及現行DB未核對狀態。

M15確認第二階段限內部人員檢核、免核章；此為業務來源，不能當作舊入口實證。內部檢核粒度、入口與發布排程依賴另列X08待追查，原四個Qc Controller排除範圍不變。

新增 [UI 與即時進度對照](review/06-ui-and-progress.md)：走查 Qa 進度、表冊清單／建立／檢核與列印畫面，補充獨立 UI 來源清單；涵蓋三色、核章成功才綠、本期兩階段表冊、快速／多選檢核及管理 Close。仍未執行 legacy 網站或新 UI；X09 即時更新量測、K10 內部批次契約待審。
