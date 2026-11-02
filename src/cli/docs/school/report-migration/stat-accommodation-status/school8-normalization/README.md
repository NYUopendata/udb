# 校8固定格式與原件驗收

核准114統計處原件「校8 」第6–171列，共166列17個來源欄；JSON明示五列表頭與14處header merge，共用Python輸出固定20欄（原列號、原列序、17語意欄、presence）。來源所有原實體格及小計均保留ledger，數值採有限原XML lexeme，拒絕未核准format、公式及資料merge。CLI必填manifest，驗config/source/output SHA及mapping、固定欄、原列inventory、完整不重複cell partition，業務規則維持既有。

校8只處理Grade=N。校9 Grade=1目前仍走歷史入口，明列pending；combined入口以 `--all-manifest` 綁校8，校9不因本批而done。正式schema／reference尚未核實，隔離庫使用既有非identity overlay與模擬reference；正式DB零連線。

原件獨立OOXML讀值，不import normalizer/mapping生成expected；JSON逐欄及隔離SQL兩輪、真失敗rollback與retry皆通過。166列每輪，既存1317→1815，SEQ1317→1815；既存列/reference保持不變。root另以預讀openpyxl及原XML完整header/data格驗值與型別。

有效RED：25 C# assertion失敗＋13 Python assertion失敗；校9控制1案PASS。原RED測試未改。最終.NET 3173 PASS及1既有未執行；Python626＋28subtests，另原件loss controls3案PASS。丟列、重列、同總和換值皆被逐欄oracle拒絕。架構34types／7bindings／654calls，errors=[]；同一runtime及assembly SHA的fail-fast gate通過才啟動與執行SQL。

正式流程：

```sh
python src/cli/tools/excel/normalize_excel.py --source ORIGINAL.xlsx --config src/cli/config/school-normalization.headers.json --out OUTPUT
# 產物路徑取 normalization batch result，工作表保尾端空白。
dotnet IPWeb.AccountingImport.Cli.dll student-stat-accommodation-status import --all-file NORMALIZED.xlsx --all-manifest MANIFEST.json --target json --output RESULT.json --format json
```

完整命令、RED快照、TRX/XML、Roslyn事實、原件ledger與SQL完整快照在 evidence archives；設定檔與credentials排除。重播前須先驗archive SHA並恢復相符的來源/設定/產物路徑；既有DB不可reset。`reproduce/run_after_gate.py` 必須先驗架構及runtime/assembly hashes，才可執行 `run_acceptance.py`。完成範圍僅此核准114 profile，校9另行驗收。提交hash由root於實作commit後回填。

實作已提交 `b2c1695ff136f4328bd187f49bdec021258d8753`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
