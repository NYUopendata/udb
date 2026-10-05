# 報表匯入遷移標準作業程序

## 適用範圍

將既有 Excel 匯入流程遷移至 .NET CLI，涵蓋契約、實作、驗收及交付。部署與正式資料匯入另依發布程序辦理。

## 一、契約確立

每個遷移單位須明定：

- 來源版本、資料年度、目標表與排除範圍。
- 欄位映射、數值精度、預設值、參照查詢及錯誤處理。
- 重複匯入政策：新增、更新、忽略或拒絕。
- 七階段職責、資料模型、讀寫邊界與驗收案例。

既有行為與核准變更分開記錄。影響資料語意的未決事項，須於實作前完成裁定。

## 二、骨架與測試基準

建立可編譯骨架及測試，取得因功能尚未實作而失敗的有效 RED，並符合下列 Behavior RED 證據 Gate。

Expected Graph 依核准契約建立，審查鎖定後進入實作。

<a id="實作後架構掃描與設計符合性-gate"></a>

## 三、實作與架構驗證

依契約填充實作，產生 Observed Graph 並比對 Expected Graph；通過相關單元、功能、整合及架構檢查。

設計變更須先修訂契約與測試基準。不得以修改預期基準消除未核准的實作偏移。

## 四、資料驗收

- 原始 Excel 保持唯讀；正規化產物須保留來源、轉換與雜湊紀錄。
- 驗收庫須核對欄位、精度、空值、identity、鍵值約束及參照資料；模擬設定須明示。
- 依契約映射與轉換，逐欄比對原件、JSON 及資料庫結果，核對筆數與數值合計。
- 保留既存資料執行重複匯入，依契約判定結果；連續驗收期間不得清空或重設。
- 驗證失敗交易完整回滾、既存資料不變及重試行為。業務序號須符合交易規則；資料庫 identity 不要求回補失敗配置的空號。
- JSON 與預覽操作不得寫入資料庫。

正式 schema／參照快照與模擬環境的驗收結果分開記錄，不得互相替代。

## 五、交付

進度清單記錄已驗來源、年度、環境、結果、限制、證據及提交識別。

提交範圍限本次遷移內容。完成判定以核准範圍為準，不延伸為未驗年度、跨表衍生功能或正式發布完成。

## 文件權責

| 文件 | 內容 |
| --- | --- |
| SOP | 共用流程與關卡 |
| 契約及核准修訂 | 表冊行為、架構與驗收條件 |
| 進度清單 | 當前狀態與證據入口 |
| 驗收紀錄 | 執行事實、結果及限制 |
| 交接紀錄 | 尚未完成事項及接續位置 |

同一規則僅維護於一個權威位置；其他文件以引用連結。歷史紀錄不得作為當前狀態或有效規則。

## Behavior RED 證據 Gate

此gate在fill前執行，適用所有表冊。先依已核准contract建立可編譯的DTO／boundary stub，再新增預期行為測試；stub不得以NotImplementedException代替行為assertion。每次必須留下：

1. 明確預期執行的test IDs／theory cases及對應contract規則，包含來源test檔與stub的SHA-256。
2. 同一份source snapshot的build成功（實際build exit 0，無compiler error），以及discovery成功且列出全部預期tests；不可把未找到測試當成功。
3. 精確命令、原始完整stdout／stderr log、實際test process exit，以及TRX或該runner等價的逐test機器結果；不可只保留截斷preview。外層工具事件發布exit不是test process exit。
4. 預期tests全部實際執行，無skip／abort／testhost異常；逐一review失敗是契約行為不成立造成的assertion，而非compile、dependency、discovery、環境或啟動失敗。unexpected pass須解釋或修正測試／stub後重跑，不能忽略；無關baseline失敗另列。
5. Reviewer核對證據後才將gate記為有效RED並開始fill。工具一般FAILED、logic-bug分類、非零exit都不是TDD RED授權。

若已填充後發現原RED缺證，保留historical_sequence_gap，啟動COE；隔離副本重建可編譯stub與鎖定的原測試，再取得真實assertion RED→現實作GREEN只能記為remediation_red_green，不得回填或宣稱原先test-first通過。人工review補救結論與新gate後再決定後續流程。
