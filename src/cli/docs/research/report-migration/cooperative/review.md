# 研7 Contract 與 QA 審查候選

研7為「學校合作企業新事業部門」。本候選1.0.0尚未鎖版；包括inventory全部14來源320列、111／112／113年，來源原檔唯讀，不代表正式發布版本。預設選第一physical sheet；明示sheet允許選其他同名原始/normalized sheet且須通過九欄驗證。本次14profile驗收只選首sheet；p05另有值相同第二sheet不重複驗收，不宣稱CLI禁止顯式選它。原檔SHA與逐欄儲存型態見source-audit.json：九欄，無merged／公式／boolean／error／date，金額皆整數。

## 來源與行為權威

同一legacy FrmSirdSpinOutAndCooperativeInfo.Execute使用CreateSpinOutAndCooperativeCommandHandler；九欄研7沒有Investment，handler因空值產category2與investment0。SirdSpinOutAndCooperativeInfo.Id固定year-MOE-r6-school-category，研7仍是r6且尾2。Form.FillInWithZero依原FileName.Contains(衍生企業)決定補零類別；14原檔均不含，固定113/category2。為避免未審混合輸入，新command拒絕研6十欄及含衍生企業原檔名；研6既有驗證仍拒絕九欄。

FillInWithZero依完整原檔dataSource，HEDB補EducationSystem非技專校院（含null），其他補技專校院；來源已存在同ID（不限年）就不補，snapshot重複ID保留FirstOrDefault且新增後不重補。DATA_SOURCE保留legacy regex最後命中優先，112技專檔名雖含高教仍由完整路徑技專命中覆蓋。UniversityQueryService僅ACTIVE=Y，保留old、非CURRENT及LEFT JOIN重複；共用DapperSpinOutUniversityQueryService正是這份SQL，不新增filter。

Count.FromString的Int32.TryParse失敗變0，負數保留；原Execute不呼叫Validate。金額沿Currency.Parse grammar，採台灣既有小數點/千分位Invariant解析，負值保留；warning記原row/year/code/header/raw，每cell一筆，後續parse/schema/commit失敗保留。未知學校以來源定位fail-before-write，不造key。金額超decimal(15,2)或非零第三位小數提前失敗，不隱含捨入；原320列不受影響。

ERD两表14／9欄為既有schema依據，legacy TRX_USER_KEY與ERD trx_user有差異，候選維持已實作共用adapter的trx_user=Robot。正式schema/identity/collation未查證；離線schema採明示parent(101,3)、child(1001,7)、CP950。這是模擬overlay，不升格正式DDL。每次主從單交易，append允許business id重複，SYS_SEQ不讀寫。

## 七角色共享設計

ReadSource重用SpinOutReadSourceStage（只做hash/原normalized cell相等、unsupported拒絕、readonly snapshot；沒有研6header硬編碼），回傳共用readonly SpinOutSource。新增四stage：CooperativeValidate→CooperativeValidated；CooperativeApplyBusinessRules→CooperativeRuled；CooperativeShapeTarget→CooperativeShaped；CooperativePrepareWrite→既有SpinOutWritePlan。Commit/ProjectResult重用既有SpinOut兩stage，ProjectResult無command/report id硬編碼。CooperativeImporter自有definition research.cooperative.import及per-import warning/context，單一TrackedPipelineExecutor。

新business Company不含Investment（研7無此來源語意），Shape保留category2標識，Prepare固定investment0/category2，sharedWritePlan是唯一持久化邊界。重用ISpinOutPersistence與JSON/SQL/DataTable/14+9models，無新增同表adapter；JSON artifact保留既有共表schema識別 ipweb.research.spin-out.persistence-artifact.v1，category2區分研7資料，不把schema字串當command身分；研6runtime檔案預計不改，僅Program加command routing、solution註冊新test project。Expected將納入共享節點及實際definition，不以類別命名判角色。

## QA、baseline與gate

現況無Cooperative command/importer；研7board為INVENTORIED_CLI_PENDING。先鎖contract才建骨架；新四Core與importer wiring有效RED，build必須成功，既有研6控制組GREEN。Expected從contract產生，root審查再填充。BDD見business.feature.md；technical guards覆蓋Seed七binding、單executor、pure stage無IO、source/business/persistence三模型、跨profile拒絕與warning lifetime。

| 缺口 | Contract action | Test action |
| --- | --- | --- |
| 研7無CLI | 七角色共享、獨立command | fresh skeleton build與行為RED |
| category2投影與補零 | investment0、r6尾2、fixed113 | 原列/補零、跨年、duplicate、null/old/非CURRENT |
| 數值與warning | Int32 fallback與decimal精確 | 邊界、逐cell warning與later failure |
| schema正式未核 | 明示ERD與離線overlay | sys.columns、DataTable、全欄、兩輪與真rollback |
| 共表風險 | 單一port/adapter | category1既有列不變、研6回歸 |

## 條件式守則

Materialized header matrix skip：14 flat九欄、無presentation transform。Verification-only totals skip：count/feedback是目標欄。Same-pipeline companion apply：一主四從同pipeline同transaction。Identifier/text apply：trim/PadLeft4與CP950容量。Run-dir/config apply：新隔離DB、明示override、DB_NAME/bootstrap空表驗證。

驗收以獨立reader重讀原Excel，比對normalized、JSON與SQL每欄／筆數／numeric sum；兩輪不reset，既有category1 sentinel保留；child真CHECK失敗後both rollback+retry。模擬reference為14來源ID聯集及缺校、inactive、old/nonCURRENT、null-type、duplicate join邊界；正式reference NOT_RUN，正式schema NOT_VERIFIED。
