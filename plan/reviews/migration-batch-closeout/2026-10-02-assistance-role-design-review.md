# Assistance：獨立 design／QA＋before oracle review

日期：2026-10-02。範圍為助學金 role amendment0.2.0、narrative／QA／18草稿 cases／readonly source oracle。未改 runtime、tests、來源或DB。

## 填充前 findings

1. **P2 — 跨結構／period 錯誤 aggregation 例外須明載。** 原 Validate 同一輪可聚合 InvalidPeriod／MixedPeriod＋其它列 MissingCell；移 period 到 Rules 後，Validate 遇 MissingCell 先 fail-stop，Rules 不執行，故跨角色 error集合不可能仍 exact。Contract `exception_scope`／narrative 的「aggregation保持」須限定 structural-clean input的完整 period集合；明示 structural failure優先、零lookup，加入 badperiod＋missingcell同批 control。不為保存跨stage混合issue而新增編排或engine。
2. **P2 — Validate內容為空與位置缺失不能混同。** Contract `validates: header_uniqueness_required_cells_nonempty_only` 易被解讀 required內容不得空；實際 Validate 檢查必要表頭／duplicate、非空workbook及required cell位置存在。numeric blank→0與kind blank保持，因此須改精確詞，不加blank內容validation。

以上澄清前暫不簽正式 red／填充；方案本身可由原七階段忠實承接。

## 設計與 QA 核對

原 Validate 的正year、semester 上／下→1／2、first raw trimmed year＋normalized semester period string和原issue aggregation，可整段移 Apply Execute最前private預掃，完成所有列再開始任何 report或school查詢；不只每row查前才validate。原0113與113視為Mixed保留，不能用canonicalint比較偷偷擴 mixed支援。InvalidPeriod不排除Mixed原issue順序也保持。相同source-row metadata與Seed角色trace中error stage由Validate移Apply是本輪批准例外。

Rules既有private signedInt32 per-cell TryParse fallback0不改：negative有效、超界／blank／comma／fraction／scientific非法各cell0，不停止其他cell。Legacy FrmSirdAssistancesForStudent每cell int.Parse包catch且field預設0，A/E/B/F/C/D exactmapping其它raw保持；C=A+B來源verification-only不寫入或補算。Ruled genderpair→Shape全male source order後全female、Prepare一plan技術projection已正確，不造新DTO／copyhelper。

既有 readonly ReportMasterKeyDto／QueryService原TOP1 YEAR／SEMESTER ACTIVE='Y'無ORDER保留，master lookup先school，error mapping與sourceboundary不修改。Shape／Prepare不parse/query，Seed唯一編排既有泛型角色能承接。

Persistence wide Int64 allocatedhex−1後checked nonnegative Int32是最小修正；原Convert.Int32hex在FFFFFFFF產生signed負值與unchecked subtraction可輸出負RptSeq。Legal keys1..2147483648→0..IntMax、key0精確InvalidOperationException／2147483649及FFFFFFFF精確OverflowException，lateoverflow與lateDataTablelengtherror都在完整Create完成、首次Bulk前failure，原transaction allocatorrollback不另長MAXrepair。NOW_VALUE>MAX是bootstrap precondition，空表SEQ0合法。

草稿可觀察tests直接走實際Validate／Rules／Shape／adapter，利用existingtypes所以可compiled red；18cases覆period/mixed/issues、structural位置、male-major原numeric值、nonlocalkey／upperbound／invalidkeys／latebulkboundary。既有Mixed test只移取得issue入口保留assert合理。All_period_issues草稿建議兩lookup counts均0；新增mixedstructural control後正式red再fill。保留先structural gate、後business gate、最後technical commit guards；非重複同規則多個stage。

## 獨立 before／工具

執行 `verify-acceptance.py --workdir /tmp/student-assistance-role-20261002 --phase before` exit0：303原來源13欄lexical、606全orderedJSON、兩輪DB1212全16欄／canonicalDDL-model-DataTable-probe／sequence1212 PASS；無data transforms。再獨立5Python adversarial PASS：signedASCII percell fallback、wholeplan/envelope/schema/sideeffects、全部DBfields與columnorder、固定manifestpin、schema nullable/probe。Tools stdlib只讀，沒有reuse runtime parser／derivedJSON作source expected。

Oracle來源年份113/1、150school、一active masterfixture明示且不提升正式refs；masterfixture唯一因此未用oracle替原TOP1新增排序。真實C欄sourceverification通過不形成runtime商業validator。SQL現existingreadonly無修改所以本輪不重新發明query策略。

填充後須freshsemantic actualreachableprivateperiod/prelookup、sevenbindings/errorstage、無target役漂移與accountingcontrol；independentarchitecture gate後才fullgreen／same-source兩輪1212fullfields/schema/SEQ／actualBulk rollback及missing/unavailablelookup零寫入／reference完整restore。Formal reference NOT_RUN，HEDB source DEFERRED，Linux legacy完整方案未聲稱已跑。

## 修訂複審與 final design verdict

**PASS — 兩項P2 CLOSED；允許依SOP正式可編譯 assertion red，再填充已批准範圍。**

Contract validates已改四項結構清單且明載numericblank0／kindblank保持；exception_scope精確限定structural-clean的原period aggregation，mixed_error_priority明示Validate先fail-stop不合併period。Narrative／QA同步，草稿新增Structural_failure_has_priority_over_period_business_errors，badperiod17＋MissingCell18只回後者；All_period_issues同assert兩lookup calls0，19cases沒有依賴未實作型別而compilefailure。不能把此PASS當formalred已跑。

Oracle增加persistence provider／prepared/committed counts／DatabaseSideEffects／artifactPath核對，對抗測試新增篡改控制；獨立5Python再次PASS，修正版beforeoracle再exit0、全303／606／1212／16欄PASS。既有knownerrororder與新增role優先差異都有可觀察授權；沒有其他設計阻擋。

這是design／QA＋before-tool gate；實作後freshRoslyn／independentarchitecture gate、完整green／after actual source與negative／finalstagedreview仍必須完成。Formal reference NOT_RUN／HEDB DEFERRED維持。
