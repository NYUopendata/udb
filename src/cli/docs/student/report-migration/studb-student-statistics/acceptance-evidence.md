# 在學生完整驗收

2026-10-01；source SHA/source-facts完整，147校×12原data cells逐列exact，唯一headerrename學校統計處代碼→學校代碼，literal sheet114明示yearmetadata，沒有syntheticYEAR。固定八code來源legacy實作、不查HEIP/GIVE_GEGREE、不使用模擬學位。

JSON1176／MSSQL1176→2352、八學位桶每桶294、source eight sums×2、全部13cols逐列、sequence2352、RptSeq0..2351、hexkeys1..2352、HaveDataY／ActiveN／Robot1／date19全PASS。零人數兩輪1062rows完整保留，school-major輸出保持source順序，不聚合／不跳零。學校keys依actualreference snapshot（149校seed涵蓋147source），不假設UNI-prefix作唯一oracle。

Actual failedBulk：兩輪後隔離target WITHNOCHECK暫加ACTIVE=Y的CHECK，newActiveN bulk被CheckConstraints拒絕，CLIexit2；target及SEQ保持2352／MaxRptSeq2351，finally移除constraint。JSON對DB/SEQ無副作用。schema13columns ERD/DataModel/DataTable/actualDB順序、型别、nullable、length完全一致。

QA三項補明後validred31cases（25unit/2integration/4functional）、oracle3red；填充後先Roslyn9checks PASS再完整CLI706含analyzer9／Python82／build0error。initialconstructorcompileerror已修正、不當red證據；converterquotes/hex/blankmissing、school-major兩不同school逐列、laterrow末欄bad0commit皆covered。既有sequenceport修正legacyRptSeqbatch0 PKcollide已於contract明示。

Roslyn37Seedpaths／259bindings與main11／77為接線事實，其他舊slice未因此宣稱業務role全審。No newhelper/engine/query，Apply只schoolDTO+8counts，Shape展八target，Prepare單plan、Commit既有SEQ/Bulk同transaction。

正式SQL到位仍以新container/newDB按[重播流程](real-schema-replay.md)重驗13schema與actualschoolkeys／source/数值/zero/sequence/rollback；當前真實source acceptance，無學位模擬。Raw/temp/credential保留本地不提交；rootlegacyLinuxhook限制見COE，不宣稱legacyfullsolution／remoteCI。Finalreview PASS。

完整實作與finalreview commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa`，未push。
