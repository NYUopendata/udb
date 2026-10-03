# 教1-4 候選契約與單目標 QA

狀態：契約0.0.2候選，root 已核21案實際RED後批准fill；本張21案及全Python261案GREEN，root獨立21案亦PASS，SQL gate待審。本張不增加 CLI / writer，沿教1-2明細及教1-3純14欄分類函式，以年齡碼分組後委派 `appointment_totals`，避免另一套職級業務分類。

## 原來源與 consumer

原17欄來源 SHA `31ec9f601695b894d62b0f9f445fd42137316a91e4c824bbbdbc4ced00550aa6`，年齡第12欄。114統計處 PART1 sheet1-4 為1183×74，前6列標題表頭；有效1177列×68 numeric =80036cells，raw完整bucket對照0差異/0未覆蓋。技職回填sheet教1-4為1023×21，排空校碼及非精確編制標籤後994列×14=13916cells，與raw按年齡分組後既有分類完全相符。來源檔仍唯讀，這是契約前核查，不算新oracle或SQL驗收。

原view在教1-3欄位上增加 `AGE` 與 `AGE_NAME`，共27欄。10個中文字面年齡標籤由既有importer映射為整數碼，未知映射0；view CASE沒有ELSE，未知AGE_NAME為NULL。不得為新表冊改成拋錯、跳列或把未知標籤各自分組。

Legacy依據：`AgeGroup.cs:24-51` FromValue映射預設0；雖然另有Validate宣告，實際 `FrmStatTeacherIntegation.cs:250-252` 將service累積資料直接傳Execute，`:76` 寫Age.Id，該callsite沒有呼叫Validate。新CLI既有Rules同樣default0；這不是新放寬年齡驗證政策。

`StatUniversityRegularTeacherPreparedByAgeService.cs:56-81` 沿audit N/public Y，額外AgeList篩選；按YEAR/UNIVERSITY_ID排序，不自行加age排序。原view INNER JOIN、MTL NULL分支、Period DISTINCT三欄和未按semester分組皆保持。純raw oracle不模擬SQL lookup；當前fixture單期Current唯一，另需原SQL六項關聯characterization加未知age0/NULL label驗證。

## QA 候選

| ID | 單一規則 | 預期 |
|---|---|---|
| A01 | 10種已知age label（parameterized） | 每種各自精確int碼與相同14numeric投影 |
| A02 | 相同校編制、兩個年齡 | 不互混且總和守恆 |
| A03 | 兩個不同未知age label | 合併同一age0，不skip/fail |
| A04 | 13桶各一列於同年齡＋unknown rank99 | 全14numeric等同13桶、TOTAL13 |
| A05 | Full正例＋同/異age Part高值 | 只Full分組/計數，reject-all不會通過 |
| A06 | 同age不同編制／年度／帶負號校碼 | 既有identity保留、字面PadLeft不numeric |
| A07 | unknown rank Full | 零數值group仍保留age |
| A08 | non17 width（16/18欄，以及只有2欄） | ValueError，不IndexError/截欄 |
| A09 | 未知編制Full | 沿已鎖domain guard ValueError |
| A10 | 來源list複製前後 | 輸入不變，另正例control驗實輸出 |

測試expected使用顯式14欄及數值，不能用被測函式算expected。A08/A09可作既有委派guard characterization，但若聲稱新增函式RED，仍須實際expected-exception assertion failure而非NotImplemented。空dict或sentinel stub須可import/compile，先collect真IDs、實執行JUnit與assertion原因，root核後才fill。不得改教1-3已鎖測試。

## SQL gate 提案

原CREATE VIEW要另經root批准。沿現有兩批raw，不重匯；預期1929groups×27欄（27006numeric、25077metadata），TOTAL83298。精確multiset＋包含age的唯一識別，13metadata含age int與中文名稱/NULL全比，不只SUM或dictionary覆寫。target116199／SYS_SEQ／三references全hash不變。保留兩profiles；正式schema/reference仍NOT_RUN。任務日期/count/port只在slice操作及.local，不放長期tests。
