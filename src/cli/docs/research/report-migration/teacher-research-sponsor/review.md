# 研5：Contract 候選審查

日期：2026-10-05。基準：`refactor/research`、HEAD `13776dfb4`。本表仍未鎖版、未建立骨架、未實作；其他表冊未提交成果保持原狀。

## 業務範圍與來源

將每筆教師／單位研究計畫的九項資助金額，展開成九筆 `SIRD_TEACHER_RESEARCH_SPONSOR` 明細；保留零額、負額、重複來源列與主持人類別。不是將校級平均金額倒灌為明細。

本地共21份檔案，18份為16欄明細，3份為問題／異常附件，不是匯入目標。18份金額均為合法Int32。來源盤點見 `source-audit.json`。優先完整驗收113第三次兩份來源：

- 高教：15,637列，每列九項，共140,733筆。
- 技專：2,294列，共20,646筆；含4個負金額，必須保留並產出不中斷警告。

其他16份歷史明細保留為待逐份驗收，不將兩份通過推論為全歷史完成。來源檔案唯讀；不執行歷史SQL的update/delete。

## Legacy 與 schema 證據

- `FrmSirdTeacherResearchSponsor.cs`：首張工作表、首列標題、實體空列停止；每列九項明細；負額僅警告；未知學校寫 `-`。
- `TeacherResearchSponsorFileMapping.cs`：七個識別欄與九個金額欄；舊程式金額以位置offset读取，新契約以唯一標題對應，避免調序錯欄。
- `TeacherResearchSponsor.cs`／`Sponsor.cs`：Int32 TryParse，無效金額轉0；主持人A–E及資助者G1–G6/E/O/S；原始其他主持人值直通。
- `Public.GetUniversity()`：無條件讀取 `SYS_B_UNIVERSITY`，取第一個匹配ID；與現行共用服務active/non-old/current條件不等價。
- `Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_TEACHER_RESEARCH_SPONSOR.md`：20欄，DOLLAR=int，PK=(RPT_SEQ,YEAR)，4個nullable字串；本地DDL未記錄identity/collation。
- 下游校級view依教師資料計算每師平均；本次明細驗收不能宣稱分母與平均報表完成。不得另外建立從汇总Excel回填的第二入口。

## 必要決策

| 決策 | 建議 | 原因與替代 |
| --- | --- | --- |
| D01 學校對照 | 使用者澄清來源學校匯入、舊新校於呈現關聯；最小修正設計待review | source-school-boundary-review.md以研5SQL與正式快照確認兩層身份，列40支既有受影響command。候選來源查詢／唯一選key規則未核准，不實作；先前legacy第一筆提案不採用。 |
| D02 無效金額 | 使用者2026-10-05核准：Int32失敗轉0，增加可定位非阻斷警告 | 合法負額另外警告、保留數值並繼續。不得逕改decimal或四捨五入。 |
| D03 離線驗收 | 使用者2026-10-05核准：研5專用IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS及來源衍生模擬學校對照 | 本表正式metadata未驗證；本次為研5獨立授權，不是沿用研4核准。離線與正式證據分開。 |

D02與D03已有使用者核准；D01仍待確認，整體Contract未鎖版。未新增legacy方法、未改共用介面。鎖版前不能進入骨架／RED或實作填充。

## 靜態缺口與測試對應

| 缺口／風險 | 契約措施 | BDD |
| --- | --- | --- |
| 金額按offset錯配 | 唯一標題映射 | B02 |
| 無效值靜默轉0 | D02零值fallback及警告 | B04 |
| 真資料存在負額 | 警告但持續匯入 | B03 |
| 相同學校／計畫重複被誤去重 | source-row grain不合併 | B05 |
| 共享學校查詢條件偏移 | D01明示snapshot語意 | B06 |
| DB identity未知 | D03隔離overlay、runtime guard | B11 |
| 下游失敗遺失警告 | 每次import獨立immutable snapshot | B10 |
| 金額總和超過Int32 | 個別值int、驗收合計decimal/Int64 | B12 |

這是靜態failure baseline，不是可執行RED；未執行net4.8。

## 條件式風險守則

- Header parity：apply，16欄標題与資料座標鎖定、保留前導零。
- Verification-only totals：skip，九金額皆直接持久化，無subtotal欄。
- Companion summary：不新增importer；校級平均view與教師分母仍為既有下游，未列為本次已驗收範圍。
- Identifier/text parity：apply，text trim、學系代碼同時寫DEPARTMENT_ID及ISCED_ID，不數值化識別碼；nvarchar容量按UTF-16，varchar依核准定序編碼。
- Bootstrap config precedence：apply，專用設定、端點及database三方核對，禁止fallback正式設定。

## 設計邊界

既有七stage definition／executor不改。CLI command只解析與組合；ReadSource驗證manifest／來源後取得參照snapshot；Rules轉換業務值與警告；Shape展開九筆；Prepare寫20欄模型；Commit呼叫本表port；Project輸出摘要。資料庫identity與SEQ_RPT業務key分離，兩者皆不可在Rules分配。警告採report-local不可變記錄，失败projection保留，不新增第八stage。

遵循build/test skills取得可執行證據；schema審查採erd-maintain的實際call-site／DDL比對，但正式資料庫連線不在授權範圍，因此只讀本地證據。Expected Graph依review過的contract及骨架建立，不以填充後程式逆向取代預期設計。
