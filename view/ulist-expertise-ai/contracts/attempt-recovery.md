# 持鎖者更換後的收據對帳（W06h）

- 由有效 lease 讀取既有 ATTEMPT、請求收據及目前 RESULT。核對 RUN、案件、凍結請求、attempt 與 request hash；同 owner 的 Started 仍視為執行中，不得對帳改判。恢復入口沒有 transport 相依，不新增 HTTP 或 ATTEMPT。
- 已登錄 response artifact 必須使用原參照與 hash，缺檔／不符即回報，不重新計算 hash 取代證據。只有未登錄回應時，才查找 W06g 固定路徑；查找只將檔案／目錄不存在視為缺失，權限、路徑與其他 I/O 錯誤保留為錯誤。
- 找到未登錄回應時，觀測其 hash，再由既有判讀入口驗收據 canonical 格式、RUN／attempt／request 關聯及模型內容。首次觀測的 hash 不證明檔案從未遭變動；仍依賴明示受控 artifact 目錄，不宣稱具外部簽章或供應商證明。
- 無回應證據的新 owner Started 記 Unknown；原 Unknown／ArtifactPending 保留，回傳 EvidenceRequired。已登錄但缺檔不降級、不猜費用。未完成發布的暫存檔不會被當成回應。
- 有證據則先 Finish，再恢復分類／備註彙整。第一個中斷原因及 FinishedAt 保留；其他已知 metadata、usage、費用仍由儲存層檢查衝突。終態不改寫、成功結果不覆蓋；完全相同重播不改 rowversion。
- 已保存的 HTTP Unknown 仍為 Unknown；429 的重試期限依原 CompletedAt／Retry-After 計算，恢復不等待、不重送。備註使用儲存層已確認的同案分類；分類尚未恢復時不得猜備註 job。

驗證：3 項 artifact 查找測試、13 項初始 SQL 恢復案例先 RED；另驗備註及兩種 HTTP 恢復結果。SQL 使用新 lease／連線及真實檔案，涵蓋缺彙整、缺檔、hash 不符、錯誤請求關聯、拒答、終態衝突與重播。

尚未交付 RUN 排程／狀態、跨程序 CLI 中斷演練、有限重試與正式設定。此邊界證明新 owner 的恢復服務，不能代替 AC15 全流程驗收。缺原始回應的 ArtifactPending 仍須補證據或回報，不能自動重新付費呼叫。
