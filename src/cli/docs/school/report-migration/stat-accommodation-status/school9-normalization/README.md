# 校9固定格式與原件驗收

核准114統計處「校9」第6–168列，共163列17來源欄；共用Python/JSON宣告五列表頭、14 header merges與finite raw lexeme，輸出固定20欄。校9 mapping為 `school-stat-accommodation-status-freshmen-114`，CLI Grade=1必填對應manifest，移除最後的住宿原表header heuristic/fallback；校8Grade=N仍精確綁自己的profile。原格raw/type/format、subtotal與原列去向完整保留。

CLI `--freshman-file`配`--freshman-manifest`，`--all-file`配`--all-manifest`；combined兩份各自綁定、單transaction。target/output錯誤優先序不變。業務query、round4、clock、SEQ與writer未改。原件expected直接從原Excel讀，不從normalized或mapping函式生成；獨立163列JSON/SQL雙輪/rollback/retry，combined採Integration單commit/後來源錯誤零lookup與commit回歸，不另增加SQL寫入。

本批29 C#有效assertion RED；13既有Python格式controls為PASS，不冒稱新RED。原29 RED測試不改。原校8grade1過渡控制改為raw拒絕；Integration校9fixture改固定格式，late percent錯誤列號從舊平面2轉為真來源6，其餘業務斷言維持。

Expected原本沒有generic reader required-call，沒有為消除FAIL移除baseline規則；`expected-scope-diff.json`綁校8既有SHA，七bindings/types/requiredCalls皆不變，僅契約0.6/hash改變。先完整suite與freshgraph/SHA gate才隔離SQL，既有1815列/SEQ起點不reset。正式DB零連線，正式schema/reference仍未驗。

```sh
python src/cli/tools/excel/normalize_excel.py --source ORIGINAL.xlsx --config src/cli/config/school-normalization.headers.json --out OUTPUT
dotnet IPWeb.AccountingImport.Cli.dll student-stat-accommodation-status import --freshman-file NORMALIZED.xlsx --freshman-manifest MANIFEST.json --target json --output RESULT.json --format json
```

完整命令、RED source snapshots、TRX/XML、Roslyn、原件ledger及SQL/JSON before/after完整快照將在evidence archives，排除appsettings與credentials。重播必須先以run_after_gate.py驗架構/runtime/assembly SHA，禁止reset既存資料。提交hash由root實作commit後回填。

最終驗收：163列JSON與SQL兩輪/rollback/retry全部通過，1815→2304，新增489且SEQ同數，既存資料保持。原件loss controls3案涵蓋丟列、重列、同總和換值。.NET3202 PASS＋1既有未執行；Python632 PASS＋28subtests；freshgraph34types／7bindings／653calls／errors=[]。JSON副作用驗收首次即保存完整before/after，不須補跑。

實作已提交 `938b721017f86462a306a480b1baff53aea4b13f`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
