# 校12學雜費減免人數

目前採共用Python＋JSON固定12欄，兩核准原件290列／1450筆已完成獨立原件JSON/SQL驗收，見[最新證據](physical-projection/README.md)。以下byte-copy入口與原驗收為歷史紀錄；新CLI不接受舊manifest。

`moe-tuition-and-miscellaneous-fees-exemption`，核准兩份113兩學期flat原件：144→720 HEDB、146→730 TVEDB。bytecopy與原path分類、五類實體欄序、嚴格signedInt32與raw period lookup，整本單交易。三欄PK下每批RPT_SEQ從0開始，以business key驗全域allocator。

[核准契約](../../../contracts/school-tuition-and-miscellaneous-fees-exemption.contract.yaml)、[A](gate-a-proposal-2026-10-06.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[验收](acceptance-2026-10-06.md)、[封存](evidence/manifest.json)。2JSON、雙輪、各真CHECK回滾重試及root獨立PASS，final4351／SEQ4351。正式metadata/reference未驗，離線nonidentity與synthetic refs明示。
