# 學生 stage 職責掃描與修正方案 review

日期：2026-10-01。只 review 設計與驗收方案，不修改 runtime。範圍為已遷移學生 26 pipelines／182 bindings；會計 main11 只作 control，四個 OUT_OF_SCOPE 不納入。

**結論：先修正 20 個 Apply 的 Effect 宣告，再逐 family 修正 target shaping，方案可行。** 不應把「16 wrappers」直接寫成「16 個同類實作錯誤」，也不能把第一批 Effect PASS 當成全部職責已修正。

## 分類與契約權威

`before-role-facts.json` 是 Roslyn resolved calls／constructors／bindings 的事實；reviewer 驗證各 pipeline 的 source SHA 仍符合目前 stage 檔案。20 個 Apply 確實接觸 university／education／period／master 等外部 lookup ports，卻因 StageAttribute default 被標 Pure。readonly query 仍依賴外部狀態；依能力邊界標 Effect 合理，無需搬到 Commit 或把查詢改寫成純函式。

16 個 Shape 僅包裝既有 Rows 是候選訊號，必須再以 contract 的 row grain／target semantics、Apply constructors 與 PrepareWrite 展開核對。四個既有 SIRD Shape 已實際形成 wide→flat rows，不能因它們同樣回 Batch 就誤判 identity；六個新 slice 目前有 Effect／typed intermediate→target 的既有 review，可作正向 control，仍不代表永久免審。

既有 slice contracts 的 lookup、數值 fallback／error、row expansion／zero、來源順序、target defaults 與 multi-table parent linkage，是修正不可擅改的行為基線。共享 SOP 是七 role／Seed orchestration／extension approval 的架構基線。舊 contract 只列 stage_order 不等於批准把任意行為放任意 stage，也不等於已明訂每一個型別邊界。填充前应在本 audit expected-role matrix／相關 contract 明載新增的責任與必要中間型別，保留既有業務語意；不得把 Roslyn candidate 自動轉成業務政策。

StudentInternshipInstitution／Situation 是既有學21／學20 CLI_DONE，與使用者排除的 SirdStudentOutSideSchoolTraining 是不同入口，仍屬此批審查範圍。

## Effect 宣告批次必要驗收

1. 先鎖定完整 20 stage types、對應 contract／lookup ports／before source hashes，再寫全20例失敗測試。測試應觀察 StageBoundary，確認原 Pure 在 lookup capability 下與預期不符；不以編譯錯誤作 red。
2. runtime diff 限 `[Stage("ApplyBusinessRules", StageBoundary.Effect)]`。對已正確六個 Effect stages 不改；Shape／Validate／Prepare 的 pure 邊界不放寬。不要藉這一批改 query、numeric parser、persistence、error mapping 或 row grain。
3. fresh Roslyn semantic scan 要得到26 pipelines／182 bindings不變，queryInPureRules=0，20 lookup calls／ports 保留；Apply／Shape constructions 與 wrapper 分類仍按 before facts 不變。既有 analyzer 按依賴名稱判定純階段，無法涵蓋所有 lookup ports，full green 本身不足以證明這項修正；需保留 resolved-call guard 與20反例。
4. fresh scan 後執行完整 CLI／analyzer／Python／build、repository hooks 與第二人 review。六個既有 slice 與 main control 不宣稱額外完成 legacy 語意驗收。
5. 真實來源 JSON before／after 要覆蓋20 importer，以及每個已支援且存在真實 source 的 slice mode／source profile。固定 source與normalized hashes、request、reference snapshot／environment；比較完整 write-plan row順序、所有欄位、零列、table與parent linkage、single-plan／commit、outcome與七trace counts。若 artifactPath／時間有差異，只能明列必要的輸出 metadata 排除，不能略去實際 target欄位。
6. JSON重播必須觀察 DB／SEQ不變。若某個真實 source 或 reference無法重播，要分列 NOT_RUN及原因，不能以另一slice通過充數。宣告-only diff 不需新增完整 MSSQL INSERT 批次；依存查詢與數值／persistence 未改的 evidence，加全 JSON parity 是此批適當驗收範圍。

## 後續 Shape family 建議

- **STAT與MOE的明顯展列先處理。** StatStudent Apply 已直接造 male／female target rows，其他相關 STAT modes 有更多 target rows；MOE三個 Apply 也將來源多欄分類成 target rows。Apply應維持 source-grain：解析、lookup、驗證／已核准計算與分類後保留 typed counts／amounts／其他 business values；Shape再依契約分類展列，保留zero、順序、SourceRowNumber與原本skip/fail規則。不能只把既有 target Rows改名RuledRows後再複製。
- **College 是1:1，不是gender展列。** contract明載rows/source=1，DDL／PrepareWrite把 male與female映到同列 GraduationMaleCount／GraduationFemaleCount。不得改成兩gender rows。Shape應負責選定target欄位與其語意，包含degree／graduation projection；Prepare只加sequence、audit／write-plan。資料值本來相同不是錯誤，但必須說清楚 source-grain intermediate→target projection 的實際責任，不能為了掃描得分製造無意義copy。
- **Thesis 是 master＋13 details。** contract明載每source一master、十三details及固定data_type/item順序。Apply解析／驗證來源指標與lookup；Shape形成兩個target集合或明確target aggregate與穩定parent association。Prepare只按association配置temporary master/detail keys、serial／sequence／audit與plan，不再決定wide→13展開。若使用target aggregate保留nested details，必須明載Shape已選定全部target details、Prepare只是無新業務決策的flatten／key mapping；不能僅看到SelectMany就機械判错。
- **兩 internship multi-table 同樣需parent linkage專審。** Institution＋equity、Situation＋period stats/hours的來源domain collections與target collections要分清；保留空集合、固定零值row政策、ordering與parent映射。Shape選擇target projection，Prepare配置key／audit，不應偷渡新分類、去重或彙總。
- **其餘1:1及既有四SIRD展列逐一確認。** 是否identity不只看wrapper；若中間型別已被contract明確定義為target-grain aggregate、Prepare僅作技術映射，identity可以是組合上的合法選擇。若實際Apply已造target或Prepare選target欄位／business分類，就要把實際target projection移Shape。1:1不要求人工發明不同值；型別拆分須表達真實責任而非僅改名。

每family先附核准expected grain與target construction位置、QA/red再填充；freshRoslyn要求Apply不構造target、Shape不numeric parse／lookup，還需人工覆核Prepare沒有business expansion／classification。沿用既有Seed泛型／介面、query service＋DTO與單次persistence port，不新增engine。Shape測試用已ruled不同source／校／分類值直接輸入，驗證完整target順序／counts／omitted columns／parent association；Apply測試驗證source-grain與lookup/error，不重複把target展列放Apply測試。多表family也要維持一次Commit與全批rollback證據。

## Helper 判定

public/static本身不是finding；stage內使用也不是授權證据。每個額外helper記錄能力、呼叫stage、狀態／依賴、現有composition為何不足，以及授權依據。單stage私有 parsing 可留在該stage；跨stage的business parser、header builder或一般公開入口若無必要性說明要收斂或提設計變更。infra DataTable adapter、transport error mapping與真正共用的domain primitive不能與未批准business旁路混為一談。

本設計 review 不宣稱20 Effects或16 Shape candidates已修正，也不取代各family的legacy/fullsource驗收與最終closeout。

## Effect contract amendment／QA 複審附錄

範圍：新增 `student-stage-role-conformance.contract.yaml`／narrative、root-cause-and-test-design、20 pipeline對應slice contract patch amendments；尚不修改 runtime。

**Contract amendment／QA verdict：PASS，可正式重跑 valid-red 後進 Effect-only 修正。** 初次發現StatDepartment與StatSystem共用contract重複升版／append的P2已修正：只升一次至0.2.1、一份architecture block、兩matrix entry同版。reviewer重新strict YAML duplicate-key掃描所有student contracts全通過，20matrix entry版本均與實檔一致。

StudySituation的backtick開頭note補雙引號是有效YAML修復，文本語意保持，與Effect amendment一起載明即可。各slice amendment引用新的role contract並明載lookup、數值、順序、persistence不變，提供了本批架構權威；SH01／SH02／HP01仍分列待審，不因本批metadata修正而關閉。

QA的26個具名metadata cases（20應先red、6既有Effect controls應pass）足以驗證此明確修正，但需集合與fresh26 pipeline facts一一相符、防漏stage；20 failures必須在Boundary assertion，不能是constructor／compile錯誤。freshsemantic scan仍需queryInPureRules=0、26/182接線不變及query calls保留。Name-only analyzer的green不是等價替代。

試跑log已得到Boundary assertion的20red／6controls。然而初版 `StudentQueryStageEffectTests.QueryStages` 反射選取全部Student ApplyBusinessRulesStage，並一律要求Effect，會讓未來無lookup的合法Pure stage也被錯判；這超出`Effect_when_queries_reachable`契約。應綁本次已核准26具名lookup types，新增／改變lookup能力由freshsemantic guard辨識，不以所有Apply一律Effect作永久政策。

Focused複審：guard已改為26具名typeof cases，26個唯一types與before Roslyn lookup stage集合完全相同；未來純計算stage不再受blanket規則约束，範圍P2關閉。此PASS只批准EF01 contract／QA，SH01／SH02／HP01仍待逐family審查，不宣稱runtime或fullcloseout已完成。

本附錄批准metadata-only batch的驗收調整：以完整runtime source去除唯一批准Stage boundary attribute差異後的identity、CLI／Domain沒有StageAttribute或reflection metadata讀取的證據、freshRoslyn與fullgreen，取代本批新增全部真實JSON重播。這是有界的metadata-only證明；identity要覆蓋所有改動的runtime檔案，不只Execute method，另確認Seed定義／DI／query／persistence未改。既有MSSQL驗收保留歷史身份，不能新標replayed PASS。若出現任何額外runtime差異或metadata讀取，須回原真實source before／after parity驗收；後續SH批次不可套用這項metadata例外。
