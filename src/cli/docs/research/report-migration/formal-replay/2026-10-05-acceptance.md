# 研究類最新年度正式快照隔離驗收

日期：2026-10-05。程式基準：`88170a24ef0b4ddeec16e134a72501b8e287b2e0`。來源年度：113。正式資料庫只執行SELECT；匯入與失敗測試均在新隔離庫 `IPWEB_RESEARCH_REAL_20261005`（loopback 14363）執行，正式資料零寫入。

## 判定

**指定最新來源驗收通過：研1／研2共用raw、研3、研4、研5共8份來源通過JSON及SQL無reset雙輪；研6／研7共4份來源首次匯入通過，第二輪被正式unique約束拒絕。** 研6／研7重複拒絕及完整rollback符合[核准條件](2026-10-05-repeat-import-amendment.yaml)，列為保護機制驗證通過；不代表全部歷史來源或正式發布完成。

每一來源均從SHA鎖定的Excel原件重建預期值，核對正規化前後原始欄值、既定來源型別轉換、所有目標欄位、來源順序、SEQ_RPT、DB-owned identity及audit time。研2沿用研1raw入口；教師分母、每師平均及跨年校名追蹤不屬此驗收。

| 表冊／來源 | 原件列數 | 每次目標列數 | 首次／再次匯入驗收結果 |
| --- | ---: | ---: | --- |
| 研1／研2 高教第三次 | 85 | 1,020 | PASS／PASS |
| 研1／研2 技專第三次 | 74 | 888 | PASS／PASS |
| 研3 技專第三次 | 61 | 427 | PASS／PASS |
| 研3 高教第三次 | 62 | 434 | PASS／PASS |
| 研4 高教第三次 | 315 | 2,772 | PASS／PASS |
| 研4 技專第三次 | 185 | 1,628 | PASS／PASS |
| 研5 高教第三次 | 15,637 | 140,733 | PASS／PASS |
| 研5 技專第三次 | 2,294 | 20,646 | PASS／PASS |
| 研6 技專第三次 | 73 | 主108／從432 | PASS／拒絕且回滾PASS |
| 研6 高教第三次 | 13 | 主96／從384 | PASS／拒絕且回滾PASS |
| 研7 技專11410第一次 | 73 | 主108／從432 | PASS／拒絕且回滾PASS |
| 研7 高教11410第二次 | 1 | 主96／從384 | PASS／拒絕且回滾PASS |

研6／研7目標列包含契約指定的113年度補零集合；研7使用各系統最新可用版本，並非第三次版本。研4高教檔名雖含111，實際資料年度全為113，沿用契約綁定原件而未改名。各來源完整路徑與SHA見[機器摘要](2026-10-05-summary.json)。

## 研6／研7重複匯入保護

正式主表unique index `uk_sird_spin_out_and_cooperative_info`鍵為 `(serial_number, year, id, data_source, university_key, category)`；從表unique index `uk_sird_spin_out_and_cooperative_employees`鍵為 `(serial_number, info_id, employees)`。

兩份契約目前固定 `serial_number=1`、依年度／校碼／category產生相同ID，並要求 `append_no_deduplication_no_delete`。第二次匯入同一原件因而被主表unique約束拒絕。四份最新來源均重現，失敗前後全部目標表、參照表及SYS_SEQ相等；沒有部分寫入。identity計數器可能因SQL Server失敗交易產生跳號，未視為已提交資料列或業務序號異動。

原模擬驗收的重複append成功不能推論正式schema可接受重複。不得移除正式unique約束、改ID或刪除舊列來消除此差異。

核准驗收條件：維持既有新增模式與unique約束，首次匯入與原件一致；再次匯入相同來源時，拒絕重複且完整rollback，既有資料不變。不要求第二次成功新增。此條件適用研6／研7，已納入兩份契約1.0.1；runtime不變。

## Schema、參照及交易證據

- 從正式來源54個SELECT擷取六張目標表、SYS_SEQ schema及三份參照；新庫逐欄比對型別／nullable／長度／precision／scale／collation／default／identity、PK／unique。
- SYS_B_UNIVERSITY 206列、SSYS_COMBOBOX_LIST 1,029列、OPENDATA_B_SBRD_UNIVERSITY_MTL 196列。varchar／char以原始bytes保存、回放、逐值核對，保留重複校碼。
- 六張目標表從空表、SYS_SEQ從0開始；正式identity (1,1)保留。研1／研2最新1R10在正式參照有有效key，這次匯入已核對。
- 12次JSON均未改動資料庫；各成功SQL均核對既存列不變、其他目標與參照不變。
- 六個slice另各注入一次CHECK失敗，移除測試constraint後相同來源重試成功。研6／研7在從表失敗，證明主從表一起rollback；此外四次自然unique失敗也完整rollback。
- 最終目標列：研1／研2 4,836、研3 2,149、研4 11,572、研5 463,491、研6／研7主408／從1,632；SEQ_RPT=482,048。前四slice包含首次來源的成功重試，不能將此總數當成單輪來源列數。

## 證據入口與限制

- 本地完整證據：`src/cli/.local/research-formal-replay-20261005/`；三段replay保持原檔，新段開始核對前段最終DB state、binary SHA與證據SHA，不reset。
- 第一段研4oracle準備誤用raw numeric而停止，尚未執行研4CLI；續跑恢復既有契約的來源型別轉換，獨立保留raw parity及numeric evidence。第二段因研6重複unique失敗停止；第三段只補足研6／研7診斷，原始收據仍保留success=false／BLOCKED，記錄當時要求重複新增的判定。現行機器摘要依核准條件重新評估為PASS；未修改原始CLI退出碼、失敗證據或其hash。
- 建庫工具修正為接受ASCII大小寫表名，22項測試通過；初次全大寫表名限制在preflight拒絕，當時尚未建立容器。未改產品匯入行為。
- 研3／研6／研7保留legacy FirstOrDefault與原查詢。核對只證明本快照執行時的取值；同校碼未明定key排序，不能保證跨server、執行計畫或未來第一筆穩定。
- 參照表的1個trigger不回放；MTL view以查詢結果projection table回放。目標表無額外trigger／FK／CHECK；PK與unique均保留。此環境不是完整正式資料庫clone。
- SYS_SEQ從隔離0驗證配置與rollback；未證明正式高水位／併發；未執行正式寫入或部署。
- 此輪僅最新12 profiles。105–112年既有逐年度離線驗收仍有效；若需正式參照下的歷史匯入，再逐年度獨立驗證，保留當年度校名與既定lookup排除證據。
- [第二位agent審查](../../../../../../plan/reviews/migration-batch-closeout/2026-10-05-research-formal-replay-second-agent-review.md)保留原審查事實；後附核准條件修正，重複拒絕不再列為阻擋。
