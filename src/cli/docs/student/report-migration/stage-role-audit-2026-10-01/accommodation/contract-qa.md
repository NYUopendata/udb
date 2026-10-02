# 住宿role／QA

相同STAT原校8/9兩profiles166+163，17欄全lexical／wholeJSON329／before兩輪658／21schema/model/probe及SEQ PASS；subtotal987及ratio329check無異常。固定sourcepins，不用float容差改值。CITY22已授權simulated、校150fixture、master114/1一筆，formalNOT_RUN。

| Gap | Contract action | Observable red/controls |
|---|---|---|
| Validate解析Year與跨profileMixedPeriod業務 | Apply第一private pre-scan，在任何lookup前、原error順序聚合 | Validate接受badyear/mixed；Rules InvalidYear/MixedPeriod與兩query0；metadataGrade／Semester enum及MissingCell仍Validate |
| Prepare Round(sourcepercent,4) | Rules留原parsedpercent；Shape targetround4與signeddecimal10,4容量；Prepare只projection | Rules1.23445保持／Shape±1.2345 red；Prepare注入typedtarget原精度不改red；±999999.99994合法/.99995carry拒絕及DecimalMax合法parse但target拒絕 |
| unchecked ConvertInt32(hex)−1 | 原allocator先wide減再checked Int/nonnegative，全部DataTablebeforeBulk | key0/2147483649/FFFFFFFF及lateoverflow零Bulk red；key1/101/2147483648、lateDataTablelength controls |

保CurrentCulture及原NumberStyles，invalid/overflow count和decimal仍單欄0，negatives保持；unknownCounty原empty、不改missingfail，query兩TOP1/noORDER／county無ACTIVE保持；Shape1source→1target（campusduplicates/N1order保留），跨兩source單plan／transaction。ProfileGrade/Sem合法枚舉是SourceFile格式檢查，Year／MixedPeriod為內容業務；混合missing/header/profile與business錯先Validate停止，僅structural-clean保持原period全集，契約明示差異。

Guardrails：多profile同table單boundary apply；sourceHeaderMatrix5→17／sourcelexicalpins apply；verification-only source小計/ratio apply不替代來源percent；no transforms／NFKC skip保持exact source和county語意；summary skip原單table；readonlyquery/persistenceports已符合skip新增但完整審查；numeric CurrentCulture apply測en-US與fr-FR；fullschema/21allfields／8numeric apply；same-source2round、actualBulkjointrollback/lookupfail/allocatorlateoverflow apply；容器override／正式CITYreplayNOTRUN apply。Runtime只stage與adapter，query/contractsDTO/Seedcore不擴充。

Oracle lexical parser限定已pin來源Invariant/en-US（實際CLI CurrentCulture空名稱、小數點.與group逗號），不宣稱通用fr-FR；runtime CurrentCulture en-US/fr-FR由C#cases保持。actual.NET10 probe18token／兩文化：96bit scale<=28 ties-even parsing，max正負／overflow／長非零fraction；int用未量化原值獨立判whole，防decimal round誤收長尾。Python6adversarial及18 en-US probe精確PASS；目標round4仍AwayFromZero。
