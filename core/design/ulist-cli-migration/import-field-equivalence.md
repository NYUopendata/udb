# 匯入欄位的原碼對照

I13補足I7之後尚未逐欄對照的正常表與WRONG表。全量200,782筆候選、3,471,921個欄位值已與原Reader／AppService／DataTable方法比對；新容器實際寫入後另核對3,271,139個欄位值。時間戳記只檢查格式及全批一致，配號／關聯另由既有驗收核對。完整WinForms沒有啟動。

## 獨立期望的來源

[擷取器](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/generate_projection_oracle.py)把FrmRptQueryImport的讀值、命令建立、16個Add…Row方法，以及UlistAppService的方法本文原樣擷取。原始UlistDataTable、command及domain類別則直接連結編譯。[產生檔](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/LegacyProjection.Generated.cs)帶原檔hash；verify.sh先執行`--check`，不允許產生檔與來源漂移。

[測試轉接](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/LegacyProjection.Adapter.cs)只提供記憶體儲存格、固定時間、已封存參照清單及合成父物件。原GetCellValue與電話轉換本文照常執行。每筆來源建立獨立教師狀態；標準欄名轉回舊欄名，公函值來自既有campus-comparison，代理姓名按使用者決定預填本人姓名。轉接不呼叫新版欄位投影、不讀DB、不猜父資料、不改原始檔。

本批比較的是選定候選的欄位，不是用候選數量反過來證明所有列資格。鍵值以占位符隔離，生成鍵與關聯不列入本批原碼逐值宣稱；I5關聯對照、I7存庫鍵與I11交易故障證據仍分別保留。

## 明列的遷移差異

| 差異 | 對照判準 | 全量次數 |
|---|---|---|
| 不將SQL literal跳脫寫入值 | N09：原碼每個單引號加倍；新版保留原字串。只還原該步的加倍，不接受其他內容差異 | 39個欄位值 |
| 空外部教師ID保留空值 | 原PersonalInformation產GUID；依既定身份契約，內部鍵保持每列獨立，外部ID不虛造 | 211筆教師／WRONG |
| 元培核定略過公函補值 | 校區比較明示SkippedDataIssue且在核定清單，原值NULL仍保持NULL；不套用到其他校區 | 1筆實際校區候選 |

後一項的來源仍有4列，各列skip原因與代表參照都在原匯入報告；1筆是資料庫候選數，並非把其他來源列刪掉。代理本人姓名及公函人工補值的替代已在進入舊Reader前明示處理；沒有把原人工步驟當作舊程式內建功能。

對照差異只允許上述具體規則，其他不同值直接寫入私有mismatches.jsonl並使驗收失敗。[對照器](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/ProjectionCompatibility.cs)沒有泛稱「相容」就忽略差異的分支。

## 驗收範圍

- 合成xUnit：12張正常表與4張WRONG表，包含電話／傳真不同轉換、代理、角色改寫、空日期、單引號與空人員ID。加上既有測試共314項通過。
- 全量來源：107,074筆來源守恆；14張有資料的正常／WRONG表共200,782筆。全量本身沒有產生COLLEGE_WRONG或DEPARTMENT_WRONG，兩者由合成測試覆蓋。
- 新容器：相同套件、字典及校區快照hash必須一致；以新唯讀連線逐表、逐來源列比對原碼期望。varchar在SQL端轉nvarchar避免Big5 fixture問題；16個numeric儲存精度變化按實體scale明確核對。
- 181筆SBR_IMPORT_ERROR不在本批原碼欄位投影集合，父runner仍核對issue報告與存庫各欄；本批不將它宣稱為全量舊Form品質判斷的獨立期望。
- 父runner同時驗證重送不插入、不取號、既有公開學校保留、所有來源結果與row map，以及容器確實移除。

本批沒有修改產品業務程式或存取正式資料庫。所有原文、期望與差異檔都留在私有暫存目錄；Git只存程式、方法本文、摘要及hash。

## 重現

先在`src/ulist-cli`還原並執行測試程式，參照與校區檔取自同一批匯入結果：

```sh
dotnet restore tests/IPWeb.Ulist.ProjectionReplay/IPWeb.Ulist.ProjectionReplay.csproj --locked-mode
dotnet run --project tests/IPWeb.Ulist.ProjectionReplay/IPWeb.Ulist.ProjectionReplay.csproj -c Release --no-restore -- \
  <normalized-package> <reference-snapshot.json> <campus-comparison.json> <new-private-oracle-directory>
```

再於repository根目錄執行容器驗收：

```sh
python3 docker/ulist-import-mssql/test-import-projection.py \
  --package <normalized-package> --references <unicode-reference-fixture.json> \
  --campuses <campus-baseline-fixture.json> --oracle <private-oracle-directory> \
  --output <new-private-report.json> --skip-campus-schools TVEDB:5009
```

這是tests中的驗收程式，不是第五個CLI命令。I13產物及限制見[I13證據](evidence/implementation-import-projection.json)。I14已串接三個寫入命令與BookModel；I15另補[原Form品質迴圈](import-quality-equivalence.md)及181筆錯誤的獨立核對。完整書冊DOCX及最終QA仍待完成，最新見[handoff](handoff.md)。
