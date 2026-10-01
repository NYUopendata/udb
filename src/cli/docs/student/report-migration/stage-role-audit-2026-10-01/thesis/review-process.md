# 論文 review 作業過程

2026-10-02：原兩source3667／949、全JSON／DBmaster4616／detail60008／SEQ64624 baseline先保留；原runtime與7wrapper Roslyn0errors。contract1.1.0及QA經独立review PASS，補13metrics互異/zero、兩parent、百分比邊界、name-first/errorpriority、bothDataTables-beforeBulk。

測試產生器placeholder首次誤將大寫SYSTEM片段取代，三SQL字串controls誤敗，已在正式red前修正，runtime未變。正式unit40=11assertfail29controls／functional7=2assertfail5controls，合47compiled、13assertfails34controls；TRX留獨立workdir，無compilefailure作red。填充僅核准Rules/Shape/Prepare／privateparser／readonlyQueryDTO／decimalcapacity／checkedoffset／bothmaterialization。

首次必要build0error，既有測試56warnings保留；CLI essentialbuild0warning0error。聚焦unit40／functional7 PASS；query技術guard再強化為constructor readonlyport/QueryDTO init-only檢查（同baseline能力缺失，非presence-only型別測試），runtime不變。Fresh Roslyn26/182 0errors／wrapper7→6，獨立architecture gate PASS才完整CLI996／Python116／build0warning0error。全source before/afterJSON exact，兩輪master9232/detail120016/SEQ129248，16/7schema全欄／13桶／parentkeysPASS，獨立oracle PASS。

Actual第二Bulk失敗、missing school與name/code兩systemreference均fail-stop，兩表／兩schema／SEQ五snapshot hashes不變；reference scope完整restore。Final staged review PASS，無阻擋 finding；獨立核對 staged bytes、完整 oracle、負向快照與 live DB。

Staged secret hook將oracle局部變數`token`的條件冒號誤判secret，已單純改名lookup_value，未跳過secretcheck；Python116重跑PASS並重驗hook。
