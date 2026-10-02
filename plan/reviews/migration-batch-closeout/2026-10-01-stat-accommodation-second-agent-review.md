# STAT accommodation independent final review

2026-10-01；範圍依同名 second-agent-review-prompt。獨立讀取 legacy、staged runtime、contract、測試、oracle 與機器事實；未修改 runtime。

## Findings 與修正複審

**P2／RESOLVED：正式 reference 缺項仍被簽為 PASS。** 初次 review 發現 oracle `project()` 正確依 legacy 將缺 county 回傳空字串，但報告原本在 real mode 無 coverage gate 就指定 `realReferenceAcceptance=PASS`，違反正式重播文件的缺項規則。修正後由真實來源縣市清單對 actual reference snapshot 計算 `referenceCoverageComplete`／`missingCountyNames`；real mode 缺項為 `INCOMPLETE`、report success false、exit 2。Runtime 的 missing county 空字串語意維持原契約。新增負向 oracle case，獨立重跑六個 Python oracle tests 全通過。

最新 canonical `acceptance-facts.json` 已同步，獨立重讀確認 `referenceCoverageComplete=true`、`missingCountyNames=[]`、`realReferenceAcceptance=NOT_RUN`，P2 已完整關閉。未發現其他阻擋程式、架構或本輪模擬驗收的 findings。

## 通過範圍

- Legacy 七個有號 Int32 與 decimal percent 的 styles／逐欄 fallback 為 0、county 清理及查無空字串一致。Percent 不除 100、不用公式替换，PrepareWrite 以四位小數 away-from-zero 投影。
- 原始五層表頭的校8／校9 profile 對接與 17 欄來源保留；166／163 campus-county 列一對一，未按 university 去重。Grade／semester 由明示 profile，semester 1 另有官方 flat 329 列投影證據。
- Importer 委派既有 Seed executor；七角色與泛型 batch 依序承接。Apply 產出 ruled，Shape 才建 target，Prepare 一 combined plan，Commit 一 persistence 呼叫／transaction。QueryService 使用唯讀 DTO，不含 mock 邏輯、額外排序或 county ACTIVE predicate。Reference fixture 只從既有 bootstrap shared-contract 輸入載入。
- 機器事實的329筆 source／JSON及兩輪658 DB、43桶筆數合計、987小計、329比例檢查與 source SHA／architecture SHA 已交叉核對。21欄、連續序號／keys、audit、七數量及比例的 full row parity 由獨立來源 oracle 比較；數值 lexical 差異只容同一 IEEE-754 值，IDs／文字維持 exact，落庫 decimal(10,4) 逐筆一致。
- Snapshot expected university／county／master keys 取自驗收 DB，不把 `UNI-`／`SIMCITY`／固定 master 當成正式重播的常數。Simulated mode 與22筆 fixture exact；county 缺項與查詢不可用、混合 profile 第二來源失敗等 fail-stop guards 保持不同觀察目標。
- Roslyn 十項檢查 PASS，source checksums 與讀取 runtime 相符；CLI618／618、Python70／70及 build 是主 agent 的本批完整驗證證據。本 review 另獨立執行 oracle 六個 tests 與 staged whitespace check，通過。

## 判定與剩餘範圍

Runtime／architecture／使用者授權 simulated-reference acceptance：**PASS**。正式 CITY reference：**NOT_RUN**，不得投影為正式代碼已驗證。正式 SQL 到位後另建隔離庫、重播相同 source／normalized、以 actual lookup snapshot 與完整 parity 重驗；保留 mock 庫與原證據，不就地改 SIM keys。

Coverage facts 已同步；其餘 review 狀態、board／worklog／handoff 由主 agent 於 commit 前收尾。Linux legacy solution hook 範圍限制沿用明示 COE；未宣稱 legacy 全 solution 或遠端 CI 通過。學生34條與主線11條的全域 Roslyn 數量只證明入口與接線，不代表其餘 slice 已完成逐角色審查。
