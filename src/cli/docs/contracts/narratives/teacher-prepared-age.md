# 教1-4 專任教師數－以校、編制內外、年齡組別統計

版本1.0.0，正式契約為 `../teacher-prepared-age.contract.yaml`。本張沿教1-2教師整合明細匯入及教1-3的14欄分類函式，不新增CLI入口、writer或重新匯入原始資料。

純 `appointment_age_totals` 先驗來源exact17欄，再讀取年齡label並映射為legacy整數碼，按age分組後委派 `appointment_totals`。輸出鍵為年度、字面PadLeft4校碼、編制ID、age碼；數值分類不重寫。未知年齡label合併碼0，不跳過或拋錯；原view CASE沒有ELSE，對應AGE_NAME為NULL。AgeGroup雖宣告Validate，實際Frm的來源累積→Execute callsite沒有呼叫它，不能因Validator存在推定會拒絕未知年齡。

既有view共有27欄：14numeric與13metadata。除教1-3的11識別欄外，增加AGE與AGE_NAME；原Period DISTINCT三欄、最終不按semester分組、MTL inner join與NULL state走ELSE key皆保留。Legacy consumer另有AgeList篩選，但維持YEAR、UNIVERSITY_ID排序，不新加age排序或改發布狀態。

隔離驗收使用既有兩批ACTIVE=N明細，核1929groups×27欄，先驗sys.columns實際欄名與序別，再SELECT multiset及含age的唯一識別。統計處80036分類格、技職13916格各自逐格對照，兩profile不合併。7項typed/collated原SQL CTE characterization另覆蓋missing/duplicate/historical/null MTL、多semester及unknown age0/NULL label。

純來源oracle不涵蓋SQL關聯，真來源只覆蓋單期Current唯一參照；合成CASE邊界不是正式資料證據。正式reference/identity/collation仍未驗證。全target、序號及三reference前後hash不變，不發布ACTIVE、不更新歷史、不reset或補匯第三批。
