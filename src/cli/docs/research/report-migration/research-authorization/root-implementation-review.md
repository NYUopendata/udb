# 研3 Implementation 與 Observed 審查

2026-10-05，root 判定 Gate3 PASS，准執行完整 GREEN 與新隔離 SQL 驗收；本判定不是資料驗收完成。

直接閱讀七 stage（含 numeric lexeme 私有 helper）、Importer／diagnostic state、command composition root、lookup、兩個 persistence adapter、DataTable 與 contracts。Rules／Shape 無檔案或資料庫副作用；每次 Import 獨立診斷，InvalidCount 保留原字串與實體座標。精確數值採十進位係數與 scale 驗證，未經浮點四捨五入後冒充整數。

SQL adapter 在同一 context transaction 中先驗十五欄 schema／CP950／DB-owned identity，再鎖定檢查 SEQ_RPT 存在、非負與 Int32 容量，呼叫既有 allocator、bulk、commit。JSON 只建立新 artifact 並保護來源路徑。動態 dispatch 以 command／DI／port 全文確認，結構 graph 不單獨證明交易效果。

Fresh MSBuild／Roslyn Observed：31 types、7 bindings、324 calls、0 semantic error、0 drift；targeted build 成功。root 現場 SHA 核對 Contract `40e24bd3b16d2429f2d69767dfe412f9bd4d82b3be33d1626be1f540d5e303c6` 與 Expected `c265ad1219bdef81823df2d701f9d80cf600739278727e7c724dc5fa539ca33f` 維持。

尚須實證：完整測試；11410 第三次兩個來源（資料年度113）各兩輪不重設；逐欄／筆數／七 measure 合計；實際 CLI InvalidCount 結構錯誤及零寫入；missing／negative／exhausted sequence 拒絕；bulk 真失敗後 target／SYS_SEQ 回滾與重試。正式 schema／reference 未查證，隔離 identity／collation overlay 與 SIM lookup 不得標示為正式證據。
