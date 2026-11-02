# 研4數值來源差異與1.1.0核准修訂

> 使用者已核准 numeric-only legacy 轉換，並再次確認後續保留 decimal。以下待核准文字為決策前紀錄；現行機器契約為 contract-1.1.0.yaml。

## 已確認事實

2026-10-04，隔離建库成功：`udb-acceptance-research4-20261004`、`127.0.0.1:14349`、`IPWEB_RESEARCH4_20261004`。實際 schema gate 已通過 16 欄型別／順序／長度／nullability、numeric(20,2)、IDENTITY(101,3)、文字 collation 及 90 所模擬學校對照。正式 schema／reference 仍未驗證。

兩份 Excel 經共用 normalizer 成功產物；原檔 hash 不變。獨立 oracle 使用 openpyxl 讀原始數值時，高教檔工作表2的 F14、F284 得到 `1.09`，但原始 XML（xl/worksheets/sheet1.xml）字面值都是 `1.0900000000000001`；共用 normalizer 原樣保存 XML 值並寫成 inline string。共 315 列、5040 格中兩格不同；技專 185 列、2960 格無差異。

舊 FrmSirdIntellectualProperty.cs 使用 NPOI XSSFCell.ToString()，不是原始 XML 文字；專案引用 NPOI 2.7.0。尚未重現該版本在 .NET Framework 的實際 ToString 結果，不將 openpyxl 輸出直接宣稱為 legacy 等價證據。

### NPOI 精確版本原始碼補證

NuGet `NPOI/2.7.0` 套件內 nuspec 的 repository commit 為 `0085758d9e13b068a30f9c37d1ad496122edfcaf`（GitHub tag 名為 `2.7.0-rc1`，以正式套件記載的 commit 為準）。該 commit 的 [XSSFCell.cs](https://github.com/nissl-lab/npoi/blob/0085758d9e13b068a30f9c37d1ad496122edfcaf/ooxml/XSSF/UserModel/XSSFCell.cs#L1065) 在 numeric ToString 路徑使用 NumericCellValue.ToString；NumericCellValue 先透過 invariant culture 解析為 Double（同檔 L303–320）。舊表冊呼叫的是這條路徑，並非 GetRawValue。

唯讀數值補驗：`1.0900000000000001` 與 `1.09` 解析為 binary64 後完全相同，hex 均為 `0x1.170a3d70a3d71p+0`，15位有效數字表示為 `1.09`。這支持原始 XML 尾數是浮點序列化差異；仍不等於已在 Windows .NET Framework 上執行完整舊匯入程式。

因此新版直接將 XML 字面當 decimal，與已確認的 legacy double 取值路徑不同。修正方向仍需設計核准；不得在正規化已將 numeric／string 統一轉為文字後，對所有文字做 double 轉換。須保留原始 numeric 型別資訊並明示可套用的 profile／轉換，真實三位小數仍拒絕。

## 對鎖版基準的影響

先前 lock-review／contract 的「4400個數值最多兩位有效小數」來自 reader 解碼後數值，不能推論 XML 字面精度。1.0.0 同時規定保留 XML 數值、超過兩位有效小數拒絕，故高教實際來源與成功匯入的預期不相容。Expected／contract hash 保持不變，不能以改寫驗收預期隱藏差異。

目前 verify-replay 在正規化逐格 gate 拒絕：`Normalized cells differ from original`。尚未執行 sentinel、JSON preview 或 MSSQL report insert；不得宣稱兩輪或 rollback 已完成。

## 建議修訂（尚未核准／實作）

先以 legacy NPOI 2.7.0 的實際取值補證，再對來源「Excel numeric 型別」使用明示且可追溯的等價文字轉換；保留原 XML、型別、座標與轉換記錄。純文字金額不適用 numeric 浮點轉換；例如真正的 `1.001` 仍依 numeric(20,2) 規則拒絕。禁止對全部金額統一 Round(2)，禁止針對兩格硬編碼修值，禁止修改原始檔。

若採此修訂，須先 review／版本化來源 contract 與 normalization 設計，補 numeric 尾差與真實三位小數的 RED，再填充、重掃架構及完整驗收。替代方案是維持1.0.0嚴格拒絕，將高教 profile 標示不能通過而非完整驗收；此替代方案不能算目前四步目標完成。

## 驗收器測試

新增獨立驗收器與16項測試：先取得16 failed的有效RED，再16 passed。中間測試 runner 的 virtualenv 缺 openpyxl，屬環境失敗、不算行為RED；使用既有 user-site依賴後測試通過，未安裝或改動環境套件。

證據：`/tmp/research4-oracle-red.log`、`/tmp/research4-oracle-green-ready.log`；bootstrap 輸出 `src/cli/.local/udb-acceptance-research4-20261004/result.json`，未公開連線密碼。
