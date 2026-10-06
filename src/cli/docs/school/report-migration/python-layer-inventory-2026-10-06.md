# 校務表冊 Python 前處理盤點

最新完成狀態見[目前清單](school-migration-checklist.md)；校1-1、校1-2、校2、校4、校5、校6、校7、校8、校9、校10、校11、校12、校13、校14、校15與校16已完成核准原件的前置追溯與固定CLI驗收，[校2證據](compulsory-course-credits/physical-projection/README.md)。校3前置與固定CLI、原件離線驗收亦完成，但正式相容性仍pending，見[校3證據](graduate-credit-structure/physical-projection/README.md)。其餘初始缺口見[全表重查](sop-reaudit-2026-10-06.md)。下表「有mapping」只表示已有結構設定，不等於前置追溯與CLI邊界全部合規。

## 判讀方式

「有 Python 工具」、「Python 確實轉換欄位」與「JSON 結構規格驅動共用 Python flatten」為不同完成程度。manifest 是來源與產物紀錄，本身不代表存在輸入結構 mapping。

18 個表冊身分都有 Python 前處理路徑。目前18 個身分使用共用 JSON mapping，0 個使用專用轉換程式，0 個僅複製既有平面來源及建立來源雜湊紀錄；不可據此宣稱全校務類已完成共用 JSON flatten。

## 清單

| 校務表冊 | Python 層實際行為 | JSON 結構驅動共用 flatten | 主要程式／設定（相對 src/cli） |
| --- | --- | --- | --- |
| 校1-1 | 共用JSON mapping、config雜湊及完整對應追溯；固定CLI入口、3019原列獨立對帳通過 | 有，兩核准114原件已驗 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校1-2 | 共用JSON純結構unpivot、保缺格／明確空格差異及完整原列原格去向；CLI固定5欄 | 有，147原列／1469費用格獨立對帳通過 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校2 | 共用JSON physicalProjection、固定13欄與presence；全原列原格ledger、CLI只做業務 | 有，18557原列獨立對帳通過 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校3 | 共用JSON physicalProjection、固定21欄、實體row inventory／ordinal與有限G15 display；正式仍舊匯入 | 有，兩核准原件8817列；正式相容性另案pending | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校4 | 共用JSON physicalProjection、固定13欄、Int32 General與完整原列原格ledger | 有，四核准原件1676列已驗 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校5 | 共用JSON physicalProjection、固定28欄與全原格ledger，跨Z座標驗證 | 有，147原列／3381項獨立對帳通過 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校6 | 共用JSON明列110／111／112語意映射、固定15欄與完整原格ledger | 有，147原列獨立對帳通過 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校7 | 共用JSON固定12欄、縣市與6面積原格順序、小計保全ledger | 有，217原列／1302筆獨立對帳通過 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校8 | 共用JSON宣告5行表頭／merge、有限原XML lexeme，固定20欄與全原格ledger | 有，166原列獨立對帳通過 | `config/school-normalization.headers.json` 的 `school-stat-accommodation-status-all-114` |
| 校9 | 共用JSON固定20欄、必填manifest，移除住宿最後raw入口 | 有，163原列獨立對帳通過 | `config/school-normalization.headers.json` 的 `school-stat-accommodation-status-freshmen-114` |
| 校10 | 共用JSON固定14欄、constant/absent與原格ledger，A profile必填manifest | 有，兩A原件140列／280target獨立驗收 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校11 | 共用JSON固定14欄；全7329技專細節保原值，由CLI篩A及學校grain加總 | 有，兩non-A原件7703列／1420target獨立驗收 | `config/school-assistances-non-a-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校12 | 共用JSON固定12欄、Int32 General格式整理、全原列格ledger／presence；五類kind與混期留CLI | 有，兩原件290列／1450target獨立驗收 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校13 | 共用JSON固定13文字欄、禁止numeric資料格、全原列格ledger；日期及角色篩選留CLI | 有，兩原件1350列／1312target及38排除独立對帳 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校14 | 共用JSON固定10文字欄、PURCHASE2缺欄與空格區分、完整原6/7欄報告projection；HTTP與業務留CLI | 有，147原列／441URL與受控HTTP/報告已驗 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校15 | 共用JSON固定17欄、全原列原格與缺欄追溯；原字不改，技專教師0與reference保CLI | 有，436原列／5625原格已驗，SQL兩字投影明示 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校16 | 共用JSON固定6欄、兩同名來源明示config、原格not-selected保全；格式3數值千分位、字串不改 | 有，103原列／630原格已驗 | `config/school-normalization.headers.json`；`config/school-board-relatives-114-normalization.headers.json`；`tools/excel/normalize_excel.py` |
| 校17 | 本輪增加3原表與4平面表JSON mapping；多層表頭、欄位區塊投影、學校類別篩選、精確問題列隔離、cache及來源追溯 | 有 | `config/school-normalization.headers.json`；`tools/excel/normalize_excel.py`；舊flat工具保留相容 |

## 限制與後續

- 校8／9的mapping歷史上放在student設定中，仍屬校務表冊；不能只搜尋school設定判定遺漏。
- 8個複製流程足以接收已是平面的已驗來源，但尚未提供JSON結構規格驅動的原始複合表轉換，未驗來源格式不可推定支援。
- 校10／11已有Python實質欄位轉換；將規則搬入共用JSON層仍是不同工作。
- 本盤點描述Python層；最新migration狀態以全表重查為準，既有正式schema／參照或發布限制保留；校3正式結構問題仍另案揭露並維持舊匯入。
