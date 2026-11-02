# 校17專兼任教師授課比率

目前CLI只接受共用Python固定9欄與必要manifest，七原件完整746列／13754格追溯與原件雙表驗收見[最新證據](normalization/README.md)。下列早期流程與驗收保留為歷史；raw／bare-file／byte-copy入口已移除。

三份原始多工作表來源及四份既有平面表，已支援 JSON 結構規格驅動共用 Python flatten，再交由 `teacher-teaching-ratio` CLI 匯入。來源規格見 [school-normalization.headers.json](../../../../config/school-normalization.headers.json)。

- 原始檔明定工作表、欄位區塊、三層表頭與高教／技職類別；保留 XML 儲存精度及經檢核的公式快取，不重新計算輸出。
- 技職114上1148缺授課數、高教114上1R04全部零而比例錯誤，依核准條件隔離；轉換報告保留完整原列、工作表、列號及原因，不補0。
- 高教原件1195照原值匯入；既有平面表1085仍保留原值。新碼由呈現機制處理，不在本次來源轉換。
- 七來源各自新增，沒有合併、去重或修正覆蓋；每輪596筆比例及2384筆授課數明細。

[完整離線驗收](flatten-acceptance-2026-10-06.md)及[核准契約](flatten-contract-2026-10-06.md)。正式schema、identity與參照仍未驗；校務各表Python層完成程度見[盤點](../python-layer-inventory-2026-10-06.md)。

## 先前平面表驗收


既有 `teacher-teaching-ratio` 完成四flat來源147/8/74/73的新版SOP补驗。兩技職因完整path regex分類TVEDB，高教HEDB；修正8保持獨立append，不稱合併最新dataset。主表1／明細4，JSON11/9及SQL12/10全欄由原XML獨立覆核。

雙輪與四次第二表CHECK rollback/retry通過，final907/3625、identity1209/4833、SEQ0。兩identity1_1僅synthetic overlay，正式metadata/reference未驗，nonidentity不支援；rollbackgap保留。原始course-network row81及formula/cache在當時列為deferred，已由本輪JSON mapping／共用Python驗收解決。歷史RED缺證／remediation與本輪新guard RED分列，不冒稱原testfirst。

[契約](../../../contracts/school-teacher-teaching-ratio.contract.yaml)、[Persistence](../../../contracts/school-teacher-teaching-ratio-persistence.contract.yaml)、[A](gate-a-audit-2026-10-06.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收](acceptance-2026-10-06.md)、[封存](evidence/manifest.json)。
