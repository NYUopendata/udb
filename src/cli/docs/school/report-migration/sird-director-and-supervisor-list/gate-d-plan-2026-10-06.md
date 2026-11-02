# 校13新隔離庫 Gate D

候選容器`udb-acceptance-school13-20261006`、`127.0.0.1:14377`、`IPWEB_SCHOOL13_20261006`。render產物`/tmp/udb-school13-evidence/bootstrap-reviewed`，bootstrap-summary SHA `9e5f9934b995eac9f3f743468f9cc8b13c4f1ba47f85270db8e24fcb1f2c7cdb`。只新空庫00/01/02/03/90各一次，02 DROP不得重跑，04不執行，不reset。

Target18col／15NVARCHAR長度以UTF16 bytes核對、NAME唯一nullable、單PK RPT_SEQ、nonidentity明示技術overlay。Schema及PK before/after；不以varchar CP950代替Unicode驗證。Synthetic100school union、current material view與combo均由shared bootstrap產生，query同legacy lazy snapshot／CURRENT／first。Shared renderer強制至少一期，故bootstrap有`114/1=UNUSED1141`的period/master支持表；本CLI不讀master，該seed不是來源學期或新增語意，前後保持不變。正式schema/reference未驗。

Normal sources HEDB623→623、TVEDB727→689，技專38個filtered rows仍lookup/date/year validation；原件bytecopy、JSON17／SQL18逐欄、status/gender counts與nonblocking diagnostics逐row一致。兩輪不清庫，各623+689，NOW1→1313→2625。每profile真CHECK拒本batch最後一個新RPT_SEQ，確保晚列bulk failure，全舊rows及SEQ不變，移除該constraint後retry整本。两retry後3937列含sentinel0/key1／NOW3937。各成功batch單一TRX_DATE且在clockwindow內，RPT_SEQ=globalhexkey−1；原件、refs、schema、PK、sentinel及pins保全。

另有明示synthetic `高教-all-filtered-source.xlsx`一列秘書／空法人／空gender，使用上述100校之一，無新增ref。以同bytecopy normalizer產manifest，JSON0rows及SQL empty DataTable經真shared SqlAccountingDbContext/BulkCopy，應prepared0／committed0、無fake key或row、全部rows及SEQ exact不變，兩個diagnostics非blocking。此為zero-plan技術probe，不計入兩原件來源驗收列數。總CLI為3JSON、6正常成功SQL、2預期rollback、1合成emptySQL。

runner `src/cli/tools/acceptance/school_sird_director_and_supervisor_list_acceptance.py`；每次process前pin Opendata/Ulist至新loopback，settings密碼僅private local與env，logs掃描不得含secret。所有SQL原文／stdout／stderr／exit與snapshot封存，root另以原件oracle獨立覆核。等root核可本D後才建新容器。
