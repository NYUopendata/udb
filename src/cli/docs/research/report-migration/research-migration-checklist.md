# 研究類表冊遷移盤點

進度權威為 [research-migration-checklist.yaml](research-migration-checklist.yaml)，來源索引為 [source-inventory.json](source-inventory.json)。分支 `refactor/research`，基底 `00bbda94f3c83bd6f77f4770cbfe08fec296f20f`。

## 驗收範圍

離線驗收優先最新資料年度，各年度、各來源profile獨立匯入並與原件依既定映射／轉換核對。舊年度校名不要求跨年統一，呈現端負責名稱追蹤；教師分母、每師平均等跨表組合不作本次raw匯入完成gate。詳見 [使用者核准範圍](research-2-import-scope-amendment.yaml)。

**7項指定範圍的離線匯入驗收均已提交；另已執行12份最新113年度來源的正式schema／參照快照隔離重播。** 12份JSON與首次SQL通過；研1／研2共用raw、研3、研4、研5共8份雙輪通過，研6／研7共4份重複匯入被正式unique約束拒絕且完整rollback，依核准條件判為保護機制驗證通過。正式資料零寫入；不代表全部歷史workbook、正式匯入或發布完成。

## 清單（2026-10-05）

| 表冊 | 已通過範圍 | 實作commit／提交狀態 |
| --- | --- | --- |
| 研1 各類計畫經費 | 113高教第二、第三次及技專第三次，3來源 | `e8ceb3f74` |
| 研2 產學合作計畫經費 | 沿用研1raw入口；113高教／技專第三次，加105–112各年度獨立匯入，共10 profiles；JSON／SQL雙輪／rollback-retry通過 | `88170a24e` |
| 研3 專利、新品種及授權 | 113高教／技專第三次，2來源；非全部17份 | `9aa327a43` |
| 研4 智慧財產權運用金額 | 契約1.1.0兩份113第三次來源；非全部18份 | `13776dfb4` |
| 研5 教師學術研究資助 | 契約1.1.0兩份113第三次來源；非全部18 raw＋3輔助 | `b9dafcb5e` |
| 研6 衍生企業 | 全部17來源，111–113年度 | `68cd35dfd` |
| 研7 合作企業新事業部門 | 全部14來源 | `6eddc39a8` |

## 證據入口

- [研1驗收](research-1-acceptance.md)
- [研2逐年度驗收](research-2-annual-import-acceptance.md)；[歷史跨表驗收](research-2-acceptance.md)
- [研3驗收](research-authorization/acceptance.md)
- [研4驗收](intellectual-property/acceptance.md)
- [研5驗收](teacher-research-sponsor/acceptance.md)
- [研6驗收](spin-out/acceptance.md)
- [研7驗收](cooperative/acceptance.md)

## 盤點及限制

Registry為7個暫定表冊身分、17個提供單位／表冊關係，不是17張獨立表冊。檔案盤點134份可讀XLSX、131個不同SHA-256；109份單表候選、25份其他彙總workbook。檔案數與worksheet尺寸不等於已驗有效資料列數。

來源 `/home/cys/external/plan-work` 唯讀，`.venv`與`~$`鎖檔排除。高教／技專等來源profile保持分立；derived output不是獨立raw importer。其他Legacy Research入口尚未綁定這七個registry identity，不因本清單未列便視為已排除或完成。

研2最新高教1R10及歷史部分校碼在離線名冊缺key，依既有規則寫入`-`並保留來源證據；不是正式lookup驗證完成。此為原離線模擬名冊的結果；本輪最新來源已另以正式schema／reference快照驗收，1R10已對應有效key。歷史SQL僅唯讀證據，未執行破壞性語句。

本worktree SOP1.19.0並已採會計1.20.0的DB-owned identity守則；沒有merge或cherry-pick會計分支。本輪未修改匯入runtime或view；研2相關成果本地提交，未push。

## 正式環境唯讀核對（2026-10-05）

六張目標表欄位契約相符，正式identity皆(1,1)；1R10正式有效key存在。研3的0007／1036，以及研6／研7共用參照的0007有多key，現行契約保留FirstOrDefault。歷史105–110年部分校碼存在但被active/nonold條件排除。詳見[核對結果](formal-readonly/2026-10-05-review.md)。正式零寫入；唯讀核對後已完成下列隔離重播。

## 最新年度正式快照隔離驗收

[驗收結果](formal-replay/2026-10-05-acceptance.md)與[機器摘要](formal-replay/2026-10-05-summary.json)：研1／研2共用raw、研3、研4、研5、研6、研7各兩份最新113來源，共12 profiles、六個importer。正式六張目標表schema、PK／unique與三份reference內容核對通過；逐來源原件→JSON／首次SQL全欄位比對均通過；研1／研2共用raw、研3、研4、研5共8份兩輪無reset通過。研6／研7共4份第二輪被unique index拒絕且完整回滾，符合[核准驗收條件](formal-replay/2026-10-05-repeat-import-amendment.yaml)；六個slice的另行constraint失敗rollback及首次／重試成功均通過。

研3／研6／研7仍保留契約FirstOrDefault；本快照重播通過不表示跨server或未來第一筆key順序固定。SYS_SEQ由隔離初始0驗證；未驗證正式序號高水位／併發。

待辦範圍：本批正式快照驗收與契約修正納入此次提交；分支整合、部署、正式匯入及匯後核對尚未執行；舊年度若需使用正式參照匯入，再按各年度原件獨立驗收。教師分母、每師平均及跨年校名追蹤不屬本次migration gate。
