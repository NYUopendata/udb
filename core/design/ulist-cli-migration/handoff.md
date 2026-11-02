# Handoff

## 當前邊界

整體目標active。I1～I4已完成：獨立.NET10、primitive／純規則、Python兩來源標準化與NULL清洗、CLI唯讀公函發送地比對、26表schema與交易配號底層。最新證據見[實作進度](implementation-progress.md)及[I4摘要](evidence/implementation-schema-key-allocation.json)。完整import寫入／錯誤Excel與另外三命令尚未完成，不可標整體完成。前一commit為`3b7202f0f`，本批SHA由git log取得。

最新不可退化條件：正式DB只允許唯讀取schema與基準，所有初始化、寫入、功能驗收只在獨立Docker容器。Python不做公函補值；CLI QueryService先找最新年度、再限定SECOND，缺SECOND不得回退舊年度；一次讀完整清單、記憶體比對。Python必須先去前後空白，再NULL→「-」，保留中間空白與原文。每校恰好一Y、其他N；無Y或多Y列整校問題。

原始資料13檔、12表的Python回放已通過，20項Python測試；.NET179項測試使用xUnit＋NSubstitute。校區容器驗收235列／149校：148校231列通過，元培TVEDB:5009的4列依使用者決定跳過公函自動補值，未核定Unresolved為0。另有3筆來源表示錯誤。這些資料問題要保留報告，不能改為0、猜Y、去重或漏列。

私有實測產物在`/tmp/ulist-acceptance-i2/normalized-trim`、`independent-verification-trim.json`、`latest-campus-baseline.json`及`campus-trim-approved-skip-comparison.json`；含來源資料，不得加入Git。舊normalized-v3/v4/v5及113基準屬中間證據，不作最新結果。

I4已取得26表415欄實體metadata、重建容器並回讀驗證。11項容器xUnit涵蓋配號並行／回滾／容量及精度／專長長度；不含完整import交易。numeric(18,0)實際SqlBulkCopy為1.25→1、1.50→2、-1.50→-2，後續結果必須保留原值及精度變化。SYS_SEQ配號保留Int32／12碼hex，需同連線外部交易；不是SQL SEQUENCE，沒有正式配號值快照。最新私有證據為`schema-write-final.json`及同名前綴TRX目錄；正常solution仍179個無DB測試，另11個容器測試不可相互替代。

## P6 QA審查結果

受審基準`c8bcbd6d5`。最新判定見[QA審查](qa-readiness-review.md)：有條件開始WI00及WI01明確的建置／primitive範圍；6項發現尚未關閉，未開始產品實作。先處理當批會用到的規則處置、sidecar／身份契約、提交狀態與具體案例，再進入對應寫入工作。

本次修正資源盤點認知：19表及書冊View已有ERD封存，但表DDL未帶IDENTITY，不能直接當完整實體相容證據。受審文件中的缺件描述保留供QA追溯，下一輪依QA-03／05修訂；不再要求提供已存在的View。

## P7 最新執行方向

使用者指定先達成邏輯與功能等價。下一輪先讀[等價優先原則](code-priority-decisions.md)：逐批對照legacy固定行為，已明確指定的調整逐項列例外；其他業務修正延後。QA缺口在對應功能實作前處理，不要求全部後續設計完成才開始第一批，不重新詢問已確認事項。P6審查commit為`e22d6267f`；本輪只更新方向與驗收基準，尚未實作產品。

## 下一步

1. 先讀[程式碼優先與已確認決定](code-priority-decisions.md)、[primitive設計](primitive-design.md)及[decisions.md](decisions.md)。文件只參考，不能以格式表的必填或排除覆蓋legacy執行程式。P4相反推論已撤回。
2. WI00／WI02的Python與追溯已完成，不重建。I4已補齊19目標表及7參照表schema／配號；繼續字典快照、批次ledger、全表reader／Application匯入流程與容器單一交易；將已完成公函QueryService結果接入候選資料，不能逐列存取DB。
3. Python標準化、Docker schema及兩來源各一校的WI04端到端完成後，再作WI05全量；先固定[acceptance-plan.md](acceptance-plan.md)的獨立expected。
4. 四命令固定為import、expertise-diff、create-material-view、creat-book，明示first／second／third；section與BatchId不同。每筆教師獨立、不去重、不建跨期人員主檔。
5. 教師差異直接比較基礎表與上一期公開baseline；已查程式未依賴Teacher Query。不要重新加入人工QC停用重建或校稿／正式選項gate。
6. 不分系0年限保留匯入issue；對外錯誤查詢另按Additional／系名／Comment篩選。不能改寫為匯入一律允許0。
7. 每批更新worklog／handoff、selective stage與atomic coding commit，不使用plan skill。

## 可重現的本輪檢查

```sh
python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes
git log --oneline -3 -- core/design/ulist-cli-migration
```

檢查通過：96筆來源hash（含4份下載原檔）、19表metadata、180個格式欄位映射、12張單列表頭、section契約、文件連結及64個planned CaseId。這是文件檢查；`evidence/document-validation.json`明示product_implementation_tested=false、docker_acceptance_executed=false。

## 優先補足的資源

- 受控DDL已完成26表；reference seeds與完整匯入結果仍待接線。小數及專長長度已有實體／容器證據，不能無聲捨入或截字。
- 技專單位類別缺值的實際reader行為；不得依格式猜類別或新增人員ID必填。
- 上一期公開baseline的實際年度、section與hash；WRONG期間映射。
- 已有[ULISTBOOK_UNIVERSITY_LIST封存](../../../Docs/ERD/IP_114_PRODUCTION/views/ULISTBOOK_UNIVERSITY_LIST.md)，待核對年度／section參數化及校序字典；GemBox版本／授權及中文字型環境另查。
- 115檔名格式仍是114.09.24內容，不能當作115學校清單已更新的證據。

以上屬查證工作，沒有重新開放已回答的業務決定。缺項只阻塞相依的產品驗收，不阻塞獨立工作。

## 保留與限制

- 實作已獲使用者「完成」指示；可修改規劃所列新CLI、Python、隔離Docker及必要獨立建置／測試。本批含上述範圍，未推送。正式DB僅可唯讀取schema與基準；功能驗收全部用容器。
- 保留既有`stash@{0}`、其他未追蹤測試、三份規格及`external/import/`。
- 下載原檔與連結在[format-reference.md](format-reference.md)，hash在`evidence/format-definition.json`；網路來源不修改。
- `/home/cys/external/plan-work`唯讀；不將教師資料列或憑證加入Git。
- 來源collector需要openpyxl／xlrd；盤點使用的xlrd在`/tmp/ulist-planning-python`。正式converter用明確profile，不沿用header heuristic。
- EDMX不是正式庫schema；已唯讀查過26表metadata、書冊View定義及校區基準，未查未封存排程；書冊仍須按QA-05參數化及驗收，不以Teacher Query公開View替代。
