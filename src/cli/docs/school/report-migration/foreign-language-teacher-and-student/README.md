# 校15全外語授課之院、系所、學位學程

目前採共用Python＋JSON固定17欄；436原列／5625原格完整保留，原件JSON18／SQL19驗收見[最新證據](physical-projection/README.md)。舊byte-copy入口為歷史證據，新CLI不接受。SQL CP950兩字投影仍為明示限制，原件與JSON原字不變。

`foreign-language-teacher-and-student`完成113第三次HEDB268／TVEDB168。保physical lookup/count順序、rawyear master1、tech兩teacher欄model default provenance、JSON18/SQL19與whole-second DATETIME。

HEDB row139系名U+F9E4/U+F969保留於source/JSON/DataTable，CP950 SQL明示投影為U+7406/U+6578並提供診斷；不可宣稱Unicode全等價。Synthetic兩driver/shared/CAST先root驗證，正式.NET Framework runtime仍NOT_RUN。Nonidentity allocatedhex−1為技術差異，表無businesskey；正式schema/reference未驗。

目前處理決議：維持既有資料匯入，不修改來源字元或資料庫結構。上述兩字 CP950 轉換列為已接受的相容性限制，不再列為待修正項目；正式環境未驗證的事實仍保留，不能視為已通過。

[契約](../../../contracts/school-foreign-language-teacher-and-student.contract.yaml)、[A](gate-a-proposal-2026-10-06.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收](acceptance-2026-10-06.md)、[封存](evidence/manifest.json)。雙輪/2rollback retry及root獨立PASS，final1309/SEQ1309。
