# 研3工作紀錄

## 2026-10-04：Contract候選與來源盤點

使用者指定research worktree研3 migration，依四階段執行。已核對worktree、CHARTER／PRINCIPLES、現行research handoff與board、共用migration SOP及主worktree的identity更正；讀取legacy Form、mapping、domain及全表學校查詢。

17份獨立Excel均唯讀查驗，共982筆；3份完整11欄、14份缺代表單位。全17份七件數均可表示為Int32，numeric XML token沒有小數。來源路徑、SHA、表名、列數、header、七項合計與型別稽核保存於 [source-audit.json](source-audit.json)。

新增Contract 0.1.0候選、narrative、22項BDD與technical guards、root-cause／conditional-guardrail review。D01／D02／D03已提出使用者確認；尚未鎖版或授權實作。

文件一致性檢查通過：YAML可解析、七階段I/O相鄰一致、15個schema欄位、17筆來源記錄／982列、3個完整profile的原檔hash／筆數、相對連結及未核准狀態。`git diff --check` 通過；新文件未stage。未執行runtime build／tests、Roslyn、DB bootstrap或acceptance，未commit／push。

既有研2dirty檔及共同handoff保持不變。本輪後續入口為 [handoff.md](handoff.md)。

## 2026-10-05：新版來源與件數政策決策

D01由使用者指定先以115年新版為主，尚待來源路徑及交付／資料年度核對；舊17份僅保留歷史稽核。D02使用者核准無效件數整批拒絕：InvalidCount包含來源檔案、列、欄、原值，合法0保留，不寫artifact／DB或消耗sequence。明示取代Legacy解析失敗轉0；Contract候選升0.3.0並同步narrative、BDD B09–B11及交接。D03仍待決，Contract未鎖版，未開始runtime實作或宣稱RED/GREEN。

## 2026-10-05：採11410最新第三次與D03核准

使用者後續明示「就用114的，最新的」及「2採建議」，取代先前115尋檔未決；D01鎖定11410第三次两來源（資料年度113），D03新隔離identity/CP950/SIM核准，D02整批拒絕保持。已fresh重讀61/62列、七合計/原XML numeric tokens與hash，selected-source-audit.json記錄；原歷史audit及0.3候選保留。1.0.0候選取消會round真小數的G15，鎖numeric exact integer test與public完整issue欄位；待root Gate1，尚未新增runtime。

## 2026-10-05：四gate開發與來源相容性修訂

root核准Contract後鎖版，建立七階段stub、CLI與測試專案；build成功且有效RED 87fail/2controlpass。root Expected gate核准31types/7bindings後才填充；fresh Observed 324calls/0semantic/0drift與全文人工dispatch審查通過。原始件數採exact XML token、signed Int32、完整public位置diagnostic；SQL adapter先完整15欄schema再同交易序號missing/negative/capacity guard與bulk。

完整測試初綠後，以真Excel共享normalization发现高教434 numeric→inlineString，raw/座標完全相等但原承諾type一致不適用。停止於空DB/SEQ0，保存初始Contract/Expected/Observed及失敗證據；root核准1.0.1窄幅修訂，新增3例RED→92GREEN，只允許原numeric到同raw文字，原型別為唯一業務權威。Expected僅version/hash變更，最新observed-graph-amended2.json 326calls/0semantic/0drift，root-amendment-review.md通過。

修訂後完整.NET1918pass/1既有formal skip、Python435pass；新14361隔離容器與IPWEB_RESEARCH3_20261005以root審查SQL bootstrap一次，未執行04或後續reset。正式schema/reference未驗、SIM offline限定不變。驗收結果另見acceptance.md（完成後落位）。

最終root獨立驗收PASS：原XML→15欄5batch、七合計、D02/B25與rollback snapshots、live DB2150列/SEQ2150及20lock全吻合。shared-head.patch只含研3共同文件增量，dirty-protection基線其餘檔案不變；scoped commit交root，不自行stage/commit/push。

最新提交：`9aa327a43061d24cab7c11318b65aeecc6517d6d`，root最終獨立審查及scoped commit完成；詳見[提交紀錄](commit-receipt.md)。未push。
