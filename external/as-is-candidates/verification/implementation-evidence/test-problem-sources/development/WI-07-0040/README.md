# WI-07-0040：測試來源時間與資料庫時鐘不一致

本輪新增 SQL 測試首次合併執行時，未簽章情境出現 `SourceExpired`，原因是測試用 `DateTimeOffset.UtcNow` 建立來源觀測時間，偶爾會比 SQL Server 的 `SYSUTCDATETIME()` 稍晚。已簽章情境另曾因異動未提交、仍讀取新表而得到空值；這項表象與同一來源時間問題相容，但當次失敗沒有保存足夠證據證明唯一原因。原始失敗輸出曾被後續同名測試日誌覆寫，不能假稱有原始 log。

保留當時兩個完整新增測試檔的重建快照，原始新增檔尚未提交，因此沒有前輪 Git SHA：

- `InitialSchoolAssignmentSqlTests.ApplicabilityChange.before-clock-fix.cs.txt`：SHA-256 `e67fe3e66b8f42858d193cd8a1574e9b75d1c06894047cac2f187d4747e2d106`
- `PreUploadCheckCommandTests.ApplicabilityChange.before-clock-fix.cs.txt`：SHA-256 `2bd21771e382bd3d70eabe7130bd8b9ff79398e84857194c0bb8b0af75da819e`

修正後由隔離 SQL 的時鐘取得觀測時間，扣除一秒作為已發生的合成來源快照，再執行交易。這是測試資料時間來源修正；產品的來源時效檢查仍維持由應用服務與交易內資料庫時間共同驗證。此處保留原始錯誤案例供後續分析，不把一次綠燈當作消除正式來源時鐘偏差的證據。
