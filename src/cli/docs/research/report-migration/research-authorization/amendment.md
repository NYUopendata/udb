# 研3 provenance amendment 1.0.1

主agent核准窄幅修訂：shared normalizer 原 numeric XML v 逐字讀取並寫 inlineString，故選定高教真檔434件數格的type變更為正常承載。只允許 original numeric→normalized text 且raw逐字相同；反向仍拒絕。Rules永遠使用original type/raw，不變更InvalidCount政策，不改sharednormalizer。

舊Contract SHA `40e24bd3b16d2429f2d69767dfe412f9bd4d82b3be33d1626be1f540d5e303c6`；新SHA `32b6382b5434f7bf65d6e3feae734f0e26936d8232cb6bf28b9248dbca53b657`。旧Contract/Expected/Observed与前置失敗證據保存於history/2026-10-05-provenance-amendment/。Expected只更動contractVersion/contractSha256，types/bindings/edges內容完全相同。

新增3例RED：原numeric1.0→text1.0原拒絕、两種極小fraction原回SourceCellMismatch而非InvalidCount；89其他通過。RED `/tmp/research3-amend-red.log`。待fresh Observed與root複審。DB target仍空、SEQ0，未reset。

Root獨立ZIP/XML驗證 `/tmp/research3-root-xml-audit.py`／`.json`：技專682 cells/61 rows/0 type changes，高教693 cells/62 rows/434 numeric→text；兩份raw與座標集合完全相同，七合計維持原始audit值。

新增3例先RED（89 pass/3 fail），最小修正後92 pass `/tmp/research3-amend-green2.log`；中途Zip tuple命名編譯錯誤已修正，失敗log `/tmp/research3-amend-green.log`保留，不能作GREEN證據。Python oracle新增單向raw parity檢查，29 pass `/tmp/research3-python-amend.log`。bootstrap applied SQL與manifest皆未改，僅source-oracle.json更新contract binding，保留source-oracle-contract-1.0.0.json。
