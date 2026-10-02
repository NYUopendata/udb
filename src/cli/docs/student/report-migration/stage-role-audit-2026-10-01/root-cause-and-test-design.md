# Baseline / root cause / QA

來源revision與Roslyn證據見before-role-facts。26學生imports與182接線無semanticerrors，20purequeryfacts、16Shape-wrapperfacts。

EF01：20 query calls in declared Pure → contract Effect並保留queryports → technical metadata guard全26，原6pass／20validred → only20attribute修正 → freshgraph／methodbody去除attribute後全部sourceidentity＋完整green。這只關閉EF01，不关闭角色漂移。

SH01：多measure來源在Apply已flat展列、Shape僅wrapper → per-slice parsedrulemodel保持sourcegrain/typedmeasures，Shape產targetRow → directstage grain/constructor角色guard與完整beforeafterparity。需legacy/profile逐一證明，不盲目cloneRow+rename。

SH02：單列businessaggregate接plan（例如thesis Details/college2gendercolumns）→ 先核應在Shape產什麼，不以wrapper即FAIL；必要Shape區分model／projecttarget，不能無理由genericDTO或helper擴充。

HP01：public parsing/helper入口 → 每型別指認職責／必要性／usage／契約依據；stage內private解析可保持，crossrole public業務編排不接受。

Conditional guards：effect batch只metadata，merged/sourcefilename/derivedsummary/subtotal/identifier/schema/bootstrap全部保持原該sliceapply/skip，無新增或變更；run-dir與secrets隔離apply；角色batch逐slice重新核并保持subtotal只verify、singleplan、兩來源一致。正式CITY/HEIP重播與HEDB缺資料不因本輪升格。

## Metadata-only acceptance 決策

本批 query／numeric／target／Prepare／Commit 全檔除唯一 StageAttribute 文字外與 before revision byte-identical；另外檢查 CLI／Seed runtime 無 StageAttribute／StageBoundary metadata reader（analyzer/testing 除外）。因此本批以 exact full-source identity + capability call identity 證明行為等價；不新增 workbook JSON／MSSQL 寫入驗收，既有 source/DB evidence 僅歷史保留。若出現其它 runtime diff、metadata consumer 或資料行為變更，此豁免立即無效，回完整 source replay gate。後續 Shape family 必須新 full parity。共用 Department/System contract只patch一次。
