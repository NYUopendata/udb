# 設計決定、待確認事項與阻塞範圍

下表區分使用者已指定、此次設計建議、尚缺證據。規劃文件可完成，不表示下列產品階段gate已通過。

## 已指定

| ID | 決定 | 依據 |
|---|---|---|
| U01 | 與資訊公開CLI獨立建置 | 本次使用者需求 |
| U02 | Python將兩來源整合成標準Excel，CLI處理匯入與錯誤Excel | 本次使用者需求 |
| U03 | 每張標準表只有一行標題，欄名標準化 | 使用者追加要求 |
| U04 | 教師專長差異為另一個命令 | 使用者追加要求 |
| U05 | 新增create-material-view與creat-book | 使用者追加要求，名稱照用 |
| U06 | 使用research知識、參考Kernal Seed，具名規則可單測 | 本次使用者需求 |
| U07 | 原始資料回放、Docker測試DB、worklog／handoff／atomic commit | 本次使用者需求 |
| U08 | 不使用plan skill | 使用者更正；未建立plan runtime或state |

## 補充權威來源

使用者指定OpenInfo最新一覽表格式；原檔已下載並連結於 [format-reference.md](format-reference.md)。主管必要性、0學分的特定例外、兩位小數及來源排除已有明文，不再列為無依據待選政策。115檔名但114內容的版本差異保留。

## 本輪設計建議

| ID | 建議 | 理由／驗證 |
|---|---|---|
| A01 | 同repo新增src/ulist-cli獨立solution | 保留legacy可追溯性，同時分離命令／部署；T6確認 |
| A02 | 12張標準sheet＋sidecar，不加metadata sheet | 符合單列表頭；來源與契約版本不污染資料表 |
| A03 | Python只做格式與profile，Domain集中業務規則 | 不把同規則維護兩份；N/R各自驗證 |
| A04 | 全run單一SQL交易，receipt與資料同交易 | 修復舊bulk Suppress造成部分寫入；D04 |
| A05 | 新增operational ledger保存batch／row-map／產物狀態 | 兼顧冪等、WRONG精確範圍與提交後產物恢復 |
| A06 | 重跑同batch冪等，不同內容相同scope預設衝突 | 防止隱含覆寫與重複；D05/D06 |
| A07 | 可存的品質issue保持候選資料，無效關聯列拒絕 | 保留錯誤查核作業能力，禁止孤兒 |
| A08 | 資料snapshot與DOCX renderer分離 | SQL業務與排版分別測，減少每校查詢 |

## 需在相依實作前確認

| ID | 問題與證據 | 建議／所需證據 | 阻塞範圍 |
|---|---|---|---|
| Q01 | tech主管有無ID；跨批是否穩定未知 | 格式ID為Null=N；來源缺ID應回報違規，row身份只作追蹤；跨批穩定性及例外仍需政策／人工對照 | WI04身份、WI06配對 |
| Q02 | tech分類缺值；格式已明訂每系主管，並區分不分系建議填報 | 來源補欄或權威字典確認收集範圍／不分系；不用舊招生條件代替規格，未知不得NotApplicable | WI04主管規則 |
| Q03 | 院主管必要性及不分系0畢業學分已由格式解決；0年限未明訂 | 依格式B10及表5 F25修正旗標與0學分例外；只保留0年限及分類辨識待確認 | WI00/04規則 |
| Q04 | 專長450→250，年限decimal→numeric(18,0) | 格式允許兩位小數；受控schema確認後安排相容變更。35中文字填報規則與250／450儲存差異分開，禁止截斷 | WI03/04/06/07 |
| Q05 | SSDL不含完整FK/default/index/trigger | 受控實體DDL或schema匯出；標明與模型庫差異 | WI03完整相容驗收 |
| Q06 | 必要字典值／版本尚未匯出 | 已取得格式縣市／職級名稱；仍缺SYS_SYSTEM_DET、內部rank代碼、組織、出版排序快照與hash | WI03及其下游 |
| Q07 | 出版ULISTBOOK_UNIVERSITY_LIST無DDL | 取得定義或核定等價選校／ROWID／排序契約 | WI08書冊，不阻擋其他命令 |
| Q08 | Seed及GemBox正式依賴／授權／PMingLiU環境 | 固定版本／取得途徑與Linux或Windows runner版面實測 | WI01特定adapter、WI08 |
| Q09 | 多條命令ACTIVE篩選不一致或被註解 | 明訂candidate／published snapshot、允許替換狀態 | WI06/07/08 |
| Q10 | QC普通教師排除全部既有，錯誤教師僅排除active | 決定停用QC是否允許新建、人工狀態保留與唯一鍵 | WI06 |
| Q11 | 歷史比對同時使用PERIOD與RPT_MST | 依各snapshot型別辨識，歷史包與鍵映射可驗證 | WI06真資料驗收 |
| Q12 | 全量期望列數、原始排除／修正規則尚未逐列核定 | 完整scan＋獨立oracle＋舊整理差異清單，不能用尺寸代count | WI05/09 |
| Q13 | production是否允許新增ledger與替換scope策略 | 部署前schema／操作契約；本輪只設計測試DB | 正式交付，不阻擋合成測試 |

新增Q14：115年度收集清單是否沿用114內容；Q15：規格內Null／regex／郵遞區號／35字計數衝突，詳見格式分析。兩項只阻塞相依profile或規則；不影響原檔下載與規劃。

目前不向使用者要求逐一確認上述問題；先交付可審閱設計，後續到相依工作項目才集中提出具體選項與證據。未解條目在驗收報告標Blocked／NotRun，不可用agent假設冒稱已核定。
