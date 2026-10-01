# 四條既有 SIRD：獨立 oracle／before review

2026-10-02。唯讀review verify-acceptance.py／八sourcepins／beforetextlossfacts／13Python adversarialcases；未改tool／runtime／DB，未跑import／reset。

## Findings／verdict

**Tool與完整before gate PASS；初審1項P2已closed。** 不簽尚未執行的aftertwo-round／actualnegative／finalcloseout。正式referenceNOT_RUN。

初審P2：原losses→dict未限制unique／44count／kind／column／NFKCconversion，duplicate會silent覆蓋，擴成COUNT或其他slice例外也可能被接受，不能忠實表達限定44StudyNamepolicy。修訂validate_legacy_losses強制exact44、exactfieldset、Study／DEPARTMENT_NAME、合法RptSeqrange、source!=actual／FormKCexact、unique索引；main只透過validator建allowmap。新增duplicate／數量上下界／wrongkind或field／notNFKC／identityregressions，獨立13tests全PASS。實際原44pins此前已核正確，finding是驗收守則缺口，未把目前資料宣稱錯誤。

## 核對能力

八localmanifest逐欄對repositorypins（只paths／generatedtime可搬移），raw／normalizedhash重算。独立OpenXMLlexicalcells完整raw→normalizedmatrix，僅既有skipBlankSpacerRows允許，sourceidentifier／numerictext在lexical證據不先trim。Businessexpected再依既有trim、mapping、固定2／2／4／10source-majortokens與zero建立wholeorderedJSONplan；artifactschema、tablename、dryRun與三lookupmodes exact。

Readonlysnapshot educationcode-first排序TOP1後判Key，只missing／blankkey才namefallback、不skiplatercode；nameTOP1blank不能跳過latername。Master YEAR／SEMESTER／ACTIVE='Y'原TOP1 ORDER先選首key再判空。Keyonly政策不額外要求Id。Expected各SQLcolumn由獨立sourcefieldmapping生成，actual欄set必exact expected＋TRX_DATE，每值exact、RptSeq／businesshexkey由原一輪／兩輪排序與globalSEQ重建；不是rowcount／buckets代替全欄。TRX_DATE僅原clock格式檢查。

四phase mandatoryprobes缺一即fail；actualsys.columns exactcanonicalDDL SQLtype／null／byte length／precision／scale／順序，再核model／DataTable CLR／nullable／stringcapacity，不由model String猜SQLtype。Before只允已確認Study modelCOUNT false→true、Delay DataTableCOUNT true→false的本地比較修正；原probe檔不改，after無例外。Integercomma／非負Int32／signedzero／blankpolicy與source期待保持，沒有percent／decimal／trailing-sign放寬。

Before44uniqueStudy DEPARTMENT_NAME source／actual／rowpins必完整觀測，After僅source-derivedStudyDepartmentName FormKC且DB全欄exact，不沿用legacycodepage容差；其他name保持。No-global-normalization／no-global-ban-questionmark。八來源真實currenthash獨立於舊contracthistoricalevidence，正式referencefixture不可升格。

## 獨立執行

`python3 -m unittest discover -s src/cli/tests/python -p test_sird_existing_role_acceptance_oracle.py`：13／13PASS。最終新版 `verify-acceptance.py --workdir /tmp/student-sird-four-role-20261002 --before-only` exit0，stdout保存 `/tmp/sird-four-independent-architecture-before.json`，與workdir before-oracle.json exact：八profileslexical／wholeplan、Exchange23408／Joint8894／Study64044／Delay127810全欄與keysSEQ224156、44限定beforeloss、24／26／19／21 mandatoryschema對照PASS。Fullsourceafter目前NOT_RUN，不將before或toolsPASS當after／rollback證據。

## 後續final驗收

Aftertwo-round須同sources／declaredNamechangewholeplan、四表全部schema/model/DataTable、orderedallfields／targethexkeys／SEQ448312驗證；JSON應零DBsideeffect。ActualBulkfailure與missingSchool／education／masterstructuredfailstop需四表／schema／fullSYSSEQsnapshot不變及完整reference restore。Oracle目前核SEQ_RPT值；fullSYSSEQ／其他schema不變由negativecapture／finalreview全bytes核對，不能只以NOW_VALUE或count宣稱jointrollback。完成後另交stagedfinalhand-off；正式referencesNOT_RUN。
