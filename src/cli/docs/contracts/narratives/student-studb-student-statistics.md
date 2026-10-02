# 學基庫在學生統計

147校寬表每校展八筆，固定D/MR/MT/4R/4T/2R/2T/5，零人數保留。來源12cells不改，114由sheet title證據明示requestyear。Apply轉換與lookup形成schoolDTO，Shape展列，單plan與既有SEQ/Bulk同交易。無學位lookup。

## Version 0.2.0

Rules原source grain每school八類typedCount保留來源SourceHeader，既有ProgramCount欄EducationSystemId改SourceHeader（完整callers僅Rules與Shape），沒有新增DTOcopy；目標D/MR/MT/4R/4T/2R/2T/5固定對應歸Shape，保原八列次序與0列，無學位lookup、模擬學位或新helper。Typed year invariant由Rules首private擁有，結構Validate/CLI原positive --year語法保持，mixedtyped structural-first明示。Shape補DataSource/UniversityKey真12字capacity及生成EducationSystemId12capacity，FieldTooLong row/field，不truncate/NFKC。Prepare原技術key/audit，SQLadapter private wide hex−1 checked/nonnegative，legalkey2147483648，全DataTable先於Bulk，原transaction/noMAXrepair。

原TypeDescriptor signed／hex0x與&h／trimquotes再whitespace／blankmissingheadercell default0、failfirst、Year114、HAVE_DATAY/ACTIVEN與SEQ/globalbusinesskey保持，無來源小計規則或負count限制；原schoolresolver/key-and-name projection/ACTIVE/noTOP/noORDER/QueryFirstOrDefault/fallback保，no newport/orchestrator。新隔離DBsame147×12 lexical→1176wholeJSON、two2352全13schema/probe/allfields/8buckets/1062zeros/SEQ與actualnegative全3hash／149schoolsrestore，formalSchoolSQL NOT_RUN，學位reference本來不需要。
