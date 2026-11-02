# 校務migration全表SOP重查

## 結論與範圍

以commit `1dd3ce5dd5eaa750329fc5fb23408a3cba50b9d1` 的SOP與實作為基準，18個表冊身分均已逐一核對。完整migration為 **0完成／18待補齊**；清單狀態改為 `MIGRATION_PENDING`，先前17項CLI完成與校3未完成保留於 `historical_cli_status`。

本次是原始程式、JSON設定與既有證據的重查，沒有重新執行各表資料轉換或SQL回放，也沒有連線任何資料庫。此結論表示未滿足新SOP全部條件，不表示先前限定來源的CLI／SQL驗收失敗。

## 逐表缺口

| 表冊 | Python現況 | 尚須完成的工作 | 完整狀態 |
| --- | --- | --- | --- |
| 校1-1 | 已有共用JSON mapping | 補mapping雜湊、manifest與sheet綁定；固定平面契約及公式／合併格拒絕。 | 待補齊 |
| 校1-2 | 僅複製平面檔 | 補共用mapping；改接正規化manifest，明定分類欄的固定輸出契約。 | 待補齊 |
| 校2 | 僅複製平面檔 | 補共用mapping與manifest；將學制代碼／名稱來源差異宣告於固定輸入契約。 | 待補齊 |
| 校3 | 僅複製平面檔 | 補共用mapping與manifest；另保留YEAR／RPT_MST_KEY正式阻礙，維持舊匯入。 | 待補齊 |
| 校4 | 僅複製平面檔 | 補共用mapping與manifest；保留學制／科目／必選修業務映射。 | 待補齊 |
| 校5 | 僅複製平面檔 | 補共用mapping與manifest；23項展開仍依業務目標模型處理。 | 待補齊 |
| 校6 | 僅複製平面檔 | 補共用mapping與manifest；將年度嵌入表頭的動態選欄移到前置規格。 | 待補齊 |
| 校7 | 僅複製平面檔 | 補共用mapping與manifest；縣市參照與面積業務規則保留。 | 待補齊 |
| 校8 | 已有共用JSON mapping | 補mapping追溯與CLI manifest接線；移除共用reader猜表頭，強制固定輸出契約。 | 待補齊 |
| 校9 | 已有共用JSON mapping | 同校8共用程式，但一年級profile須獨立驗收，不以校8結果代替。 | 待補齊 |
| 校10 | 專用Python，非共用JSON | 將專用Python profile改為共用JSON mapping；移除猜表頭及JSON免manifest路徑。 | 待補齊 |
| 校11 | 專用Python，非共用JSON | 同校10；保留系所／學制明細按校與類別加總的已核業務規則。 | 待補齊 |
| 校12 | 僅複製平面檔 | 補共用mapping與manifest；明定五類減免的平面輸入契約。 | 待補齊 |
| 校13 | 僅複製平面檔 | 補共用mapping與manifest；日期解析、職稱篩選維持業務層。 | 待補齊 |
| 校14 | 僅複製平面檔 | 補共用mapping與manifest；已驗HTTP／完整問題列Excel功能保留。 | 待補齊 |
| 校15 | 僅複製平面檔 | 補共用mapping與manifest；明示學制欄與師資預設，保留既有CP950裁定。 | 待補齊 |
| 校16 | 僅複製平面檔 | 補共用mapping與manifest；年度與三親等人數語意及identity限制保留。 | 待補齊 |
| 校17 | 已有共用JSON mapping | 已有前置與七來源端到端證據；移除原始多層表fallback、表頭掃描及免manifest入口。 | 待補齊 |

## 判定依據

- 12項byte-copy與2項專用轉換均缺共用JSON mapping前置；不能以來源本來平面為由省略。
- 校1-1、8、9雖有共用mapping，通用manifest僅在projection分支才加入configPath／configSha256／configMapping，因此這三項仍缺mapping版本雜湊追溯。證據：`src/cli/tools/excel/workbook_normalization/_artifacts.py:68`、`:91`；連續原列可以明示起訖追溯，不因缺少sourceRowNumbers陣列單獨判違規。
- 校8／9與校10／11經共用reader掃描「至少兩格非空」作為表頭；校17保留多格式及原表回退。校6在CLI依年度組合來源表頭。這些是明確的格式責任缺口。
- 12項專用byte-copy reader已有首列表頭、公式與合併格拒絕；其主要缺口是缺共用正規化輸入契約。按欄名取值、明示optional欄及業務類別展開，不直接等同猜格式。
- 學制代碼與名稱涉及不同查詢語意，mapping可以宣告固定輸出欄位及參照種類，但不得在Python私自查DB或猜測代碼／名稱對應。
- 逐表reader／command／header行為、138個證據位置及35個程式檔雜湊見[CLI詳細審查](sop-reaudit-cli-details-2026-10-06.md)及[機器證據](sop-reaudit-evidence/cli-input-boundary.json)。

## 證據完整性與限制

- 65個已記錄Excel檔案均仍存在，來源SHA全數相符；其中包含盤點但未選作匯入的候選檔，不能稱為65份已完成驗收來源。[來源雜湊](sop-reaudit-evidence/source-hashes.json)。
- 18個歷史證據封存之外層SHA全數相符；數量包含歷史與修訂封存，不是18個表冊各一份。本次未逐一重跑封存中的SQL／HTTP測試。[Python與封存查核](sop-reaudit-evidence/python-and-archives.json)。
- 校3正式結構問題、校14外部147校網址未實測，以及各表正式schema／identity／reference限制保留。校15兩字CP950投影為已接受限制；不重開為修字工作。校17原件1195保留、兩問題列精確隔離不補0，決議不變。

## 後續順序

自校1-1依18身分清單順序，每表先鎖定mapping與固定輸入契約，取得必要RED，再完成前置／CLI收斂、原件到平面產物／JSON／隔離SQL驗收及commit。共用程式可共用修正，來源profile仍逐項核對。校3可補前處理及CLI格式邊界，正式相容性未另行裁定前仍維持舊匯入，不標完整完成。

建置及37項架構測試通過；這些檢查僅確認文件更新未破壞既有架構基準，不替代上述待辦的行為及資料驗收。
