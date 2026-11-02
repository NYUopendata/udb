# 校10共用JSON與原件驗收

只驗高教司higher-a67列／134target及技職司technical-a73列／146target。共用Python+JSON固定14欄，必填profile/sharedmanifest；缺學期的JSON constant1獨立derived ledger，缺4或2經費欄以absent reason保全，Python不補業務0。CLI保既有解析0、按正式grain加總、sex順序與query/clock。兩non-A仍v2，校11pending。

有效RED：28 C# assertion失敗、1non-A v2控制PASS；13 Python assertion失敗，包括真format3、constants/absent衝突與實產物schema。原RED未改；舊v2 provenance tests改為non-A控制，3Integration明示non-A，原缺表頭fixture改移除金額表頭以保Validate拒絕，A缺manifest錯誤改InvalidNormalizedInput。最終.NET3231 PASS＋1既有未執行，Python645 PASS＋28subtests，另原件aggregation/sex順序的丟列／重列／同總和換值3controls PASS。freshgraph33types／7bindings／811calls／errors=[]，架構及runtime/assembly SHA gate通過才連隔離庫。

原件sourcePath直接OOXML expected，不使用normalized matrix或mapping函式當expected。兩profile JSON全欄及完整before/after，真CHECK rollback→成功retry→第二次duplicate整批拒絕，全16 SQL欄逐筆對照；獨立synthetic混合新校9999／原重複key的4target批亦整批rollback。新庫1sentinel→281列／SEQ281，identity707保失敗gaps。

隔離container14382維持原ID，另建IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006。root先審5個SQL的SHA、正式shape及synthetic refs，00遇已存在DB即THROW，無reset/drop/delete/reseed。舊庫1701列／SEQ1701、live identity4911前後完整不變；歷史identity4259差異原因未明，guard初次FAIL與快照保留，root逐列確認舊rows/SEQ吻合後才核准新live基線。正式DB零連線。

```sh
python src/cli/tools/excel/normalize_excel.py --source ORIGINAL.xlsx --config src/cli/config/school-normalization.headers.json --out OUTPUT
dotnet IPWeb.AccountingImport.Cli.dll student-sird-assistances-for-student import --file NORMALIZED.xlsx --manifest MANIFEST.json --source-profile higher-a --data-source HEDB --target json --output RESULT.json --format json
```

技職對應technical-a／TVEDB，現行前處理須加 `--mapping-id school-sird-assistances-technical-a-113-1`，以區分同名校11技專來源。舊專用normalize_sird_assistances_for_student.py產出的A v2只留歷史證據，新CLI不接受；non-A待下一張。封存保留全部RED/source快照、tests、Roslyn、SQL render/apply核可、原件ledger與完整JSON/SQL/舊庫states，排除appsettings/credentials/cache。提交hash由root另行回填。

實作已提交 `94815ef544a5d51d880d946a3fb10b5da616e80e`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
