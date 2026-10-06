# 校2 專業必、選修實際開設學分數

適用來源：[已核定平面來源](source-facts.json)，目錄11410第三次，資料年度113。原件唯讀。其他年度、多列表頭、合併格、公式及非General/@數值格式未納入驗收。

1. `python3 src/cli/tools/excel/normalize_excel.py --source source.xlsx --config src/cli/config/school-normalization.headers.json --out new-output` 依JSON mapping產生固定13欄與完整原格ledger。
2. `dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- compulsory-course-credits import --file normalized.xlsx --manifest manifest.json --target json --output new.json` 產生預覽。需提供受控的唯讀參照連線。
3. `--target mssql` 僅用於已核准環境。writer在配置SEQ前核對18欄schema與DB-owned identity；JSON不配置SEQ、不寫DB。

[契約](../../../contracts/school-compulsory-course-credits.contract.yaml)定義映射、資料模型、缺值、查詢及重複匯入。每次append來源全部列；不按年期清空，不去重，不更新舊資料。

Expected由契約建立並於fill前鎖定；Observed透過現有Roslyn semantic scanner獨立掃描實作。圖僅驗證結構，行為證據見[Behavior RED](behavior-red.md)及[驗收](acceptance-2026-10-05.md)。

目前共用前處理、固定CLI及原件全量驗收見[本輪交付](physical-projection/README.md)。舊byte-copy工具僅供歷史證據重現，其manifest不再是新CLI入口；上述歷史graph／RED／驗收保留原批次事實。
