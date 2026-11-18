# WI-11-0007 測試開發診斷原始碼

原始來源為未提交工作稿，基底 commit `d5094ecffd58a4ae8249a3245a43c4cc17dbdf56`。

- SHA-256：`f5452a051c9f5b38168c1f981315a017350682c1fcf5ac9a27b32300c993330e`。
- 建置診斷：CS0111；partial 測試類別另一個檔案已存在 `Request(Fixture)`，新增 helper 同名且同參數，造成無法編譯。
- 修正：只將新增 helper 與呼叫點更名為 `BindingRequest`；原始案例與斷言不刪除。
- 這是測試建置問題，不是產品行為 RED。原始檔位於非編譯目錄，供後續特徵分析。
