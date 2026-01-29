# 可切割模組與候選清單

產出時間: 2026-01-21T18:01:33

## 可切割模組（低耦合優先）
| 元件 | 依賴輸入 | 依賴輸出 | 風險分數 | 建議原因 |
| --- | --- | --- | --- | --- |
| IP_Web.Domain.Common | 23 | 3 | 26 | 低耦合、可先拆 |
| IP_Web.Domain.ReportBase | 22 | 16 | 38 | 低耦合、可先拆 |
| IP_Web.Domain.ReportVerification | 27 | 33 | 60 | 低耦合、可先拆 |
| IP_Web.Domain.Evaluation | 21 | 65 | 101 | 低耦合、可先拆 |
| IP_Web.DataAccess.IP | 91 | 2 | 101 | 低耦合、可先拆 |
| IP_Web.Service.ReportVerification | 23 | 71 | 114 | 低耦合、可先拆 |

## 高風險候選（需設計優先）
| 元件 | 依賴輸入 | 依賴輸出 | 風險分數 | 主要風險 |
| --- | --- | --- | --- | --- |
| slnOpenInfo | 0 | 1582 | 2580 | 耦合高/依賴多 |
| IP_Web.Domain | 1116 | 10 | 1138 | 耦合高/依賴多 |
| IP_Web.Domain.Student | 114 | 687 | 1071 | 耦合高/依賴多 |
| IP_Web.Domain.Teacher | 85 | 484 | 752 | 耦合高/依賴多 |
| IP_Web.DataAccess.Repository | 618 | 1 | 663 | 耦合高/依賴多 |
| Infrastructure | 630 | 0 | 650 | 耦合高/依賴多 |
| IP_Web.Service.ReportBase | 355 | 41 | 404 | 耦合高/依賴多 |
| IP_Web.Domain.School | 45 | 239 | 401 | 耦合高/依賴多 |
| IP_Web.Domain.Finance | 50 | 214 | 372 | 耦合高/依賴多 |
| IP_Web.Service.System | 94 | 199 | 310 | 耦合高/依賴多 |
