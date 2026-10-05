# 校17 RED 與歷史補救

保留historical_sequence_gap：舊missing-type編譯失敗不是真assertionRED，未回填原testfirst。鎖三原test檔及16相關source/test snapshots，current13 control GREEN；隔離副本只重建可編譯boundary stub，13案例均xUnit assertionRED，build0/discovery0/test1。舊tests保持原SHA進行重建，current13 GREEN後才記remediation_red_green完成。新增SQLguard後舊fake只補metadata能力，原assertions完全相同，diff及SHA另存。

本輪78.NET（65unit/13functional）全xUnit assertionRED，11Python failure/0error；compiled optional request manifest API＋現有未具新guard實作做boundary。build0/discovery0/test1/完整IDs、messages、snapshotSHA、commands與五TRX位於封存gate-b-report.json及new-final/。初版78RED保留；final只補fake參數捕捉，不改assertion，以支援Dapper @TableName避免強迫字串SQL。Root親核後才fill。

Covered：ApplyEffect、originalpath/manifest SHA/bytecopy/symlink、JSON新路徑與requestprovider、雙表12/10schema/PK/identity1_1、last_value/terminal/0plan/capacity、不配置SEQ、CP950byte/roundtrip、decimal10,2、兩DataTable先materialize。原3test保barefile與course-network兼容。Focused91.NET+11Python GREEN，全套2864pass/1skip、511Python、真Roslyn46/7/559/0。首次E分類oracle mismatch不是RED，另保clarification與同庫resume。
