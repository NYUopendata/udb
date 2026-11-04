# RUN 原子保存與恢復契約 v1（W06b1）

依 D07、D09、AC06、AC15；此邊界接收 W06a 已驗證快照，案件 SQL 來源查詢與執行協調鎖另驗。

- 建 RUN 與全部 RESULT 使用同一交易；相同 RUN_KEY 以交易 application lock 串行化，只有一個 RUN。每把鎖等待最多10秒，逾時回報；寫入前取消以取消結果回報，不自行重試。
- 寫入前重算快照及全部 hash，拒絕偽造／不完整產物。保存完整原文、範圍、設定、規則與來源；不寫 QC、QCT 或 LOG。
- RESULT.LOCAL_CHECK_JSON 為 schemaVersion=1 的物件，含 frozenCase（原始來源與遮蔽後投影）及 lengthCheck。此物件為不可變輸入，後續分類／備註更新不得覆寫。
- 初始 RUN 為 Prepared，分類／備註為 pending，模型結果 NULL、分類及備註陣列空、needs_review=true。已有 RUN 重送只讀，不重設狀態或嘗試紀錄。
- 讀回以保存資料重建快照，檢查版本、案件集合、原文與各層 hash；損壞即拒絕，不從現行部署設定或教師資料修補。設定改變另建 RUN。
- 提交發生例外時回報 CommitOutcomeUnknown 並保留 RUN_KEY；由新連線按 key 查核，不能將例外直接當成未提交。查不到仍須由呼叫者決定下一步，不盲目重送 HTTP。
- SQL 整批插入使用參數化 JSON 與 OPENJSON，不逐案延長交易；只保存本地資料，交易內零 HTTP。空集合亦保存 RUN。
- 隔離驗證涵蓋併發重送、已成功資料不被重置、長 Unicode 原文、缺 QC 的整批回滾、回應收據遺失後按 key 恢復、hash／版本損壞拒絕。讀回 API 不需部署設定檔。

產品 prepare 的查詢／保存原子整合見 [W06b3契約](atomic-prepare.md)；此儲存API本身不重新查來源，不作正式prepare入口。執行器失鎖、HTTP結果未知及網站相容另驗。
