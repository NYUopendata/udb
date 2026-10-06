# 校6圖書館平均經費

契約：[0.2.0](../../../contracts/school-stat-university-libeary-avg-fee.contract.yaml)。核准114原件147列，使用共用JSON mapping→Python physicalProjection→固定15欄CLI；[本批驗收](physical-projection/README.md)。

前處理：`python src/cli/tools/excel/normalize_excel.py --source <原件.xlsx> --config src/cli/config/school-normalization.headers.json --out <輸出目錄>`。

匯入：`stat-university-libeary-avg-fee import --file <normalized.xlsx> --manifest <manifest.json> --target json --output <new.json>`。manifest/config/source/output皆須綁定，無raw或byte-copy fallback。

JSON明列112→CURRENT、111→NEARLY_1、110→NEARLY_2，CLI不解析動態年度欄名。來源年度114為核准profile不變條件。費用AwayFromZero0及numeric18,0、學生數Int32、缺numeric預設0、明空拒絕與source supplied averages不重算皆保留。

舊[A](gate-a-review.md)、[RED](behavior-red.md)、[驗收](acceptance-2026-10-05.md)與copy工具僅歷史證據。identity離線overlay及synthetic reference不代表正式驗證；正式零連線。
