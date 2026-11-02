# 校12新隔離庫驗收計畫

候選新容器 `udb-acceptance-school12-20261006`、`127.0.0.1:14376`、`IPWEB_SCHOOL12_20261006`。SQL產物 `/tmp/udb-school12-evidence/bootstrap-reviewed`，`bootstrap-summary.json` SHA `d7e5e03ff3d50ec49a517df3636c989f1a5938ef04dfe3560679d354647b6869`。僅 operation 的 00/01/02/03/90 各一次；02 的 DROP 僅限新空庫，04 不執行，不重跑 bootstrap、不 reset。

13欄、COUNT唯一nullable、CP950、nonidentity與ERD三欄PK `(RPT_SEQ,FEES_EXEMPTION_KEY,FEES_EXEMPTION_SERIAL_KEY)`；synthetic 146學校是兩原件 union 實算，113/1與113/2各一 master。正式schema及reference未驗。

預置 sentinel `RPT_SEQ=999999`／business key=1／NOW=1，刻意驗證批內流水號不作全域allocator readiness。HEDB144來源→720，TVEDB146來源→730，各整本含113兩學期，分開workbook交易。JSON兩次全部12欄且DB/SEQ不變。SQL兩輪不reset，每輪HEDB→TVEDB，NOW1→1451→2901。每profile加真CHECK `RPT_MST_KEY <> 'RPTMST1132'`，在第二期位置失敗；驗證所有舊rows與SEQ完全不變，移除該constraint後retry整本。兩retry後4351rows含sentinel、NOW4351。

所有snapshot與added rows使用business key或完整複合PK識別；不可使用RPT_SEQ集合，因每批均0..N−1。每批驗原件全部cell→bytecopy→JSON12→SQL13逐欄、五kind各period合計、原件SHA、perrow clockwindow與business key連續性。before/after保存schema/PK/CP950、reference、sentinel及CLI兩connection env pin。兩來源分別交易，無跨來源去重或合併。

runner：`src/cli/tools/acceptance/school_tuition_and_miscellaneous_fees_exemption_acceptance.py`。所有命令、exit、stdout/stderr、原SQL與原查詢結果留存；密碼只private local settings及process env，不入logs。DB建立須root Gate D核可；E須root獨立原件oracle逐欄覆核才closeout。
