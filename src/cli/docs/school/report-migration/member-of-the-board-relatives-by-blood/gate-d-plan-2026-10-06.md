# 校16 Gate D：新隔離驗收庫計畫

待 root 核可；尚未建立容器／連庫。C focused 106 .NET + 9 Python GREEN；全套 .NET 2786 passed / 1 existing skip，Python main472 + subtests28 = JUnit500 passed。真 Roslyn collect→ExecutionScanner→locked Expected 另附最終報告。

- 唯一 endpoint `127.0.0.1,14380`；新 container `udb-acceptance-school16-20261006`，新 DB `IPWEB_SCHOOL16_20261006`。既有庫不 reset、不套用任何 SQL。
- Bootstrap manifest `/tmp/udb-school16-evidence/bootstrap-reviewed/bootstrap-summary.json`，SHA `1a5714d83f8ef8d5671882a228a436a346ef2241db06a91d9486dd32f1dd255a`，逐檔 SHA 同內。只執行 00／01／02／03／90 各一次，不執行 04。02 的 DROP 只允許全新空庫第一次。
- 10欄 lower_case、5int／5CP950 varchar／全 NOT NULL／單 rpt_seq PK。02 只加入已核 **synthetic IDENTITY(1,1)**，更新manifest hash並保留ERD來源SHA，不改正式ERD。正式metadata未驗，nonidentity target不支援；不得稱正式表identity已證明。
- 83 synthetic school refs：ACTIVE Y、IsOld N，以及現成 material/combo joins；來源union43+60−20=83。synthetic CURRENT值不代表runtime要求CURRENT。本slice不查master；shared bootstrap要求的113/1=UNUSED1131僅unusedseed，不推原件學期。SYS_SEQ維持seed0，只由runner唯讀核對，runtime零配置。
- 兩平面原件normalized bytecopy：hedb11343列/sum34；mixed11460列/sum151。另獨立`all-filtered-synthetic`一列year113/id9999/count bad，沒有新增reference，專測missing校與Count fallback0後合法空plan。此檔非正式來源。

## 操作與 evidence

1. 啟用上述新庫前先核manifest所有SQL SHA、boundary與CLI assembly path。bootstrap後先保存target空列、identity last_value=null、SEQ0與schema。
2. [identity probe](reproduce/identity-probe/Program.cs) 真 shared `SqlAccountingDbContext.BulkInsert` 僅寫私有 `#School16IdentityProbe`：supplied0／999應產SQL1／2，證明default no KeepIdentity。私有env固定endpoint/database；dispose rollback temp table。前後正式target rows／identity／SEQ必須完全不變；stdout與exit完整保存。不是正式identity metadata驗證。
3. [runner](../../../../tools/acceptance/school_member_of_the_board_relatives_by_blood_acceptance.py) 單次插入synthetic sentinel（自動identity1），不更新SEQ。CLI所有reference env pin至此新DB，logs不含credential。原件JSON9 localRpt0..N−1與SQL10 generated identity分開核對。
4. 各原件JSON輸出且DB不變，再兩輪noreset append（43+60各兩次）；逐欄／原年度／人數sums／batch單時計`yyyy/MM/dd HH:mm:ss`／既有sentinel保存。
5. 每profile對預期最後source row identity加late真CHECK；失敗rows與SEQ必須原樣、identity可前進，保存before/failure/afterdrop/retry snapshots，**不reseed／reset補洞**。移除constraint後同庫retry。下次起值讀真sys.identity_columns.last_value，不從MAX(rpt_seq)推配置。
6. 空plan同庫SQL，保存before/after identity／SEQ／rows完全不變、diagnostics原stdout。對原件、全部refs、schema、PK再次核對不變。預期成功資料列1 sentinel+3×103=310；最終identity包含實際rollback gap，不能預先假設等310。SEQ全程0。
7. root獨立原件oracle核完E才closeout／封存／scopedcommit。完成hash/clean回報後停exact container保留資料，不push。
