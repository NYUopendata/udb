# 校1-2 學雜費收費基準（學院）

命令：`moe-tuition-fee-standard import`，目標 `MOE_TUITION_FEE_STANDARD`。

正式前處理使用共用 `tools/excel/normalize_excel.py` 與 `config/school-normalization.headers.json`，產生固定5欄normalized XLSX與manifest；執行方式及完整原件驗收见[現行交付](shared-unpivot/README.md)。CLI只接受此固定格式。舊byte-copy工具僅供歷史證據重現，其manifest不再是目前CLI入口。

契約：[校1-2契約](../../../contracts/school-moe-tuition-fee-standard.contract.yaml)。[QA](qa-plan.md)、[來源事實](source-facts.json)、[驗收紀錄](acceptance-2026-10-05.md)、[架構結果](observed-graph.json)。

高教與技專依各自實體欄位處理，不能以固定分類數乘來源列數。NBSP轉一般空白，其他可解碼相容字保留；repeat為append。只在ReadSource materialize學校lookup與單次audit clock，SQL commit同transaction配置實際列數SEQ與bulk。
