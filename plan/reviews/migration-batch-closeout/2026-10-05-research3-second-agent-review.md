# 研3獨立 migration review

2026-10-05，由 root 審查 research7_migration agent 的研3交付。最終無阻擋 findings；離線範圍 PASS，正式 schema／reference 未驗證。

範圍為11410第三次技專／高教兩份來源、資料年度113，共123列。不是歷史17份全數驗收。逐 gate 審查記錄位於 research-authorization/root-*-review.md；原始型別承載差異曾阻擋真檔，經保留歷史、3例有效 RED、窄幅修正及 fresh Observed 複審後解除。Expected 僅更新 Contract metadata，結構未變。

root 直接閱讀 legacy form、ResearchAuthorization／AuthorizationItem／ResearchAuthorizationReport／FileMapping、Public.GetUniversity，以及新 command、七 stages、Importer／DI、contracts、lookup、JSON／SQL persistence、DataTable。來源grain與七組映射、全表lookup無filter／order、未知學校 dash、原年度／代表單位與 audit 常數均保留。使用者採納的差異為 InvalidCount 整批拒絕，取代舊 TryParse 失敗默認0；另外以header名稱綁定、DB-owned identity、同交易sequence容量guard與新artifact保護實現鎖定 Contract。

root 以自行撰寫的 ZIP/XML reader 從原Excel重算五批（兩輪及retry），未呼叫驗收工具的 source oracle／compare，逐筆十五欄一致。獨立結果見 `src/cli/docs/research/report-migration/research-authorization/root-acceptance-audit.json`。兩輪各861筆，retry427筆，加sentinel1筆最終2150筆；七measure合計與原始來源一致。

10次真CLI InvalidCount均exit2與原raw／row3／column11，before／after完整快照相同；3種sequence負向同樣零寫入。bulk CHECK真失敗後 target與reference／SYS_SEQ三份快照完全相同，identity增長5267→5273證明已到bulk；恢復constraint後retry成功，保留identity gap。五種schema負向已實測，恢復後metadata一致。

root 直接唯讀連線核對 container ID `2409023445d413f1016532dfdfd639c19731f245c3ccb8f904ccfe5bbe957198`、DB_NAME `IPWEB_RESEARCH3_20261005`，2150列与七個reference表逐列符合最終快照，SEQ2150；20檔execution lock現場SHA全部相同。原Excel SHA不變。SQL transport沿用受guard helper，但預期資料計算獨立。

驗證：修訂後完整.NET1918 pass／1既有formal lookup skip；Python435 pass；研3 92、研7控制79。Fresh Observed31 types／7 bindings／326 calls／0semantic／0drift。build／測試有既有warnings，不宣稱零warning。

剩餘限制：identity(101,3)、CP950及113所source-derived SIM reference僅核准offline overlay。正式metadata NOT_VERIFIED／reference NOT_RUN，正式資料到位仍需新隔離庫重播。保留研2dirty，限定研3與共享文件的研3增量提交；不push、不production寫入。

Scoped stage核對：71檔；5份共用文件由HEAD加研3增量入index，逐檔SHA符合shared-delta.json，28份其他dirty baseline不變。git diff --cached --check通過；core.hooksPath未設定且預設pre-commit不存在。coding commit generate／validate成功。
