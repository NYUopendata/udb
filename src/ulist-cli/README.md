# 一覽表CLI

與資訊公開CLI獨立的.NET 10專案。目前完成第一批共用欄位物件與五個純業務規則；四個命令只有入口及help，業務尚未接線，執行會回`NotImplemented`／exit 4，沒有資料寫入。完整規劃與進度見[遷移索引](../../core/design/ulist-cli-migration/index.md)。

從repository根目錄執行：

```sh
src/ulist-cli/scripts/verify.sh
src/ulist-cli/artifacts/publish/ulist --help
```

腳本在此目錄使用global.json固定的SDK與NuGet lock檔，執行獨立restore、Release build、test、publish。產物只在本目錄artifacts，不覆蓋資訊公開CLI。尚未提供可匯入資料的版本。

## 已實作的邊界

- Domain primitives：學年度、學期、匯入版本、校／系統計代碼、是否旗標、性別、聘書職級、專兼任、姓名、專長、郵遞區號、電話、Email、網址、學分及年限，皆不可變class。
- FieldResult保留原文及問題；可表示但品質有問題的值不會被自動丟棄。NULL解析失敗與空字串／sentinel不同；整列處置由後續匯入協調者決定。
- 純規則：系主管必要性、院主管累積旗標、年限／學分0、年限錯誤輸出資格、代理姓名。
- Kernal ValueObject以固定commit的來源快照納入，僅修改namespace；來源與hash在Domain/Seed/provenance.json。沒有相鄰專案或本機絕對路徑依賴。

## 等價證據與限制

UnitTests中的LegacyOracle直接連結repository既有的13份純legacy原始碼，在.NET 10執行。IValidate僅補同簽名介面，使測試不必載入UI／DB相關ReportRow；沒有替換欄位的轉換或判斷。此oracle只用於測試，不會隨CLI發佈。

字面expected與新舊實跑涵蓋Shared代碼／格式、姓名、電話與專長可讀性。年限及院系主管規則依FrmRptQueryImport分支作靜態查核及獨立手寫expected，未執行舊WinForms。舊NULL例外改回可定位解析失敗，不能視為合法資料；35中文字當量、六碼郵遞區號、代理姓名依使用者明確調整，另有案例，不宣稱舊碼相同。

尚未驗證.NET Framework與.NET 10的所有正規表示式／MailAddress／URI差異、SQL collation、全量來源、資料庫交易、四命令端到端或書冊渲染；目前測試不能代替這些驗收。
