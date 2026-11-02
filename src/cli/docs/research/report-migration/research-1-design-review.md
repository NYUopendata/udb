# 研1 遷移設計與 QA 審查

狀態：ROOT_REVIEW_PASS_WITH_CONDITIONS，離線驗收已通過，最終獨立 review 已 PASS_WITH_DISCLOSED_LIMITS。Root 已核准架構／12桶／負數 rounding／shared current 加 missing '-'／三 profile／identity overlay。正式基準為 contracts/research-industry-cooperative-research-project.contract.yaml v1.2.0（v1.0 與 v1.1 分別先鎖定及 Red，再依已核准修訂重跑）；114 項 University baseline 通過。完整測試及離線結果見 research-1-acceptance.md 與 architecture-review.md。

Root條件已鎖定：DataSource未知空字串、三if last-wins與normalized檔名不偽造來源；first physical all-blank終止，value Trim、DataFormatter未使用、CurrentCulture decimal、年度SQL int conversion及空numeric/缺header；shared baseline與真正dependency分開，simulated keys明示、formal NOT_RUN。各項須獨立回歸測試；未證實條件停該項。Root同意Red→fill→freshRoslyn，架構review前不fullgreen；DB/commit/push另待通知。

## Scope 與證據

Root在ReadSource provenance填充前另核v1.2：--manifest既有欄位必填，原始source及當前output hash核實後才lookup，分類用sourcePath完整路徑；來源不可讀fail，禁止未核portable fallback。父目錄token／missing manifest／source變更／output變更／hash前不lookup各測試分開。

Root於v1.0 compiled red之後、fill之前核准v1.1：lookup移ReadSource、Rules pure，接受query提早與error precedence差異，合法資料輸出／missing '-'／signed metrics不變。v1.0的27項stub red全失敗留存於/tmp/research-1-red，不當作v1.1結論；v1.1調整單目標測試再red。

本張僅遷移 `FrmSirdIndustryCooperativeResearchProject` 的研1 raw import；HEDB、TVEDB 共用單一 persistence boundary。研2 ratio／case view 為下一張來源及衍生關係審查，不新增第二份 raw insert。

既有證據：

- `ImportExcel/OpenData/Research/FrmSirdIndustryCooperativeResearchProject.cs`：Execute 配 SEQ_RPT、lookup、逐列 INSERT；CreateSql 未提供 RPT_SEQ。
- `Service/Research/IP_Web.Domain.Research/FileOperation/SirdIndustryCooperativeResearchProject/IndustryCooperativeResearchProjectFileMapping.cs`：4 required + 12 metrics，代表單位不可缺。
- `Service/Research/IP_Web.Domain.Research/Entities/SirdIndustryCooperativeResearchProject/Domain/IndustryCooperativeResearchProject.cs`：decimal 允許千分位、括號負數與 leading sign，AwayFromZero 四捨五入至整數。
- 同目錄 `ResearchProject.cs`：T/N、G/A/B/C/D/E1、E/A/B/D、O/A/B/D 共十二桶。
- `NegativeNumberVerfiedDomainEventHandler` 只產生診斷；form 並未因負數停止 Execute，不能把負數拒收當作既有規則。
- `Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT.md`：15 欄、NT decimal(12,0)、TRX_DATE varchar(19)、REPRESENTATIVE_UNIT nullable varchar(100)，RPT_SEQ PK 未列 identity。
- `shared-university-lookup.contract.yaml` v2.1：目前 shared current-school lookup 決策；新研究 caller 明示採用並記錄與舊 Public.GetUniversity 的差異，不新增歷史旁路。

## 預期架構

沿用 Seed 七階段及現有共用 workbook preprocessor，不新增替代 executor。Command 僅組合依賴；readonly XLSX DTO、來源粒度 business model、目標 persistence model 分開。

| 階段 | 職責 | 效果 |
| --- | --- | --- |
| ReadSource | 讀 normalized workbook、必要header防護、shared lookup readonly snapshot | workbook/query I/O |
| Validate | required header／source shape／target 選項結構 | pure |
| ApplyBusinessRules | 年度、school ID、decimal parser／rounding、12具名metrics，消費readonly snapshot | pure |
| ShapeTarget | 一來源展開12桶，保留代表單位與負數 | pure |
| PrepareWrite | schema 容量、audit clock、序號 placeholder、persistence projection | clock only |
| Commit | JSON artifact 或 MSSQL adapter；SEQ_RPT配號與bulk同transaction | persistence effect |
| ProjectResult | summary／stage trace | pure |

新 importer 候選名稱 `research-industry-cooperative-research-project`。JSON 要求 output；dry-run/mssql 組合在 source read 前拒絕。MSSQL RPT_SEQ 若 identity 由 DB 管理；業務 key 為 SEQ_RPT 12位大寫十六進位，serial=1，HAVE_DATA=Y、ACTIVE=N、Robot/1，時間字串19字。Missing school 在 legacy 是 `-`，候選沿用該缺值，不無聲skip或新加fail；驗收 fixture 完整性另行 fail，不能把缺seed当runtime成功。

## Root-cause / contract / test matrix

| 缺口 | Contract action | Test action |
| --- | --- | --- |
| 無研究CLI | 七階段入口／兩provider／trace | 端到端命令與fail-stop |
| 15／16欄與代表單位差異 | 先只接受16欄來源；早期版明列unsupported profile | missing代表單位失敗、來源checksum不變 |
| decimal負數及中點rounding | 保留legacy實際可寫值；decimal(12,0)容量 | +0.5/-0.5、括號、千分位、溢位各單一案例 |
| 輸出桶及T/N總經費易誤刪 | 12桶含T/N，ordered source row × bucket | 單列12桶 exact、zero及signed sums |
| legacy全校lookup vs current決策 | 共用QueryService；no result仍-，ambiguity失敗 | current／noncurrent／missing／duplicate各案例 |
| ERD無identity而INSERT省略 | 離線identity overlay另列；formal metadata未核實 | 非1起點／非1增量、兩轮＋rollback，禁止key反算 |
| 跨profile同表或重跑collision | 單adapter、同transaction配號 | no-reset兩輪及既有列exact保持 |

## Conditional guardrails

| Guardrail | 判定／理由 |
| --- | --- |
| Materialized header matrix | skip：選定三份均flat單列16欄；仍測header exact及禁未宣告data transform。合併workbook不可沿用此skip。 |
| Verification-only totals | skip：全校總經費明確持久化T/N，不是僅驗算總數。 |
| Derived companion summary | apply：研2共表view候選，不因summary workbook存在重複匯入。研2業務绑定仍待獨立review。 |
| Identifier/text parity | apply：school code沿共用UniversityCode；varchar代表單位檢查實體collation及fullvalue，不任意Unicode rewrite。 |
| Bootstrap config precedence | apply：專屬run dir/local override，驗DB_NAME、table empty、SEQ及reference snapshot。 |

## QA 與驗收計畫

先用新API缺失形成可解釋Red，不以只檢查檔案存在替代行為測試。每一測試單一行為：解析、rounding、十二桶順序、schema projection、lookup、dry-run無寫入、JSON完整值、錯誤映射分開。Technical guards另檢查七階段接線、model分離及pure/effect，不把C#細節放業務GWT。

實作後先 fresh Roslyn 檢查預期／實際圖、definitions、呼叫及effects，review後才fullgreen。隔離 SQL 需要 target、SYS_SEQ、SYS_B_UNIVERSITY及CURRENT view projection；shared baseline readiness與實際call-site分開。正式reference未核實，僅在核准fixture來源下離線驗收，保持formal NOT_RUN。

三候選workbook各直接讀source oracle核normalized值、完整JSON、SQL15欄、12桶numeric sums。HEDB與TVEDB同表累加亦需核；再次不reset重跑新增相同business列但技術keys不得collision。實際bulk失敗驗main列／SYS_SEQ全回滾，identity gaps不判錯；查無／歧義reference分別核runtime與fixture規則。原始三檔前後SHA一致。若改架構節點，重跑Roslyn。

## 未決事項

1. Shared current lookup + legacy missing `-`、signed metrics、三來源已獲 root 核准；最後實作／驗收獨立 review 已 PASS_WITH_DISCLOSED_LIMITS。
2. Formal RPT_SEQ metadata 未驗證；明列 identity(101,3) 離線 overlay 已核准並實查，不能冒稱 formal sign-off。
3. HEDB第二／三次值不同，不決定正式業務版本；此輪只以各自source exact驗證migration。
4. 研2只有已刪除具名輸出，其與derived view／彙總workbook的關係待下一張確認。
