# 校4 日間課程授課人數

適用來源為[source facts](source-facts.json)記錄的四個11410第二階段平面原件：高教0128修正版與技專，各含113/2、114/1單報期。facts保留Gate A初始盤點狀態，後續核定見[Gate A](gate-a-review.md)，驗收範圍見[目前前置／固定CLI驗收](physical-projection/README.md)（[歷史驗收](acceptance-2026-10-05.md)保留）。原件保持唯讀。

正規化：`python3 src/cli/tools/excel/normalize_excel.py --source source.xlsx --config src/cli/config/school-normalization.headers.json --out new-directory`。匯入：`moe-lecture-info import --file normalized.xlsx --manifest manifest.json --target json --output new.json`。四mapping分別綁高教工作表1、技專113/2工作表2及114/1工作表3；沒有firstsheet fallback。舊byte-copy工具僅供歷史證據重現，其manifest不再受現行CLI接受。JSON仍使用受控唯讀學校、current eligibility、名稱與report-master參照，不寫DB或SEQ。

[契約](../../../contracts/school-moe-lecture-info.contract.yaml)保留Trim、不補零學校代碼、Int32課程數、四種學制／三種科目／三種必選修映射及unknown passthrough。五專(日間)、五專(日間部)依legacy保留中文。去重只比較已接受列的學校key、學制、科目、必選修，判斷後才current filter；key不含報期。整批使用第一保留列報期。名稱與混報期warning不阻擋成功。

SQL須明示`--target mssql`並使用核准環境。離線profile為17欄varchar/int、CP950、複合PK、DB identity；SEQ_RPT與bulk同交易，重跑append。歷史ERD不證明正式identity、collation或references，本輪不得視為正式匯入／部署完成。

[Behavior RED](behavior-red.md)、[診斷修訂](diagnostic-amendment.md)及[隔離計畫](gate-d-plan.md)記錄各gate。Observed由真Roslyn semantic scanner產出並與鎖定Expected比較，Graph不取代資料等價驗收。
