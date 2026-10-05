# 研3隔離驗收依賴

候選新container udb-acceptance-research3-20261005，127.0.0.1:14361，IPWEB_RESEARCH3_20261005。僅新庫bootstrap執行00/01/02/03/90；不跑04、不reset既有容器，不連正式DB。SQL render後另送root審查。

| 物件 | 實際責任 | Schema／seed來源 | 核對及reset界線 |
| --- | --- | --- | --- |
| SYS_B_UNIVERSITY | readonly全表ID/key/name snapshot，零filter | shared ERD；兩來源61技專+52高教ID聯集，SIM-key與明示模擬名称；某來源列設ACTIVE=N/IS_OLD=Y | bootstrap時建置一次；來源仍應命中key，完整rows前後不變 |
| SIRD_RESEARCH_AUTHORIZATION_STATISTICS | 本slice15欄bulk target | ERD15欄＋D03 identity(101,3)/CP950 overlay；nullable只REPRESENTATIVE_UNIT | 起始空；schema負向於空表可逆，兩輪不reset；sentinel／既有列保持 |
| SYS_SEQ | 同transaction業務key配置 | shared baseline SEQ_RPT0 | 保留sentinel之後起點；每成功輪增加861；bulk fail回滾同交易NOW_VALUE；不reset |
| SYS_B_PERIOD/SSYS_COMBOBOX_LIST/OPENDATA_B_SBRD_UNIVERSITY_MTL/SYS_RPT_MST/SYS_SYSTEM_DET | baseline readiness，本slice無query callsite | shared renderer fixtures | 保留完整before/after，不能當formal reference |

正式schema/reference仍NOT_VERIFIED/NOT_RUN，identity與CP950僅核准offline範圍。原Excel與normalized逐格，獨立原XML exact count oracle按來源列×七固定序展開；所有15欄／筆數／七合計／business key／identity步進／audit一致性均驗。JSON不消耗sequence，不改report/reference；InvalidCount以真CLI確認exit2及結構化原file/row/column/raw，SQL目標與SEQ全保持；兩輪不reset後真CHECK故障需證明sequence配置在交易內且與row一同rollback，解除故障retry。
