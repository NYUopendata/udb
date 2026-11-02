# 校7校舍及校地面積

[契約0.2](../../../contracts/school-stat-university-area-of-land.contract.yaml)：共用JSON mapping→Python→固定12欄CLI。217原列×6項→1302筆，縣市／面積類型業務留CLI，小計與未選原格完整保留報告；[本批驗收](physical-projection/README.md)。

前處理：`python src/cli/tools/excel/normalize_excel.py --source <原件.xlsx> --config src/cli/config/school-normalization.headers.json --out <目錄>`。

匯入：`stat-university-area-of-land import --file <normalized.xlsx> --manifest <manifest.json> --target json --output <new.json>`。無raw／byte-copy fallback；正式零連線，正式schema與reference未驗限制保留。

舊[Gate A](gate-a-review.md)、[驗收](acceptance-2026-10-05.md)與copy工具為歷史證據。
