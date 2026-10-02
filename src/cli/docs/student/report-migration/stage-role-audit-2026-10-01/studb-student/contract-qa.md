# 學基庫在學生 role／QA填充前

| Gap／必要性 | Action | GWT觀察 |
|---|---|---|
| Validate混Year業務metadata | Apply首privateprecheck，保原InvalidYear/nullrow/Year/message；typed混錯structure先 | Validate年0/-1可過結構，Rules0lookup；CLI原positive inputgrammar功能test不改 |
| Rules已產target學制codes | 原ProgramCount欄改SourceHeader，Rules只八literal sourceheaders/counts，Shape才固定映射八codes並展列 | 8Rules sourcepayloadnames、8Shape映射逐code；source-order／8school-major／0列保持 |
| Shape無真容量 | DataSource/UniversityKey/EducationSystemId各12字 | 13字Rules保→Shape FieldTooLong rowfield；12字signedcounts及lateShape無Prepare/Commit |
| Adapter unchecked hex−1 | 原private wide−1checked/nonnegative全DataTable前Bulk | 0/overflow/lateoverflow不Bulk，2147483648合法IntMax，12字businesskey原allocatedhex保 |
| helper/query是否必需 | 原Rules localTypeDescriptor／existingreadonlyuniversity port／Seed7roles不變 | quote/whitespace/signed/hex/default0/invalidfailfirst保持，no degreeport/helper/mock；originalparameterizedRIGHT paddedId/ACTIVE/noTOP/noORDER/key-and-nameprojection/QueryFirstOrDefault/firstblankfallback |

已完整讀legacyform/create/batch/domain/parser、CLI/Seed/Support/ports/DTO/model/DataTable/JSON/原tests/13ERD/rawsource及normalizer。Source147×12Year114，固定degreecodes無lookup、本來不需HEIP/GIVE_GEGREE；對照只149source-derivedschool。Before原實作完整JSON1176、two2352全13欄/probe/schema/8buckets/1062zeros/SEQ PASS後designreview，才formalcompileAssertred再fill，freshRoslyn/build/archreview→fullgreen→after完整驗收及Bulk/missing/unavailableSchool/lateSEQ/year/lateinteger/lateShape7實際負向回復完整hash及refs→stagedfinal/hooks/impl與progresscommit→下一休學。

沒有擴Seed、new public/helper、fakeDTOcopy、來源全數mustpresentcounts/nonnegative或subtotal規則；optionalcountheader/cell/blank0原policy保留。既有ProgramCount屬alreadytypedsource collection必要，改單field語意以來源名稱，不新創payload包裝。Shape privatecode switch是本stage責任，無額外跨role引擎。原twoRequests transaction彼此獨立，不宣稱跨request原子性；真正formalSQL後新隔離DBsame-source/fullfieldsreplay，當前formalNOT_RUN。

獨立Design QA補強：bootstrap前置 NOW_VALUE > MAX(RPT_SEQ)（≥MAX+1），第一新RPT_SEQ=原NOW_VALUE，no runtime MAXrepair。移sourceheader時原lookup-before-TypeDescriptor次序必須保持：missing university＋bad count 原UniversityKeyNotFound優先，不能先解析數字；新增獨立C#control，原parsergrammar及two-school8order tests保持不重寫。
