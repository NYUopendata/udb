# 校1-2 學雜費收費基準（學院）

命令：`moe-tuition-fee-standard import`，目標 `MOE_TUITION_FEE_STANDARD`。

1. 以 `python3 src/cli/tools/excel/normalize_moe_tuition_fee_standard.py <原件.xlsx> <新copy.xlsx> <新manifest.json>` 建立byte-copy與SHA。原件必須是已支援的第1列平面表頭；不得使用會補齊缺席儲存格的矩陣正規化產物。
2. 以 `dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- moe-tuition-fee-standard import --file <copy.xlsx> --manifest <manifest.json> --target json --output <新artifact.json>` 產生JSON。`--sheet` 可指定工作表。
3. JSON仍需唯讀學校主檔lookup；SQL寫入使用 `--target mssql` 並依環境允許target。連線設定遵循共用CLI最高優先環境覆寫，不把credentials放入命令列。

契約：[校1-2契約](../../../contracts/school-moe-tuition-fee-standard.contract.yaml)。[QA](qa-plan.md)、[來源事實](source-facts.json)、[驗收紀錄](acceptance-2026-10-05.md)、[架構結果](observed-graph.json)。

高教與技專依各自實體欄位處理，不能以固定分類數乘來源列數。NBSP轉一般空白，其他可解碼相容字保留；repeat為append。只在ReadSource materialize學校lookup與單次audit clock，SQL commit同transaction配置實際列數SEQ與bulk。
