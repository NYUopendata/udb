# 財務查核日期投影修正

基線3369b247e；使用者核准直接保留varchar日期原值，限定QueryService日期投影，不延伸schema enforcement／MT01。

根因：字串轉字串的兩段CONVERT分別保留19字與前8字，中間空白造成28字；既有診斷確認19→28。本輪初次連線被拒，先恢復指定隔離容器再跑SQL red，不以舊診斷取代本輪測試。契約2.0.1鎖定原值保存。

預期架構：原Seed pipeline → Commit → SqlFinancialSituationPersistence → IFinancialSituationQueryService → Dapper，同一transaction；只變FindSql一個投影，無新節點／方法／helper／接線，predicate不變。

QA：D01在固定14341隔離庫transaction中對既有一列設定已知19字日期，呼叫真實QueryService，逐字相等；rollback恢復資料。D02沿既有三來源replay但用date-fix新phase保存，不覆寫舊before/after證據；三份第二輪都必須成功，main/log完整欄位、serial+1、key/SEQ不變及JSON全同。新增嚴格success gate，不能以歷史expected-failure exit0判通過。

Guardrails：header／totals／companion summary skip（本次不改source或Shape）；identifier/text apply（日期精確原值、非normalize）；run-dir apply（固定local override及DB雙guard）。Dependency／bootstrap沿既有財2-9已驗證庫與documented ERD，不重新宣称live schema。兩輪間不reset；僅每份來源開頭清固定main/log/SEQ。

順序：contract/QA review → compiled SQL red → 一行修正 → fresh Roslyn與獨立架構review → fullgreen／三來源replay → QA／scoped commit／handoff。schema enforcement與MT01持續阻擋完整SOP。

## 已執行證據

獨立contract/QA planner PASS：D01須逐字比對、D02必須用更新前main全欄對LOG，不只格式/長度。指定容器啟動後SELECT再次確認19→28；D01編譯成功、1項預期失敗且未skip，expected `2026/01/02 03:04:05`、actual `2026/01/02 03:04:05 2026/01/`。事件 `/tmp/financial-date-red`。

實作只有SqlFinancialSituationQueryService第25行投影変更。Fresh Roslyn before/after皆0diagnostics、1718types／4652methods／16598calls／266bindings，全部calls及stageBindings相同。SQL字串內語意不是Roslyn證明範圍，另由SQL red及來源驗收核。Build skill targeted CLI PASS／0diagnostics，log `/tmp/build-log-zzht3uy1.json`。

```mermaid
flowchart LR
 S[Seed七階段不變] --> C[Commit adapter不變]
 C --> Q[同交易唯讀QueryService]
 Q --> D[TRX_DATE 原字串]
 D --> L[舊資料LOG snapshot]
```

預期與實際節點/邊相同，唯一差異是QueryService的TrxDate欄位由錯誤字串串接改為原值；對應persistence2.0.1使用者核准，不新增helper或擴張介面。

獨立architecture gate PASS後fullgreen：.NET1714pass／0fail／9skip（其他四張八個rollback加formal lookup未設連線），D01真SQL Passed。Python245pass。來源replay在全套測試結束後再單獨執行，避免共用隔離庫競爭；三來源第二輪成功、LOG22/21/100筆、更新前main→LOG包含TRX_DATE所有欄逐值同，serial+1、keys/SEQ不變，JSON前後全同。date-fix新phase保留原始before/after，不因原replay容許歷史失敗exit0而誤判；本phase遇第二輪失敗exit2。

facts中的replay.fullAcceptanceSuccess只代表三來源兩輪資料驗證；外層fullSopSignoff仍false，schema enforcement/MT01不在本次修復範圍。所有日期問題證據均來自本機14341隔離DB，不涉及正式庫。

效益七面向：pipeline與typed boundary均無改變；contract traceability以D01和三来源D02連結2.0.1；shortcut prevention以單行diff＋Roslyn不變覆核；error localization以真SQL字串差異定位QueryService；acceptance strength以舊main逐值對LOG避免只驗長度的弱oracle；Seed usability無新API或helper需求。後續同類問題須核實來源SQL型別，不把日期style用在既有字串上。

獨立QA PASS：核native TRX1714pass0fail9skip、D01實跑、三來源secondSuccess與LOG精確舊值，board/COE保留fullSopSignoff=false，不把其他八項rollback略過誤列當輪通過。無本patch正確性阻擋，可限定提交與更新handoff，不push。sharedschema/MT01不因本次patch驗證而完成。
