# 一覽表CLI

與資訊公開CLI獨立的.NET 10專案。目前完成第一批共用欄位物件與五個純業務規則；import已提供唯讀校區比對子流程；完整import與其他三命令仍回`NotImplemented`／exit 4，沒有資料寫入。完整規劃與進度見[遷移索引](../../core/design/ulist-cli-migration/index.md)。

從repository根目錄執行：

```sh
src/ulist-cli/scripts/verify.sh
src/ulist-cli/artifacts/publish/ulist --help
```

腳本在此目錄使用global.json固定的SDK與NuGet lock檔，執行獨立restore、Release build、test、publish。產物只在本目錄artifacts，不覆蓋資訊公開CLI。尚未提供可匯入資料的版本。

```sh
src/ulist-cli/artifacts/publish/ulist import --compare-campuses-only --input /private/standard.xlsx --config /private/Web.config --report /private/new-campus-comparison.json
```

IP_Conn設定格式與slnOpenInfo/Web.config相同；本命令只SELECT，先取最新年度，再篩SECOND；若最新年度缺SECOND則失敗，不退回前一年，可加--baseline-year及--baseline-semester重現指定範圍。QueryService一次載入清單，Domain依來源單位／校庫學校碼／校區名稱／地址精確比對，再套用每校恰好一Y其餘N規則。無Y或多Y整校待處理。JSON保留原始值、基準鍵及補值依據，報告不覆寫既有檔案。exit0表示比較完成且無問題、exit2表示有待處理列、exit3表示參數或執行失敗；Committed永遠false。

資料庫功能驗收只能使用[獨立容器](../../docker/ulist-import-mssql/README.md)。正式庫只允許唯讀取schema及所需基準，不得初始化或寫入。

## 已實作的邊界

- Domain primitives：學年度、學期、匯入版本、校／系統計代碼、是否旗標、性別、聘書職級、專兼任、姓名、專長、郵遞區號、電話、Email、網址、學分及年限，皆不可變class。
- FieldResult保留原文及問題；可表示但品質有問題的值不會被自動丟棄。NULL解析失敗與空字串／sentinel不同；整列處置由後續匯入協調者決定。
- 純規則：系主管必要性、院主管累積旗標、年限／學分0、年限錯誤輸出資格、代理姓名。
- Kernal ValueObject以固定commit的來源快照納入，僅修改namespace；來源與hash在Domain/Seed/provenance.json。沒有相鄰專案或本機絕對路徑依賴。

## 等價證據與限制

UnitTests中的LegacyOracle直接連結repository既有的26份純legacy原始碼，在.NET 10執行，包含原13份欄位類別及I5新增的學校／院系／教師關聯模型。IValidate僅補同簽名介面，使測試不必載入UI／DB相關ReportRow；沒有替換欄位的轉換或判斷。此oracle只用於測試，不會隨CLI發佈。

字面expected與新舊實跑涵蓋Shared代碼／格式、姓名、電話與專長可讀性。年限及院系主管規則依FrmRptQueryImport分支作靜態查核及獨立手寫expected，未執行舊WinForms。舊NULL例外改回可定位解析失敗，不能視為合法資料；35中文字當量、六碼郵遞區號、代理姓名依使用者明確調整，另有案例，不宣稱舊碼相同。

尚未驗證.NET Framework與.NET 10的所有正規表示式／MailAddress／URI差異、SQL collation的完整文字比較、全量匯入、完整批次交易、四命令端到端或書冊渲染；目前測試不能代替這些驗收。

I4另完成SqlReportKeyAllocator及獨立容器整合測試：重建19目標表＋7參照表，驗證12碼十六進位、並行配號、與業務列共同回滾、容量及小數／文字儲存邊界。這不是完整import交易驗收；字典、批次ledger及寫入協調尚未接線。整合測試不放進一般無DB的solution驗證，使用[容器runner](../../docker/ulist-import-mssql/README.md)執行；缺容器設定直接失敗、不skip。

## 本批測試證據

208個.NET測試通過，使用xUnit2.9.3＋NSubstitute6.2.0；其中29個涵蓋全表package與關聯。既有測試驗證235列只查QueryService一次；I3／I4真實SQL在獨立容器驗證，完整import交易、教師差異、查詢投影及書冊仍未完成。

本次元培校區資料依使用者決定跳過自動補值：在比較命令增加`--skip-campus-schools TVEDB:5009`。只影響指定來源／校庫學校碼的校區補值；原列仍輸出SkippedDataIssue與原因。沒有未處理錯誤時回ComparedWithSkips／exit0，不能把Skipped列計為已填值或已通過每校唯一Y。

## 全表輸入及關聯回放

`StandardImportPackageReader`串流讀12表，核對內嵌契約、表頭／欄序、四項產物hash、每列scope、來源座標、列數守恆、語意hash及content fingerprint。前導零及29位十進位文字保留；`-`仍是缺值標記，不能當合法數字。重複來源識別碼、公式、缺表、合併儲存格、缺產物及對帳不符明確失敗。清洗拒絕列保留在Origins，不會因未出現在標準Excel而消失。

`ImportSourceRelationService`先依來源隔離學校，再從學系建立學院及父參照。學校／學系重複父識別碼依原碼保留第一個父物件，全部來源列仍留在Rows並標記ReusesExistingParent；每筆教師列獨立，不套用此合併。行政人員依舊版掛學校，不新增行政單位存在的必要條件。關聯成功不等於欄位／業務驗證已通過。

下列是測試用回放器，不是額外產品命令；不接DB。於`src/ulist-cli`執行：

```sh
dotnet restore tests/IPWeb.Ulist.PackageReplay/IPWeb.Ulist.PackageReplay.csproj --locked-mode
dotnet run --project tests/IPWeb.Ulist.PackageReplay/IPWeb.Ulist.PackageReplay.csproj --no-restore -c Release -- /private/normalized-package /private/new-replay-report.json
```

I5實測107,074來源紀錄、107,032標準列、2,441,092格；與Python語意hash及fingerprint一致。以未修改的legacy關聯方法核對全部父參照，706個學院、5筆重用父參照；722筆父資料缺漏保留原因。58筆教師不再因舊ID去重被拒屬使用者明示例外。沒有執行WinForms、完整欄位／業務規則或DB寫入。

單元測試fixture全為合成資料，經真實Python normalizer產生；可用`tools/ulist-normalize/tests/build_cli_package_fixture.py --output <new-directory>`重建，不能放入正式來源或教師個資。CLI完整import仍待接線，不將此回放器的成功當作匯入成功。
