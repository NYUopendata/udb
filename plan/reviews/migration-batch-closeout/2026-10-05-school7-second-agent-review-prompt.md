# 校7第二位審查

請root檢查此slice行為回歸、legacy等價、stage純度、RED證據、schema與驗收缺口。只限114校7統計處原件至STAT_UNIVERSITY_AREA_OF_LAND；來源217×6，無跨縣市合併。Legacy：ImportExcel/OpenData/School/FrmStatUniversityAreaOfLand.cs、ImportExcel/Public.cs；新碼StatUniversityAreaOfLandContracts/Stages/Importer/Command/DataModel/DataTable/兩Persistence及normalizer、獨立oracle。

精確檔案範圍見同日school7-staged-files.txt。A/B/C/D各gate已由root核可；C 2153pass/1skip、Python初413+1layoutfail後layout4pass、真Roslyn30/7/288/0。E raw在/tmp/udb-school7-evidence，JSON1302/連續雙輪1302/真CHECKrollback-retry/final3907。請獨立以原件openpyxl逐14欄與六sum比對JSON及SQL rows，核實county及references/identity/SEQ前後不變。

明示技術差異：六項完整profile及unsupported numeric/source拒絕、decimal10,2範圍guard、atomicSEQ+bulk、clock/lookup移ReadSource、吞例外改structured error。identity overlay和synthetic references不能宣稱正式完成。先列finding severity與path/line；無finding需明示剩餘範圍限制。commit前執行scoped stage、diffcheck/hook，既有C build/tests evidence保留。
