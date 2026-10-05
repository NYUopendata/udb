# 校3 數值顯示契約修訂

契約 0.2.0 已由 root 依本輪離線範圍授權核定並鎖定。原 0.1.0 契約與 Expected 保留在 evidence/numeric-amendment。架構節點、邊與 stage boundaries 不變。

原件高教 J1356 XML 為 `154.19999999999999`，Legacy NPOI 2.7.0 / zh-TW General 顯示並 decimal.Parse 得 `154.2`。原 openpyxl facts 見到的是轉為 Python float 後的值，未揭露 XML 尾數；保留原觀測並補充 XML 證據。

ReadSource 對 numeric cell 先以 double/G15 解讀 Excel 儲存值，只接受有限值、絕對值小於 100000000，且轉 decimal 後最多兩位小數。其餘以 `UnsupportedNumericPrecision` 拒絕；未核格式仍拒絕。文字型學分維持原 zh-TW decimal 規則，Rules 不捨入，SQL numeric(10,2) 自行轉換。

兩份指定原件共 65,947 個 numeric cells 與 NPOI display 全數逐格相同。邊界樣例的 `.01` / `0.01` 為 decimal 等價；來源文字/代碼的逐格比對無差異。本修訂只主張指定來源等價，並不主張通用 NPOI formatter 等價：高精度 `123.45678901234567` 已知不同而在支援範圍外。

SQL 實際 CAST 核對 `1.125 → 1.13`、`-1.125 → -1.13`、`1.115 → 1.12`、`-1.115 → -1.12`，獨立 oracle 採 ROUND_HALF_UP。JSON reader 使用 Decimal 解析數字，避免 JSON float 降精度。既有失敗 JSON 與只有 sentinel 的 DB 保留，禁止 reset。
