# 一覽表獨立 CLI 遷移規劃

狀態：規劃交付完成；產品已驗至DOCX內容，PMingLiU 6.90已下載並確認可用，逐頁版面尚待驗收。已完成獨立CLI基礎、Python清洗、CLI校區比對、26表schema／配號及完整import validate／commit／錯誤Excel／重送恢復；全部來源已在容器提交並核對。expertise-diff已完成比較、QC交易與報告恢復；create-material-view已完成教師查詢產製及恢復，creat-book已實際產出完整DOCX並核對內容，實際字型與逐頁渲染尚未驗收。
分支：`docs/ulist-cli-migration-plan`；來源基準：`1bc147c40`。

將高教與技專原始 Excel 先轉成一致的匯入活頁簿，再由獨立建置的一覽表 CLI 匯入、回報錯誤、比對教師專長、建立教師查詢資料及產製書冊。

**先達成邏輯與功能等價；規則以程式碼為主，文件僅參考，已明確指定的調整另列例外。** 最新決定及查核見 [程式碼優先與六項決定](code-priority-decisions.md)。

**目前QA（I36）：70個案例已逐項對照，68項已證、1項部分、1項未證；完整驗收尚未完成。** 見[案例與證據](qa-case-evidence.md)。原[QA準備度審查](qa-readiness-review.md)保留為P6歷史紀錄，六項發現的最新處置另列於案例對照。

I36完成全部欄位HTML編碼拒絕，依核定補齊完整編碼；435一般／96容器測試通過，包含Python合成Excel至真正CLI驗證、提交與重送。詳[規則契約](html-encoding.md)及[I36證據](evidence/implementation-html-encoding-i36.json)。

I35完成學校本身為學院時兩欄須填「無」的檢查，沿用舊校名分類並保留原值；415一般／95容器測試通過，詳[I35證據](evidence/implementation-college-school-i35.json)。

I34完成每校至少一名師資檢查，彙整三路正常Teacher、跨校與來源隔離，403一般／90容器測試通過；詳[I34證據](evidence/implementation-university-teacher-i34.json)。

I32依使用者核定修正院主管檢查：院內有未停招學系、非不分院且無院主管即報錯，與系主管缺漏無關。394一般／85容器測試通過，詳[I32證據](evidence/implementation-college-manager-i32.json)。

I30依使用者核定加入「每校至少一個校本部」有效檢查，規則為`MainCampusCanNotBeEmpty.Apply`（UL-R04）；實作與驗證範圍見[本批證據](evidence/implementation-main-campus-i30.json)。

I37（2026-11-03）：使用者指定將剩餘三組規則暫時擱置，已記錄於[ULIST-DEFERRED-01](../../../external/issues/ulist-all-departments-not-recruiting-issue.md)、[ULIST-DEFERRED-02](../../../external/issues/ulist-administrative-manager-count-issue.md)、[ULIST-DEFERRED-03](../../../external/issues/ulist-failed-teachers-mandatory-review-issue.md)。保留未完成狀態，待使用者明確指示才恢復；QA-01、B07／B09與最新全量回放不在本次擱置範圍。

I38（2026-11-03）：獨立行政檢核Excel命令已記錄為[ULIST-REPORT-01](../../../external/issues/ulist-error-report-command-inventory-issue.md)，狀態needs_inventory。先完整盤點舊查詢、工作表／欄位、分檔及新版拒絕來源，再設計與實作；export-errors僅為暫定名稱，目前匯入結果Excel尚未等同舊行政報表。

I39（2026-11-03）：已完成[行政錯誤輸出盤點與設計](error-export.md)，追到16種報表、214個欄位位置及原SQL；正式庫僅唯讀取得缺少5表共64欄metadata。舊版分校／彙總只處理高教，技專範圍已詢問；新版query、拒絕來源補充與真正CLI驗收仍待完成。

I40（2026-11-03）：[報表欄位契約與Excel輸出器](error-export.md)完成；16種／214欄由test-only原模型逐欄比對，459一般測試（新增24項）、Release build／publish通過。query、批次隔離、補充拒絕報表、分檔與export-errors入口尚未實作；本批未跑DB／容器驗收，技專分校範圍仍待使用者答覆。見[I40證據](evidence/implementation-error-workbook-i40.json)。

I41（2026-11-03）：使用者核定兩來源都輸出分校／彙總／內部報表；獨立`export-errors`已接通一次唯讀批次查詢、16種舊欄位報表及補充來源／拒絕原值／封存網址報表。463一般／100新容器測試通過，真正CLI以唯讀帳號匯出，資料庫hash及HTTP請求數不變。詳[命令與驗收](error-export.md)、[證據](evidence/implementation-error-export-i41.json)。最新13檔149校全量回放尚未重跑。

I42（2026-11-03）：使用者確認維持SELECTION的年度／學期／section／來源欄位後，已建立[三張批次核心表建表SQL與SOP](../../operations/database/ulist/README.md)。不修改業務表、不整併錯誤表；核心DDL與既有schema一致，正式資料庫未建表或變更。

I42驗收完成：463一般／103新容器測試通過，Release build／publish零警告錯誤。交付的唯讀檢視SQL實跑確認22欄、8個主鍵欄位、2個FK；建表中途失敗及衝突物件保護通過，容器移除已驗證。詳[I42證據](evidence/implementation-batch-core-i42.json)。

I43（2026-11-03）：完成指定批次`remove`／`approve`，只需batch、mode及connection-env；年度／學期／section讀取批次主檔。使用者核定approve正常業務與目前選定教師整理資料，WRONG／錯誤／QC／CHECK_STATUS不變。新增操作收據表，原三張核心表不變；詳[批次命令與DDL](batch-lifecycle.md)。472一般／119新容器測試通過，Release build／publish零警告錯誤，容器移除已驗證，正式DB未存取。見[I43證據](evidence/implementation-batch-lifecycle-i43.json)。

I44（2026-11-03）：使用者指定本機部署，已安裝`/home/cys/.local/bin/ulist`，PATH可直接呼叫。`/home/cys/.local/share/udb/ulist/current`指向`releases/c5339927c95ca787f07aff1e42d11fe811c73861`；版本化目錄保留deployment.json及全部檔案hash。主程式與I43容器驗收hash相同；62個產物hash、七命令help及七項缺參數拒絕皆由工作樹外驗證。產品程式未改，未重跑一般／容器全套測試，沿用I43證據；正式DB未存取、未建表，未設定連線。詳[本機部署證據](evidence/deployment-local-i44.json)。

## 使用者已指定的範圍

- Python 統一兩種來源；每張標準資料表只有第 1 列標題，第 2 列起為資料，欄名與順序一致。
- CLI 與目前資訊公開 `src/cli/` 分開 solution、建置、測試與發佈。
- 原四個命令：`import`、`expertise-diff`、`create-material-view`、`creat-book`；I41新增獨立`export-errors`，I43新增`remove`與`approve`。保留使用者指定的 `creat-book` 拼字。
- 固定欄位規格使用共用、不可變的class primitive參考型別；各角色業務規則分開。
- 重要業務判斷具名且可獨立測試，例如 `DepartmentManagerCanNotBeEmpty.Apply`。
- 從 `plan-work` 原始資料走完整驗收；以受控 CREATE TABLE／參照資料建立可拋棄 Docker SQL Server。
- 每個完成邊界更新 worklog、handoff 並作原子提交。不使用 plan skill 或其狀態管理。

## 下載的格式與說明

- [115學年度匯入格式.xls](references/openinfo/115學年度大專校院一覽表匯入格式.xls)
- [114學年度匯入格式.xls](references/openinfo/114學年度大專校院一覽表匯入格式.xls)
- [書冊產出注意事項.docx](references/openinfo/一覽表書冊產出注意事項.docx)
- [書面格式調整.docx](references/openinfo/一覽表書面格式調整.docx)

115檔名的內容仍為114.09.24版，與114檔案SHA-256相同；版本判讀、已確定規則及規格衝突見 [格式分析](format-reference.md)。

字型資源已於I29下載至本機，來源、版本、hash及渲染環境設定見[下載證據](evidence/font-resource-download-i29.json)與[交接文件](handoff.md)。字型可用不代表B07／B09逐頁驗收已完成。

## 導覽

| 文件 | 用途 |
|---|---|
| [行政錯誤輸出](error-export.md) | 16種報表／214欄、原SQL、來源缺口及獨立命令驗收設計 |
| [獨立建置驗收](evidence/implementation-independent-build.json) | 兩套CLI分別建置／publish、命令參數修正與測試證據 |
| [最新業務規則比對](business-rule-review-i33.md) | I33建立、I37更新12組規則：9組已有實作、3組依使用者指示暫時擱置，另列4件驗收收尾 |
| [implementation-progress.md](implementation-progress.md) | 實作批次、實測範圍、剩餘工作及重現命令 |
| [campus-enrichment.md](campus-enrichment.md) | 校區人工補值、實際欄名及上一期baseline查證 |
| [Python轉換器](../../../tools/ulist-normalize/README.md) | 兩來源profile、NULL清洗、產物與獨立逐格回放 |
| [qa-readiness-review.md](qa-readiness-review.md) | 可實作範圍、6項缺口、逐項解除條件與新發現的DDL／View證據 |
| [qa-case-evidence.md](qa-case-evidence.md) | 70案例實際斷言、執行證據、2項尚未完整證明的情境及六項QA處置 |
| [code-priority-decisions.md](code-priority-decisions.md) | 六項已確認決定、Teacher Query／差異實際流程、不分系0年限與撤回推論 |
| [format-reference.md](format-reference.md) | OpenInfo最新年度格式、原檔下載連結、規則與版本差異 |
| [legacy-analysis.md](legacy-analysis.md) | 舊流程、可沿用規則與不能直接沿用的行為 |
| [source-standard.md](source-standard.md) | 兩來源轉換規則、單列表頭與來源對帳 |
| [standard-columns.md](standard-columns.md) | 12 張標準工作表完整欄名順序 |
| [schema-and-database.md](schema-and-database.md) | 19 表schema差異、關聯與Docker建置設計 |
| [primitive-design.md](primitive-design.md) | 參考型別primitive、Shared／legacy對照、共用欄位驗證與測試 |
| [architecture.md](architecture.md) | 獨立建置、邊界契約、具名規則與交易 |
| [commit-network-acceptance.md](commit-network-acceptance.md) | 三個寫入store在COMMIT真實TCP斷線下的恢復與未知狀態驗收 |
| [import-field-equivalence.md](import-field-equivalence.md) | 原Reader／AppService／DataTable欄位對照與全量容器逐值驗收 |
| [import-quality-equivalence.md](import-quality-equivalence.md) | 原Form逐校品質迴圈、核定格式差異與181筆錯誤的獨立容器核對 |
| [command-sequence-acceptance.md](command-sequence-acceptance.md) | 原始清洗套件、同容器四命令至完整DOCX內容、故障重試及跨命令重送驗收 |
| [import-commit.md](import-commit.md) | 匯入交易、五表ledger、重送／替換及結果恢復 |
| [expertise-diff.md](expertise-diff.md) | 教師專長SQL比較語意、QC交易、報告恢復與實測證據 |
| [teacher-material.md](teacher-material.md) | 教師查詢三路資格、產製交易、21欄原SQL對照與恢復 |
| [reference-unicode-correction.md](reference-unicode-correction.md) | Big5參照匯出修正與歷史容器fixture限制 |
| [書冊元件相容性](book-renderer-compatibility.md) | 舊元件私人研究及OpenXML替換依據 |
| [book.md](book.md) | 書冊原SQL／完整DOCX等價、快照修正與字型／版面待驗收範圍 |
| [url-accessibility.md](url-accessibility.md) | 全部網址欄位可達性、HTTP結果、品質處置與重送封存 |
| [commands.md](commands.md) | 四命令介面、結果與副作用 |
| [acceptance-plan.md](acceptance-plan.md) | BDD情境、原始來源回放與獨立驗收證據 |
| [execution-plan.md](execution-plan.md) | WI00～WI09，每批七要素與提交邊界 |
| [decisions.md](decisions.md) | 已指定、設計建議、待確認與阻塞範圍 |
| [evidence/source-workbooks.json](evidence/source-workbooks.json) | 原始檔及舊整理檔雜湊、工作表、表頭與尺寸 |
| [evidence/legacy-header-map.json](evidence/legacy-header-map.json) | 舊程式實際讀取的欄名 |
| [evidence/datatable-schema.json](evidence/datatable-schema.json) | 19 個 DataTable 與 EDMX 儲存模型逐欄資料 |
| [evidence/sql-reference-inventory.json](evidence/sql-reference-inventory.json) | 32 份外部 SQL 的來源與靜態參照，未執行 |
| [evidence/reference-artifacts.json](evidence/reference-artifacts.json) | 歷史來源、第二次高教來源與書冊參考的可用性 |
| [evidence/document-validation.json](evidence/document-validation.json) | 本輪文件與來源雜湊驗證結果；不代表產品驗收 |
| [worklog.md](worklog.md) | 各次完成邊界與驗證紀錄 |
| [handoff.md](handoff.md) | 當前進度、下一步與未解事項 |

## 1. Outcome

本輪交付可執行的遷移規劃、架構、資料契約、驗收與分批執行計畫，並可從來源證據追溯設計。後續產品完成條件是：兩來源轉換可回放；CLI 對每筆資料給出明確結果；關聯與錯誤資料一致寫入；三個後續命令可獨立重跑；資訊公開 CLI 不受影響。

## 2. Verification Surface

本輪以來源雜湊、表頭盤點、DataTable／EDMX 對照及文件檢查證明規劃有依據。產品階段以獨立期望集、規則測試、完整原始檔回放、Docker 新連線逐值比對、錯誤 Excel、差異報告、查詢資料與 DOCX 證明完成，不能只用 build 或列數宣稱驗收。

## 3. Constraints

原始資料唯讀；保留來源單位、年度、批次、來源座標與代碼前導零；不能默默刪列或猜測關聯；不能將例外視為成功；不能因匯入自動發布資料；不讀取或提交憑證。舊正式資料庫與目前資訊公開 CLI 不在本輪修改範圍。

## 4. Boundaries

規劃階段只讀 OpenInfo 一覽表格式與說明、UDB legacy、`/home/cys/external/plan-work`、`/home/cys/core/research/core/knowledge` 與 `/home/cys/core/projects/kernal/Infrastructure.Seed`；規劃寫入限本文件目錄。正式資料庫只可唯讀取得schema及基準資料，所有資料庫初始化、寫入及功能驗收限定獨立容器。使用者指定完成後，產品實作範圍為 `src/ulist-cli/`、`tools/ulist-normalize/`、`docker/ulist-import-mssql/`，不共用資訊公開 CLI 進入點或容器 volume。

## 5. Iteration Policy

每批先固定情境、預期結果與邊界，建立可抓到缺陷的失敗案例，再實作、重跑受影響案例及回歸。失敗保留原輸入與 receipt，分類為資料、規則、環境或程式問題；不能藉修改期望資料讓測試轉綠。

## 6. Blocked Stop Condition

來源無法辨識、同欄映射多重命中、關聯身份有歧義、實體 schema／View 定義缺失、必要字典或實際字型／渲染工具不具備、資料庫不是隔離測試目標，均停止受影響階段並列出缺少的證據。其餘獨立工作可繼續；不將「文件完成」標成「功能驗收完成」。

## 7. Current progress

P1～P7規劃完成。I1～I13完成三個寫入命令、書冊查詢／內容、提交斷線恢復、獨立建置與正常／WRONG欄位原碼對照。I14重新清洗13份原始檔，在同一新容器依序匯入、比較專長、產製教師資料及查核149校BookModel；最後三命令重送，原匯入資料、五表ledger及報告保持不變，容器已移除。20項Python測試為I14實跑；314項一般測試與52項容器xUnit分別沿用I13及I11證據，未冒稱本輪重測。

I15新增原Form品質迴圈對照：正常集合106,954物件，原碼69筆問題＋核定差異112筆＝181筆，候選及新容器逐項一致；319項一般測試、build／publish通過。此證據的輸入集合來自候選選入結果，不反過來證明全部來源資格。

I16補7項Python情境、三路各13位主管，以及確實命中報告生成階段的交易故障測試；27項Python、322項一般xUnit、52項全新容器測試通過，build／publish通過。64案例對照為42已證／21部分／1未證；QA-02及QA-03原設計缺口解除，其餘四項仍有明列未結事項。詳[案例對照](qa-case-evidence.md)與[I16證據](evidence/implementation-qa-cases.json)。

I17補足特殊文字完整鏈路、母子表順序、角色、年限與鍵碰撞回滾；334項一般及54項容器測試通過。更正I16對報告執行順序的誤判：原報告故障測例已可觸發，新增斷言為補強。詳[I17證據](evidence/implementation-qa-boundaries.json)。

I25已以同容器四個CLI命令產15份／149校DOCX，714表／48,076格內容核對及第2檔真故障後重試通過。348一般與77新容器測試通過。快照跨校交錯誤判已修正，保留校內原順序。僅剩B07／B09實際字型與逐頁視覺驗收；詳[I25證據](evidence/implementation-book-docx.json)，不以內容核對代替完整渲染。元培4筆校區只略過公函補值，其他資料照常處理；正式庫本輪未存取。最新交接見[handoff.md](handoff.md)。

## 重現本輪文件檢查

在repository根目錄執行：

```sh
python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes
```

重新盤點使用 `scripts/collect_inventory.py --repo . --source-root /home/cys/external/plan-work --output <新的輸出目錄>`，需要openpyxl與xlrd。原始盤點保留，不在未審查前覆寫已簽入證據。
