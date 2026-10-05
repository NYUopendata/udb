# 研究類表冊遷移盤點

進度權威為 [research-migration-checklist.yaml](research-migration-checklist.yaml)，來源索引為 [source-inventory.json](source-inventory.json)。分支 `refactor/research`，基底 `00bbda94f3c83bd6f77f4770cbfe08fec296f20f`。

## 驗收範圍

離線驗收優先最新資料年度，各年度、各來源profile獨立匯入並與原件依既定映射／轉換核對。舊年度校名不要求跨年統一，呈現端負責名稱追蹤；教師分母、每師平均等跨表組合不作本次raw匯入完成gate。詳見 [使用者核准範圍](research-2-import-scope-amendment.yaml)。

**7項已完成各自指定範圍的離線匯入驗收；6項已有實作commit，研2驗收工具、逐年度證據及收尾文件納入本次提交。** 正式schema／reference未完成驗證，不代表全部歷史workbook或正式發布完成。

## 清單（2026-10-05）

| 表冊 | 已通過範圍 | 實作commit／提交狀態 |
| --- | --- | --- |
| 研1 各類計畫經費 | 113高教第二、第三次及技專第三次，3來源 | `e8ceb3f74` |
| 研2 產學合作計畫經費 | 沿用研1raw入口；113高教／技專第三次，加105–112各年度獨立匯入，共10 profiles；JSON／SQL雙輪／rollback-retry通過 | 本次提交 |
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

研2最新高教1R10及歷史部分校碼在離線名冊缺key，依既有規則寫入`-`並保留來源證據；不是正式lookup驗證完成。正式schema/reference、離線identity及模擬校名冊假設均維持揭露。歷史SQL僅唯讀證據，未執行破壞性語句。

本worktree SOP1.19.0並已採會計1.20.0的DB-owned identity守則；沒有merge或cherry-pick會計分支。本輪未修改匯入runtime或view；研2相關成果本地提交，未push。
