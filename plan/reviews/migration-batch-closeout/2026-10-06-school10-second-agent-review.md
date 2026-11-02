# 校10獨立審查結果

PASS。school_normalization實作，root獨立覆核。

- 29source snapshots與RED全部SHA核實，28 C# assertion RED＋1non-A v2 control PASS，13Python assertion RED；fill後各negative確實GREEN。
- JSON+共用Python固定14文字欄，學期constant、來源缺金額、原格presence分開記錄；A CLI固定reader，所有target要求profile。non-A暫保有效v2並pending。
- Root直接openpyxl重讀兩原件同預讀，獨立group並依Male/Female順序核13business欄、JSON ordinal/temporary key及SQL businesskey。higher-a67→134、人數13023/MOE244999844；technical-a73→146、人數12493；school dollar皆0。另直接XML逐header/data原格raw/type核對manifest，constant及missing理由符合。
- 兩profile JSON完整before/after相同；CHECK失敗及duplicate拒絕rows/SEQ完整回滾，retry成功，mixed新key＋舊key整批回滾。新庫1sentinel→281/SEQ281、identity707，失敗gap保留。
- Root親核5建庫SQL SHA，僅新庫create/seed；舊库現場1701/SEQ1701/identity4911，rows/SEQ與歷史封存完全一致，identity異於歷史4259原因未證實。歷史guard FAIL與現場baseline均保留；新庫建立及驗收後舊庫完整state不變。
- TRX3231 passed＋1既有未執行，Python673 testcase（645＋28subtests）全PASS；另3原件loss controls。freshgraph33types/7bindings/811calls/errors0。root另verify-only核runtime/assembly未變。

本次沿既有正式readonly schema快照建隔離庫，synthetic references；未連正式DB，不宣稱重演正式lookup。校11下一張；校3正式Issue327仍pending。
