# 校16 Gate A：董事會成員三親等任職人數

root 已核可實質方案並指定 slash clock；僅來源／legacy／schema 提案，尚未落 contract、Expected 或 runtime。候選 CLI `member-of-the-board-relatives-by-blood`，沿既有 ApplyEffect 七角色，不使用 SysSequenceService。

## 來源與 grain

完整 path、SHA、逐格 facts 與十份候選 inventory 見 [來源 facts](source-facts-2026-10-06.json)。選擇各最新可直接符合第一 sheet 平面 profile 的原件，各整本独立交易，不互相合併／去重：

| Profile | 路徑摘要 | 原年度 | 資料列／欄 | 人數總和 |
|---|---|---|---|---|
| moe-113-hedb-flat | 11310/資訊公開/教育部/高教司/校16.私立學校董事會成員三親等於學校之任職情形-以「校」統計.xlsx | 113 | 43／6 | 34 |
| moe-114-mixed-flat | 11410/資訊公開/教育部/技職司/同名檔 | 114 | 60／6 | 151 |

兩檔學年度均來自每列原值，無學期；school/year 原粒度，各43與60 distinct school，union83。高教43列為一般大學34／宗教研修學院9；技職司目錄檔含一般大學17／宗教研修學院3／技專40，**不按目錄改分教育體系，不推測篩選或補年度**。source data_source 全 MOE 是 legacy batch command 固定值，不是 HEDB／TVEDB filename classification。

第一 physical sheet，六欄為學年度／設立別／學校類別／學校代碼／學校名稱／人數。設立別、類別與學校名稱不寫 target。真正 NPOI 2.7.0 zh-TW Formatter 對 openpyxl 630 格全相同，無公式／merged。高教年份及Count皆numeric，混合114有numeric與string（Count20numeric／40string）、學校代碼包含numeric，含 #,##0 樣式但本次值未產千分位字串；以NPOI formatted.Trim為準。

Normalizer保第一sheet字節copy、original path/SHA/normalized SHA manifest，明示兩profile。必需header學年度／學校代碼／人數，學校名稱可保留但無target含義；完整已選來源六欄，不新增欄／值。新版profile不接受多sheet內第二sheet「校16」或有title/公式的原始報表：本輪排除全部「(1階)／原-／原始資料」候選（第一sheet多為學校清單），以及11210、11310技職司等舊版本，不宣稱原始UI報表皆驗收。

## Legacy 必須保留的求值／過濾語意

Authority：FrmMemberOfTheBoardRelativeByBlood.cs、SirdMemberOfTheBoardRelativesByBlood 的 aggregate/entity/commands、Shared/AcademicYear.cs／UniversityInfo.cs／Count.cs、Queries/UniversityQueryService.cs。

1. first physical sheet、header Trim／cell DataFormatter.Trim，全 physical blank row停止。先完成一列 command 的物理欄讀取，再固定 **AcademicYear → UniversityInfo lookup → Count → IsValid filter**；不能提前 Count 驗證或把缺校當整本fail。結構驗證先於此業務求值，是新CLI明示邊界。
2. Year 使用原 `^\d+$` Regex 後 Int32.Parse；0可，前導零轉int，負號／正號不符，overflow throw；保持 .NET regex 的Unicode digit及末尾newline邊界後實際Parse結果，不改positiveyear規則。
3. UniversityInfo先Pad4（Form也Pad4，冪等），Find(id,false)：query先載 ACTIVE='Y' list、ORDER UNIVERSITY_ID，exact ID首筆；**不檢CURRENT**，不可沿校13CURRENT，也不是校14 Public unfiltered全部表。lookup結果保 raw UniversityKey、不Trim。Validate排除null/empty key及IsOld=true；whitespace key非empty不能當缺校。duplicates首筆若old即被filter，不改挑第二筆。University state不影響本sheet。
4. Count `Int32.TryParse`，bad／小數／comma／overflow／null→0，合法負值保留。Count.Validate **未被entity呼叫**；不能加入nonnegative／numeric-only blocking規則。即使大學最後被filter，lookup之後仍做Count转换；Year error在lookup前throw。
5. 每row有效性僅Year.Validate與University.Validate。missing／old／empty key row略過；新CLI以非阻擋診斷顯示被略過理由，保source row與輸出對應，不修改过滤判斷。整本全被filter合法0 rows，仍保已執行year/lookup順序與diagnostics。
6. 每批固定 DATA_SOURCE='MOE'、serial_number=1、active='N'、trx_user='Robot'、trx_user_serial_key=1。時計 **整批一次**，legacy IPEntities.GetSysDateTime whole-second yyyy/MM/dd HH:mm:ss，SQL VARCHAR(19)，JSON plan不含clock。

## Schema 與 identity overlay 提案（明示差異）

ERD：`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_member_of_the_board_relatives_by_blood.md`。10欄、5int／5varchar、全NOT NULL，lower_case欄名，單 rpt_seq PK：rpt_seq、serial_number、data_source(25)、year、university_key(25)、count、active(1)、trx_date(19)、trx_user(12)、trx_user_serial_key。**無HAVE_DATA、無businesskey、完全無SEQ_RPT配置／消耗**。

Legacy DataTable RPT_SEQ AutoIncrement0起，各批重新0..N−1；舊 TRX_USER_KEY 透過ordinal落到schema trx_user。新sharedBulk name-mapping要求本slice DataTable 直接用10個真lower_case欄名，trx_user明示映射，不能改sharedadapter或改DDL為trx_user_key。JSON9個plan欄（含local rpt_seq、不含trx_date），SQL10欄。

ERD DDL沒有identity資訊證據，若照nonidentity每批0寫入會撞單PK。本輪提請採 **synthetic identity(1,1) overlay**：JSON/DataTable保local RptSeq=0..N−1，default SqlBulkCopy沒有KeepIdentity，因此SQL生成獨立rpt_seq。這是驗收可重播的已揭露技術選擇，**不宣稱正式schema是identity，也不宣稱JSON local序號等於DB identity**；正式環境需另核metadata才可用。不得為此加global allocator、businesskey或reseed。

本slice SQL readiness須精確核10欄types/lengths/nullability/CP950、PK單rpt_seq、identity=true且seed1/increment1；nonidentity或其他identity設定failstop。varchar需真正CP950 byte長度與roundtrip，不能修原字；新slice沒有校15特殊字元例外。以sys.identity_columns.last_value（null表示尚未配置、下個是seed）計算下一identity與Int32容量，不用MAX(rpt_seq)推配置状态，既有值需正整數，long計capacity。空plan不配置identity、仍支持no-op commit，不消耗SEQ。terminal Int32Max可用，下一個有資料batch拒絕。

SQL bulk整本一交易，runtime不注入sequence allocator、不查SYS_SEQUENCE作業務配置。驗收runner只read before/after SEQ作不變證據。**SQL identity在真CHECK rollback後可能前進且不回復**：rollback必須rows/refs/SEQ完全恢復，但identity metadata可留下合法gap；保存before/failure/retry每次last_value，不宣稱identity也rollback，不reseed／reset補洞，retry依實際next identity。成功批以真DB identity與source row順序對照，不能用JSON local序號跨批識別row。

## 後續 gates／驗收計画

B鎖contract/Expected後stub+有效assertion RED涵蓋YearRegex/Parse與優先序、ACTIVElist／firstexact／notCURRENT／old filtering／rawkey、CountTryParse0與負數、allfiltered合法、固定MOE、不讀master/SEQ、batchclock、lowercase10schema/trx_user/name mapping、identitymetadata/capacity及本地vsSQL序號區分。Python profile bytecopy/manifest/sourcefacts；不製造歷史remediation。

CfocusedGREEN/fullsuite/真Roslyn對lockedExpected。D新14380隔離庫，bootstrap SQLmanifest先rootreview；83 synthetic university seeds含所需IsOld/state/queryjoin欄，正式reference未驗；無master/學制業務依賴。新庫先驗sharedBulk **不KeepIdentity**（給非預期local0仍SQL產identity）及metadata/readiness，SEQ保持起始值。D overlay明確標出identity是本次technicalfixture。

E兩原件分别normalized→JSON9→SQL10全欄與Count sums34/151，兩輪不reset、每profile真lateCHECK rollback/retry，identitygap如實記錄不reseed。before/after sentinel／schema／reference／SEQ/pins，整批單clock；另0plan SQL no-row／identity不動probe。root獨立原件oracle核查後才能closeout／scopedcommit。正式DB零連線，原件唯讀，不push。
