# 學生待辦：來源釐清與逐批 SOP 遷移

Version: 1.5.0；2026-10-01；使用者授權：釐清後逐一依 SOP 遷移。

來源範圍：本地core/plan-work/匯入資料實體副本，114清單800 worksheets；live核對候選前12列header及source hash。不是只看worksheet名稱，也不是宣稱全世界沒有其他來源。舊openinfo mount目前No such device；本地實體來源可讀，無需變更mount。

| 批次 | 項目 | 狀態／前置條件 |
| --- | --- | --- |
| 1 | SIRD_ASSISTANCES_FOR_STUDENT | 新找到正式114提供之113學年度技專明細，原始13欄、legacy10必需欄皆對上；學期113/1、TVEDB、303來源列。完整SOP／review PASS，先commit再下一批。 |
| 2 | STAT_ACCOMMODATION_STATUS | 七stage與完整source329→兩輪658／schema21／43桶PASS；CITY使用者授權simulated，realNOT_RUN；finalreview PASS／commit `f36f38effa134d572fead830c4515945a8a73e36`，正式SQL到位另行重播。 |
| 3 | STUDB 休學學生狀態追蹤 | 實體來源631、YEAR113、SYS_HEIP八學位模擬／正式NOT_RUN；七stage／schema17／两轮1262／failedBulk-SEQrollbackPASS，finalreview PASS／commit `d04b43c3108469bdef91ca187e1b5786288dd703`，下一批退學雙入口。 |
| 4 | STUDB 退學學生狀態追蹤／ChineseDegreeDropOutStatus | 使用者批准表頭誤植採退學、broken alternate由canonical承接；完整633→1266／17schema／8桶／1899subtotal／failedBulk-SEQrollbackPASS，HEIP模擬realNOT_RUN，finalreview PASS／commit `77b9ff7333dfd4289961d2a371bd05b5bb77ea90`。 |
| 5 | STUDB 在學生統計 | 147×12 exactrenameonly、固定八code無lookup、1176細列／兩輪2352／13schema／1062zero／actualBulkrollbackPASS，finalreview PASS／commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa`。 |
| excluded | SIRD新生來源、校外實習、輔導、程式設計學程 | 使用者2026-10-01明示不用migration；OUT_OF_SCOPE。 |
| superseded | SIRD_ACCOMMODATION_STATUS | 使用者住宿採STAT數據，本路徑SUPERSEDED_BY_STAT；由新增STAT住宿slice承接。 |

[來源事實](source-revalidation-2026-10-01.json)。每批：reverse → contract／QA → red → implementation → Roslyn架構 → green → schema → bootstrap → normalized source／JSON／MSSQL／numeric parity → review → checklist/evidence → commit/handoff。

已完成報表的全域stage職責補審另列follow-up，不與這次新slice完成度混同。來源／credential／巨大輸出不提交，符合原temp規則。

in-scope importer待辦0；JSONartifact標識／oracle lexical修正已驗收；後續正式reference與SQL重播／既有全域role補審，不新增migration入口。

在學生實作commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa`；四排除與兩取代維持使用者決策，in-scope pending0。

休退學artifact identity與oracle原空白保留收尾：[修正packet](studb-artifact-identity/)，完整CLI708／Python84／source重播PASS，正式reference NOT_RUN。

artifact身份／lexical oracle修正commit `54c186f7118e58114a549cf0414948ddd3e7df37`，全review PASS；僅保留正式reference／SQL新庫重播與既有全域role補審follow-up。

## 既有學生 report role 復核序列

使用者第3項授權覆盖全部26pipeline；每family contract／QA→validred→fill→freshRoslyn gate→fullgreen→source/DB acceptance→review/commit才下一批。EF0120效果宣告已提交；StatStudent Normal／Graduate完整SOP/finalreview PASS。下一StatStudentRetentionRateStatistics，接STAT Suspend／Dropout（Shape展列＋derived summary／RPT_SEQ）；其後三Moe、其餘SIRD與Internship，最後四已Shape正確SIRD及六近期slice重審query/helper/所有角色。順序可因同來源/邊界風險調整，但不跳SOP。正式reference／HEDB source deferred保持獨立。
