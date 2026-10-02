# 正式建置SQL到位後重播

保留原source SHA與normalized147×12，同份source不直接改key搬模擬rows。新container/DB用正式SQL重建，先對13column ERD/DataModel/DataTable；schema差異回gate，不改數值或猜學位碼。這批八code是legacy固定D/MR/MT/4R/4T/2R/2T/5，沒有學位reference依賴。

空target/SEQ0、新run-dir安全連線設定後，同份normalized以`student-studb-student-statistics import --file <normalized> --sheet '114在學生' --year 114 --target json --output <run-dir>/write-plan.json`及兩輪mssql保留outcome/before-afterledger。schema-probe `--student-statistics`輸出datatable-model-schema.json。只在隔離驗收庫暫加拒絕ActiveN的CHECK測bulk回滾、finally移除，保留bulk-failure-outcome與ledger。

`verify_studb_student_mssql_acceptance.py --source <raw> --normalized <samefile> --run-dir <evidence> --server <isolated> --database <newdb> --ddl Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_STUDENT_STATISTICS.md --output <facts>`，SQLCMDPASSWORD安全環境提供；actualSYS_B_UNIVERSITY snapshotkeys讀取，缺學校或多義拒絕簽核。預期147school→1176/run、2352兩run／1062zerorows／8bucket／13col／keyseq／rollback全部保持。新SQL正式schema尚未提供，當前未執行此未來重播。
