# 校10／11學生助學

現校10兩A及校11兩non-A均共用JSON固定14欄、必填manifest，v2/raw入口已移除。各自原件與unique SQL驗收見[校10](school10-normalization/README.md)與[校11](school11-normalization/README.md)；以下為舊四來源批次歷史證據。

現行共用 CLI `student-sird-assistances-for-student import` 使用契約 0.4。A 類分別採高教司／技職司，非 A 採高教／技專資料庫；DATA_SOURCE 依體系為 HEDB／TVEDB。明細依學校與 canonical 助學類別加總，再展開性別。

113/1 四來源 67／374／73／7,329 列，其中技專明細排除 A 後 5,453 列加總為 336 組；合計 1,700 筆。隔離驗收採已查正式 identity／唯一約束結構，保 synthetic references 限界；重複匯入整批拒絕。舊 MOE source 與技專 303 平面檔不再代表完整驗收。

[現行驗收](correction-acceptance-2026-10-06.md)、[契約修訂](correction-contract-2026-10-06.md)、[正式 schema 投影](formal-schema-projection-2026-10-06.json)、[Expected](expected-graph.json)、[Observed](observed-graph.json)。

[舊三來源驗收](acceptance-2026-10-06.md)與[舊封存](evidence/manifest.json)保留歷史用途；其中 MOE／nonidentity／append 與排除來源已由現行修訂取代，不能視為目前使用方式。
