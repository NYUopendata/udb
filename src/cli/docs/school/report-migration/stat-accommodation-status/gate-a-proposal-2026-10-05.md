# 校8／9現行契約與新版SOP補驗提案

本group共用既有 `student-stat-accommodation-status import`、contract 0.3.0及2026-10-02 role amendment，不另造importer。現行權威、原legacy與歷史證據分開；本輪source facts見source-facts-2026-10-05.json。TO平台原件現位於/home/cys/external/plan-work，SHA91d333b6f64e07ea3e9817daab3d364fefd6f154b4e2ac3b829d6eb5ed1c2045與舊來源相同；校8尾空白sheet166列（grade N）、校9 163列（grade1），114/1，共329。兩profile皆17欄、0缺值/formula，學校144/143，各22/21縣市。其他來源不納入。

## 已核行為及可重用部分

現行normalizer五列mergedheader→17flat欄，config中兩個明確mapping；metadata semester1與grade N/1來自核准契約及既有flat來源全329投影對照。重用原normalizer/config，重新pin manifest/SHA及逐17欄projection，不重寫引擎。numeric存在自訂零顯示「-」與兩位percent；本輪重驗資料值與legacy TryParse0、ShapeRound4語意，不宣稱numeric字串與NPOI顯示全相同。

現行七stage：Read Effect讀normalized；Validate Pure檢header/cell/profile；Apply Effect先跨profile rawyear/semester與positive year prescan再reference lookup及每cell parse；Shape Pure保一列一target、Round4AwayFromZero及decimal10,4容量；Prepare Pure做一個combined plan；Commit Effect一次transaction；Project Pure。Apply lookup是已核role amendment，不搬到Read改錯誤優先序。保留同校多校區/縣市、不dedup、7int與1decimal四flags/TryParse0、CurrentCulture、source percent不除100/不重算。STAT固定override、JSON placeholder皆保現行。

University採現行shared v3 ACTIVE=Y／nonold／QuerySingle及LegacyUniversityKeyResolver，這是現行核准行為，與Public.GetUniversityKey unfiltered首筆不同，本輪不回退校7query。Master ACTIVE Y/year/semester TOP1無order、missing fail；county Regex Unicode Nd/hyphen→Trim、CITY/name TOP1無ACTIVE、ID不Trim/missing空。所有JSON查詢僅指新isolated DB。

## 缺口與本輪契約amendment候選

歷史ERD STAT_ACCOMMODATION_STATUS 21欄，decimal RESIDENCE_PERCENT(10,4) notnull，COUNTY_ID/GRADE/OUTSIDE男女nullable，RPT_SEQ int PK；formal identity沒有現行權威。現行已核key hex−1→nonnegative Int32，合法key1..2147483648，不改成DB identity。本輪離線採nonidentity overlay，明示不能代表正式metadata。

Sql writer目前在任何target metadata或NOW/MAX檢查前配置SEQ，缺schema guard與role amendment記載的NOW_VALUE > MAX(target RPT_SEQ) readiness。新增純驗證以外的最小adapter改動：explicit Mssql/nonpreview guard→同transaction讀21欄type/length/nullability/decimal precision/scale/PK/nonidentity exact guard→UPDLOCK SEQ當前值及targetMAX readiness，不MAX修復→容量/配置數guard→原checked hex−1 materialize全部DataTable→一次Bulk/Commit。保留scalar NOW int domain／原allocator，不擴張SEQ儲存格式。新行為需本輪有效assertion RED先行。JSON現有writePlan不含TRX_DATE，保持artifact形狀；JSON比較既有20項plan映射，SQL另驗21欄含batch clock。若JSON保護須強化另提出增量，先不擴本scope。

## 新版SOP與歷史RED缺口

historical_sequence_gap：舊compiled-red.json只保36case結果（27assertion red/9controls）及/tmp TRX SHA，未找到對應stub/test實體snapshot與完整命令/build/discovery/raw logs；2026-10-01最初stage RED同樣只有彙整。不得標本輪原test-first通過。本輪將現行鎖定behavior tests在隔離副本以可編譯stub重建完整assertion RED、留完整source snapshots/SHA/build/discovery/log/process exit/TRX，root review後在現行實作跑GREEN；標remediation_red_green。舊9controls作control保留，不硬稱RED。新增schema/readiness等行為在本工作樹做本輪有效RED→fill→GREEN。

依現行七stage及effect邊界另鎖Expected（承認Apply Effect），真Roslyn Observed比較；不以Observed回寫Expected。既有compiled facts只作歷史證據，不替代本轮C。

## 驗收與交付

D新school89 loopback DB與synthetic school/master/county seeds；先呈SQL/root review，禁止正式DB、舊DB reset。預置sentinel RPT_SEQ=0/業務key1與NOW=1，使NOW>MAX成立。combined JSON329及各profile JSON166/163零DB寫入；連續兩輪combined329不reset；combined late-profile CHECK失敗證明第一profile也rollback，再retry329；各profile分別真CHECKrollback/retry166/163，既存rows/SEQ不變。原件逐17欄normalized、JSON20plan欄與SQL21欄、8numeric totals/grade-county buckets、key與clock、schema/ref前後都需root独立review。

Group同boundary可一commit更新校8與校9兩清單，完成後等root再派校10/11。未push、不正式發布。
