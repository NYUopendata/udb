# FinancialSituation identity 永久驗收批次

## Baseline／root cause

上一批13來源雙模式replay已證明runtime可用，但永久verifier仍以source新值比較update與LOG、假定identity加一，沒有before state；SQL fixtures皆nonidentity且沒有PK，混合成功測試預期RPT_SEQ=7。不是runtime bug。

## 預期架構與 QA

- Runtime及266 stage bindings完全不變；永久source oracle、純upsert期望模型、readonly CLI transport各自分離，刪除v2重複source parser與比較流程。
- Red：固定before舊COUNT／RESULT與新來源不同；更新保留identity、LOG原值，錯key／identity／NULL／clock／numeric必fail；copy與identity LOG皆覆蓋。
- SQL fixtures兩模式：mixed成功逐欄；第二update失敗完整main／LOG／SYS_SEQ回滾，retry成功且允許identity gap；serial容量與日期保留既有coverage。
- CLI錯誤參數及無效snapshot在DB read前拒絕；無production連線。使用pymssql明示server取代隱含container，密碼只讀environment。
- 真實113／114／CPA來源皆兩輪，永久verifier直接讀before snapshot＋Excel，不靠task補值；13來源雙LOG模式整體回歸。

## Guardrails

Header/checksum／identifier／bootstrap override apply，沿用已有manifest及local端點。Totals與companion summary skip：未改來源展開或新增資料表。
保留使用者AGENTS、學生、report-migration、financial upsert-handoff、external/import及view/architect變更。正式metadata未知，禁止宣稱production-equivalent。

## Gate 與修正紀錄

Contract／QA：related_ratio_sop_review PASS_WITH_CONDITIONS，要求未影響main／prior LOG、不同incoming文字、重複key/serial、NULL、末值超界與失敗retry，已補。
Red：永久API缺口24案例失敗；SQL schema guard1失敗（IsIdentity實值0）／89通過／1正式lookup略過。
Post-fill Roslyn與前批graph byte-identical：1718 types／4650 methods／16615 calls／266 bindings／0 diagnostics。Runtime沒有本批差異。
Post-fill reviewer先指出空LOG需COALESCE、missing reference與excluded-current應分開、CLOCK literal不得套用業務文字；全部修復且新增永久回歸，複審PASS才進fullgreen。
SQL targeted首輪抓到owned隔離guard只認Fact及固定retry identity假設；改ownedTheory，retry前讀IDENT_CURRENT+INCR獨立預測，原main／LOG／SYS_SEQ回滾後再匯入成功。
驗收初輪financial phase揭露公校sheet尾端空白；保留失敗結果，補唯一trimmed sheet解析與回歸。重用source oracle原有ACCOUNTING常數亦改為舊verifier既有filename規則；五個filename紅例、trimmed sheet六個紅例後修正，非runtime業務改動。
Full .NET1879／0／1、Python373；build PASS。最終financial-final兩mode各13 JSON／SQLfirst／SQLsecond＋sharedWeb150全數通過；Financial三份兩輪每mode6個獨立standalone與before hash核對通過。
新版transport改pymssql／FOR JSON以保留NULL及文字；只含SELECT，移除global monkeypatch與密碼argv。before時間順序由task在每次import前capture，hash是artifact一致證據，不冒稱機器證實拍攝時序。

## Final staged review

related_ratio_sop_review：PASS，23 staged 檔無 runtime 或使用者既有 dirty 混入；cached diff check PASS。filename 規則、sheet 選擇、before capture 時序及 12 份 before hash、兩 mode raw facts hash 已獨立核對。Identity 預期來自參數或重試前 metadata，不由匯入後實值反推；舊 LOG 與新增 identity 集合分開核對。無新增阻擋。
core.hooksPath 未設定，預設 .git/hooks/pre-commit 不存在；無可執行 hook。建置及完整 green 證據見 financial-identity-facts.json。
正式 metadata 未知、離線假設不等於正式 schema 等價、DOMAIN_DECISION 及整體 SOP NOT_COMPLETE 均保留。
