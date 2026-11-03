# 教1-5 契約與來源差異候選

純legacy degree規則17案真RED經root批准後fill，17案與全Python278 GREEN；root另獨立17案PASS。使用者已裁定以整合數據為基準，限定STAT `1-5` 摘要比較投影；新裁定的3案RED→GREEN及正式參照快照全來源驗收見[驗收結果](formal-acceptance-2026-10-07.json)。沿已提交共用raw與教1-3分類函式，不新增writer或把summary當第二份raw匯入。下文保留裁定前候選推導供追溯；目前權威為[正式契約](../../../contracts/teacher-prepared-degree.contract.yaml)。

## Legacy 與標籤差異

`Education.cs:26-50` 映射博士D、碩士M、學士B、副學士B1、其他O，其他label預設空字串。雖有Validate宣告，`FrmStatTeacherIntegation.cs:250-252` 的實際來源累積直接Execute，`:78`寫Education.Id而未Validate。新CLI已交付相同mapping。本次不是更改legacy unknown政策。

原Degree VIEW把EDUCATION命名DEGREE，CASE顯示M/D/B/B1對應中文，ELSE皆其他。分組同時保留DEGREE與DEGREE_NAME：空碼unknown與O雖顯示同樣「其他」，仍是不同group，不可按顯示名稱合併。consumer有DegreeList篩選，排序仍YEAR/UNIVERSITY_ID，不改ACTIVE或參照關聯。

來源raw17欄第13欄、技職回填與legacy definition皆用「副學士」；STAT1-5用了「專科」。原檔sha已重核：raw31ec9f…50aa6、STAT9884ff…0507、techd4742f…886c（完整hash見契約）。STAT477×74中有效471×68=32028格；直接比有49差異及49未涵蓋raw buckets，全屬專科/副學士命名。只作候選試算的單一label對照後0差異/0未涵蓋，共35summary列、49nonzero buckets、54人。技職455×21中426×14=5964格直接相符。raw按學位分類777groups、每批41649。

提案A：只在這個STAT source profile驗收比較記錄「專科↔副學士」label對照，原資料與CLI mapping不改（raw「專科」仍unknown空碼），以完整32028格及54人核證。提案B：未核准前保留STAT來源parity阻擋，技職相符不替代STAT。未獲root mapping gate前不將A當正式business authority。

## QA 候選

| ID | 規則 | 單目標預期 |
|---|---|---|
| D01 | 五種標準degree label | 參數化各自D/M/B/B1/O，14numeric不變 |
| D02 | 同校編制不同degree | 分組不混合 |
| D03 | 專科/unknown/空label（raw） | 全合併空degree，不能偷加專科→B1 |
| D04 | 明確其他與unknown | O與空碼兩group，不能因顯示同名合併 |
| D05 | 13桶各1＋unknown rank99 | 全14numeric、TOTAL13 |
| D06 | Full正例＋同/異degree Part高count | 僅Fullgroup/count，reject-all不假通過 |
| D07 | 編制/年度/帶符號校碼 | identity各自保留、PadLeft字面 |
| D08 | unknown rank Full | 零group仍帶degree |
| D09 | 2/16/18欄 | age-independent exact17 guard先於degree索引，ValueError |
| D10 | unknown appointment Full | 既有oracle domain ValueError |
| D11 | immutable rows＋輸出正例 | 來源不改且結果正確 |

原SQL另設八案typed CTE：教1-3既有六種參照關聯＋unknown空degree顯示其他＋O/空同名兩組。保留原SELECT只替四來源identifier，collation/type對sys.columns；EDUCATION varchar(5) NOT NULL，NULL不作真source宣稱。原view27欄及實catalog名/序別皆驗，777×14=10878numeric、×13=10101metadata。五表hash不變，沿兩批總83298不重匯。正式reference/schema metadata未驗。
