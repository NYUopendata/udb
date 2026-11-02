# 校7限定來源離線驗收

指定114原件SHA `46671900ee8d655900e45359fe293bc58303ef46526c9b325fdb2dbd5320ae91`，217列×6項＝1302列，147校22縣市。原件及bytecopy hash不變。其他年度、綜合workbook與正式發布不在範圍。

Root A／B與增量oracle B／C／D已審查；E獨立review見second-agent紀錄。有效RED與真Roslyn證據見[RED](behavior-red.md)。JSON逐14欄對原件、DB/SEQ不變；同DB連續雙輪各1302，sentinel不變，SEQ1→1303→2605。真CHECK令SQL bulk失敗，rows／SEQ2605完整回滾，identity7913→7916允許空號；撤constraint retry1302後final3907含sentinel／SEQ3907。

| 類別 | 每輪面積合計 |
| --- | ---: |
| A | 27,477,063 |
| E | 68,454,362 |
| F | 7,014,194 |
| G | 5,235,745 |
| H | 40,717,968 |
| I | 15,486,455 |

驗收環境school7:14373／IPWEB_SCHOOL7_20261005，container `9cec53ff8afde609b27fdcfe42e98eb384637babd28d26d070a82a1129403603`。14欄nullable/decimal10,2/PK、DB-owned identity(101,3)與reference前後不變，audit每item且落process時間窗。10真query probes含inactive/old、duplicate allowed set、missing及parameterization；中文county正確回傳，duplicate ID保留padding。

歷史ERD＋離線identity overlay、synthetic reference（147校22縣市）與Chinese_Taiwan_Stroke_CI_AS不等於正式metadata/reference。未連正式DB、未reset任何既有驗收資料、未push。完整raw SQL/argv/process exits/logs/snapshots與original XML oracle見[封存manifest](evidence/manifest.json)，[驗收receipt](acceptance-receipt.json)。
