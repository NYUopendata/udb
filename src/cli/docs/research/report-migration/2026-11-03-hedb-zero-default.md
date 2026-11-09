# 高教四表缺值補零修正

依使用者「都使用零，並使用 try parse 修正匯入」授權，研6當期高教金額及學17、學19、教8高教人數解析失敗時補0並保留診斷。規則見 [本批核准契約](../../contracts/hedb-zero-default-20261103.yaml)。這是本批核准變更，不將Legacy所有表誤述為同一處置。

範圍：研6限定current（不補歷史學校）且HEDB，兩張學生表限定HEDB，教8限定current HEDB。數值0及有效正值保持，成功解析的負數仍按各表既有規則；年度、期間、學校、工作月數與分類驗證不放寬。研7與其他教職表未修改。

學生表在ApplyBusinessRules逐欄TryParse，補值記錄包含來源路徑、工作表、normalized列號、欄位、原值、補0及完整normalized標頭與原列。每次Import建立獨立context，最終outcome及JSON WritePlan含Warnings；後續階段失敗仍帶回已收集警告。正常0不生成警告。研6沿用既有警告管線，新增InvalidMoneyZeroed；教8沿用完整ProcessRow，current入口將警告列帶至預覽及最終成功／失敗JSON。原件回查與Excel由批次工具負責，不將normalized列號冒充最初來源列。

架構保持既有七階段；本次未變更SQL gateway、配號、交易、目標值精度或表結構；參照選擇另有下述本批必要修復。教8當期入口本來即為專用命令流程，不宣稱改為七階段。學17來源分項須先由本批Python按授權補值後聚合，原始逐格異動獨立留證；CLI僅收平面總數，不聲稱CLI直接處理原件分項。

RED：build與discovery成功，12指定案例全部執行，10個預期行為失敗、2個學19既有NULL/空白控制通過；主agent審查後才fill。原RED測試hash、4個實作snapshot hash、命令、log與TRX位於核准本機資料區`缺值補零修正/程式驗證`。

最終驗證：93 unit、11 functional、68 spin-out，合計172通過。涵蓋補值、溢位、負數不轉0、其他來源不放寬、完整警告列、成功／模擬Commit失敗保留以及同importer第二次乾淨匯入不殘留警告。CurrentTeacherPeriodTests的NULL拒收預期依本次授權改為ready/0/診斷。新增functional測試初次因測試用Resolver可見性編譯失敗，修正後通過，不計為有效RED。

本執行agent沒有寫正式DB、stage、commit或部署。真實原件逐列對帳、正式delta補匯及錯誤Excel交付由主agent另留證。本次未重跑隔離SQL回滾驗收；Commit失敗保留由模擬persistence驗證，正式交易實作未改。

主agent原件獨立oracle另查出研6delta校碼0007同名舊／新學校鍵並存，原FirstOrDefault可能選舊key。依主agent核准補充契約，current HEDB在既有ACTIVE=Y參照快照中選擇唯一非舊制key，同key重複join列去重，多key拒絕、無key拒絕，其他profile不改。新增2個有效RED（先old後new應選new、多current應拒絕）經主agent審查後填充；另測無current拒絕及歷史profile保留原選擇。參照查詢SQL未修改，不改已存資料。

教8補值後若其他欄位導致rejected，原本只保留拒絕原因會遺失補值警告；已合併兩者並以NULL人數加無效專兼任案例驗證。
