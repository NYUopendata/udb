# 研3隔離 SQL render 審查

2026-10-05，root 核對 `/tmp/research3-bootstrap/bootstrap-summary.json` 與全部 SQL artifact SHA 一致，閱讀 00／02／03／90。十五欄符合 ERD；明示核准 overlay 為 RPT_SEQ IDENTITY(101,3) 與資料庫 Chinese_Taiwan_Stroke_CI_AS。113 個 source-derived SIM key，未殘留 UT key；一所 ACTIVE=N／IS_OLD=Y 用於驗證全表 lookup 不篩選。

當下 14361 無 listener；准僅於新 container `udb-acceptance-research3-20261005`／新庫 `IPWEB_RESEARCH3_20261005` 初始执行 00／01／02／03／90。02 有 DROP TABLE、03 有 reference DELETE，限初始建庫一次；不執行 04，不可在兩輪、故障回滾或重試間再執行 bootstrap。

原 renderer metadata 的 universityKeyPrefix=UT- 描述 overlay 前輸出；實際 03 與 offlineOverlay 使用 SIM。正式 metadata 與 reference 仍未查證，不可將此隔離 schema／模擬參照列為正式證據。
