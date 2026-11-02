# 校1-1 target encoding 修正候選 0.6

狀態：歷史候選，已由[來源保留與儲存決定](school11-source-preservation-decision-2026-10-05.md)及正式契約0.6取代。NBSP 核准轉一般空白；相容字在 CLI／JSON 保留原碼位，承接既有 SQL 轉換。以下保留原候選與診斷證據，不作為實作授權。

## 根因與實證

Shape 新增 `EncoderFallback.ExceptionFallback`，比舊 DataTable→SqlBulkCopy 嚴格，首筆 HEDB JSON 因 U+F9E4 在 Shape 失敗。原檔沒有改；程式不是找不到DB或測試資料不足。舊表冊 `FrmSirdSchoolFeesChargesStandards.cs:120` 先Trim、165–195組DataTable，`Agent_Conn.cs:453–467`直接SqlBulkCopy，未做此嚴格檢查。

原始3019列共727個不同字元，另加emoji控制。獨立.NET native與隔離SQL CP950 SELECT逐字比對後，來源僅3個碼存在轉換差異。

| 原碼 | 原字 | SQL／.NET default bestfit | SQL bytes | NFC | NFKC |
| --- | --- | --- | --- | --- | --- |
| U+F9E4 | 理 | 理 U+7406 | B27A（2） | 理 | 理 |
| U+F969 | 數 | 數 U+6578 | BCC6（2） | 數 | 數 |
| U+00A0 | NBSP | ? U+003F | 3F（1） | NBSP | ASCII空白 |
| U+1F600（控制） | 😀 | ?? | 3F3F（2） | 😀 | 😀 |

可編碼中文「中／文」與原literal `?` 保持不變。不能因default bestfit對兩CJK正確，就放行emoji或其他字元默默變成問號。

## 實際欄位影響

- HEDB E588／學系名稱（target `DEPARTMENT_NAME`）：`理工學院大數據科學國際學士班`；SQL原本投影為`理工學院大數據科學國際學士班`。
- TVEDB I112／備註（target `REMARK`）：`所列為港生收費標準，陸生學費32,892元、雜費21,945元 。`，NBSP位於句號前，Trim後仍存在；舊SQL會變成`?`。建議明確改為ASCII空白，但這是修正舊有損失，不能宣稱舊存值逐byte等價，等待使用者決定。
- TVEDB I615／I630／I634／I1157備註的NBSP都在尾端，legacy及新reader既有Trim已移除；不需要額外改來源或新加欄位規則。
- 其餘來源字元沒有SQL/native投影差異，其他target欄位不需要新增清洗。

## 最小候選

僅本報表 ShapeTarget 的VARCHAR欄位套用核准的explicit字碼映射；兩CJK依實證映到標準字，NBSP待決。其他可編碼字（包含全形標點）原樣，其他不可編碼字仍拒絕；禁止整列NFKC、一般bestfit、刪字或默換問號。

Rules仍用未映射的raw-year／resolved-grain做first-wins，映射只屬儲存表示層；映射後再檢CP950 byte容量。JSON與SQL均承接同一target plan。原始Excel、normalized Excel、manifest及hash不改。

## 失敗與續跑界線

現有隔離DB僅一列GUARD sentinel，SEQ0，沒有表冊資料、沒有新增CHECK。首attempt stdout／outcome／before／after已保留；taskrunner於缺JSON artifact時先拋FileNotFound而未落完整receipt，CLI returncode僅能依程式推論，不能補造歷史觀察。外層runner實際exit1。

taskrunner已修為先落receipt並標missing artifact再驗process。後续從新attempt目錄開始，必須hash綁定原attempt、確認唯一sentinel完整17欄及SEQ0；不能從0重建或再次插sentinel。修正需契約決定→QA／RED→fill→Roslyn／GREEN→review，之後才續跑。
