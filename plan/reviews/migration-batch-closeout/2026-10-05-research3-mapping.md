# 研3 Legacy與CLI對照

| Legacy功能／來源 | 新CLI | 等價與已核准差異 |
| --- | --- | --- |
| ImportExcel/OpenData/Research/FrmSirdResearchAuthorization.cs | ResearchAuthorizationCommand、Importer | 一次匯入→單一七角色Seed pipeline；CLI入口research-authorization |
| ResearchAuthorizationFileMapping.cs | ReadSource/Validate/Rules | 十一欄header映射、原Excel cell provenance；原signed Int32與0保留 |
| ResearchAuthorization.cs 七件數項目 | ShapeTarget | 每來源列依七固定序展開，不group/distinct/fill；代表單位與來源年度不改 |
| ImportExcel/Public.cs GetUniversity | DapperResearchAuthorizationUniversityQueryService | 全SYS_B_UNIVERSITY三欄readonly materialized，無ACTIVE/OLD filter/order；原ID比較不補零、unknown '-' |
| 路徑來源判斷 | Rules | 高教/技專/統計處順序覆寫，預設空；不由正規化檔名推斷 |
| DataModel/audit | PrepareWrite/ResearchAuthorizationDataTable | 十五欄order/type/length/nullable；serial1/Y/N/Robot/trxserial1，單一batch clock |
| SYS_SEQ與BulkCopy | SqlResearchAuthorizationPersistence | DB-owned identity，SEQ_RPT業務key十六進位12碼；schema與序號guard後同一transaction allocation/bulk/commit |
| 非DB preview | JsonResearchAuthorizationPersistence | 新增明示JSON artifact，new-file collision guard、placeholder key/identity，不消耗sequence |

刻意差異：D02由使用者核准無效件數整批InvalidCount／exit2，取代legacy silent zero；精確original numeric lexeme不經G15/浮點捨入，structured來源檔/列/欄/raw；unsupported formula/error/date/boolean/merged/customformat拒絕；schema及CP950/序號容量提前guard。SQL交易使bulk失敗連sequence回滾，已真SQL證明。無web路由、分頁、下載或cache/mail遷移。

Contract1.0.1窄幅允許原numeric→normalizedtext raw相同；以original型別為權威。Expected types/bindings/edges不改。最新Observed **observed-graph-amended2.json**；舊圖及失敗圖保存過程不能混用。

本輪來源僅11410第三次高教/技專（資料年113）123列，其他歷史15來源未驗。正式schema/reference未驗；identity(101,3)/CP950/SIM113校是user核准offline overlay。root各gate／acceptance及delivery-files.json為scope/證據入口，root處理scoped stage與commit，禁止push。
