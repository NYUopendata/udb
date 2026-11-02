# 校16董事會成員三親等任職人數

目前採共用Python＋JSON固定6欄；103原列／630原格完整保留，原件JSON9／SQL10驗收見[最新證據](physical-projection/README.md)。舊byte-copy入口為歷史證據，新CLI不接受。SQL identity與JSON local序號分開驗，失敗缺號保留、SEQ0。

`member-of-the-board-relatives-by-blood`完成113高教43列與114混合60列平面原件。固定MOE、Year→ACTIVE首筆非CURRENT lookup→Count.TryParse0／保負值→missing／old skip，整批slash clock。JSON9 localRptSeq／SQL10 identity不同，不消耗SEQ。

Synthetic identity(1,1) overlay已驗defaultBulk不KeepIdentity；**正式metadata未驗，nonidentity target不支援**。雙輪與真rollback/retry保identitygap，不reseed，final310rows／identity413／SEQ0；root獨立全欄PASS。正式reference未驗，舊版本／多sheet原始件排除。

[契約](../../../contracts/school-member-of-the-board-relatives-by-blood.contract.yaml)、[A](gate-a-proposal-2026-10-06.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收](acceptance-2026-10-06.md)、[封存](evidence/manifest.json)。
