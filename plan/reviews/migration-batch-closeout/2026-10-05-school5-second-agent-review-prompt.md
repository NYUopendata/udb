# 校5第二agent審查

Reviewer：root，唯一writer為school5 agent，不另spawn。以code review檢查legacy等價、行為回歸、pure/effect邊界、測試及驗收缺口，先列findings及路徑/行號；無findings亦保留範圍限制。

Legacy：`ImportExcel/OpenData/School/FrmStatUniversityLibeary.cs`與`ImportExcel/Public.cs`；新系統為`StatUniversityLibeary*`及slice query、13欄JSON/SQL persistence，command `stat-university-libeary import`。精確staged檔案列在`school5-staged-files.txt`。

核對23項physical順序、PadLeft4、no filter/dedup、source最後覆蓋、每列year/每item clock、unfiltered first key Trim、atomicSEQ/bulk、nullable及identity分離。核准差異在contract：完整23項profile guard、atomic sequence、ReadSource materialization及structured failures；identity僅離線overlay。

驗證：82.NET＋14Python有效RED及原stub/test snapshot、完整1916/1.NET和376Python、真Roslyn30/7/280/0；1JSON、兩轮3381 append、真CHECK rollback/retry、final10144/SEQ10144。請獨立由原件重算全部13欄與23sum，核rollback snapshot、reference/schema、原件hash及duplicate未定順序限制。
