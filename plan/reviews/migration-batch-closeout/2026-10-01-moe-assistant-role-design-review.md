# MOE 學17／18／19：填充前設計審查

日期：2026-10-01。依既有 shared SOP／migration-batch-closeout，審查三份1.1.0 contracts、narratives、moe-assistant/contract-qa.md，以及三個現有 stage／ValueParser／SQL adapter／model／DDL 和 legacy Forms。Runtime 尚未修改，本 reviewer 不改實作。

## Verdict／必要補充

**設計方向核可；正式 red 核准待以下 QA 明列。** 均可沿現有泛型 Seed 完成，不需要新 parser engine／allocator／public business helper。

1. 學18 DECIMAL(10,0)／(10,2) 須驗原 AwayFromZero round **之後**的上界：NT9999999999.49合法、9999999999.5報AmountOutOfRange；HOUR99999999.994合法、99999999.995報HourOutOfRange。另驗exactmax、blank／NULL→0、negative仍原InvalidAmount／InvalidHour，以及晚來源row超界不進Prepare／Commit。Count原Int32非負policy與integerliteral維持，不能混成decimalbound。
2. 三SQLadapter late-row checked RPT_SEQ反例外，須有合法Int32Max結果control；原MAX查詢／transaction及SEQ_RPT分配能力保持。驗DataTable完整materialize前不開始Bulk，overflow不得寫入／Commit；不因本批改成新sequence-to-RptSeq政策。
3. Typed Shape以兩個不同school／source rows驗school-major2／5／12、所有targettokens／counts／NT／HOUR及zero保留；不用targetRow copy／rename假造ruled。檔案dataSource判定先於壞row、missing school先於numericerror、aggregate／spacer／footer不覆蓋reader year-carry-forward的controls需明列或引用既有tests。
4. 填充前current-sourcefacts pin本次各raw／normalized／profile／manifest與beforeactualsource，與舊contract provenance分開；不以同sheet名稱或檔名認定同source。QA「其餘19仍逐項」需明示為本批3完成後的數字，當前仍22open，不先關進度。

## 已確認的角色與政策

- Rules每accepted source一筆typedruled，保留year／university／workingmonth／numeric／sourceorigin business normalization及既有schoolport；Shape負2／5／12target分類與原順序、zeros。DataSource是來源context，留Rules合理；不能以「ruled禁止target分類欄」誤禁sourceorigin或identitykeys。真正assistant／category／salarytokens留Shape。
- Prepare仅technicalplan、temporarykeys／serial／audit；三張表由各既有persistenceport單transaction提交。沒有companiontable或derivedsummary，不能套用上一STATfamily的新雙集合設計。
- Report-onlyparser private化適當；學19GeneratedRegex仍可在partialstage private使用。HeaderMapBuilder有Reader recognition及Validate兩consumers，是純header結構共用，contract足以說明必要性，不能加入numeric／lookup／target判定。
- 現三SQL已有同context／transaction的MAXoffset讀取，SEQ_RPT供businesskey，並且sequentialdual-source承接正常；本批只checked placeholder＋offset以防Int32wrap，不另換key策略。MAX的既有SQL保持，現有並行互斥能力不擴張承諾。
- 學17strictcount；學18／19blank／NULLcounts→0；學18NT與HOUR先nonnegative decimal parse再AwayFromZero round0／2，新增storagebound是必要DDLdiagnosticguard，不能提前拿rawvalue比較、改成truncate、或改原invalid／negativeissue。
- Sourcefullpath判定的高教優先於技職／技專、unsupportedfail，既有readerheaderprofile、year-onlycarry-forward／aggregate／spacer／footer政策保留。不以legacy某單一路徑或helper可見性決定新業務政策。

## SOP 後續 gates

上述QA補充核准後，baseline-compatible正式red需成功編譯；typedrecords專屬fixtures補足source／Shape各角色直接行為驗證。三actualsources／雙profile完整before JSON與DBcoverage需先完成才fill，不能拿missing-school skip或不完整來源當等價基線。

Fill後freshRoslyn semantic0errors／學生26/182／會計11controls，Apply不造targets、Shape無parse／query、Prepare不expand／group、helpersnecessaryscope及七Seedbinding獨立gate，再fullCLI／Python／build。之後獨立rawlexicalcells／orderedwholeplan／每列2/5/12numericoracle、3DDL／model／DataTable／actualDB全13/16/15欄、雙source兩輪、keys／SEQ、actualBulkjointrollback／missingschoolfailstop，最後stagedindependentreview才finalcloseout。

FormalreferenceNOT_RUN，source-derivedfixtures按使用者授權tier，不稱正式reference或production驗收；其餘pipeline維持open。

## 補充複審與正式 red 核准

**Contract／QA design gate PASS：可執行正式 compiled red，再依 SOP 填充。** 先前四項QA補充均已明列：round之後邊界／合法Int32Max／late-rowzeroWrite、雙校source-major與tokens、dataSource與lookup錯誤優先、reader carry-forward controls，以及當前22open／本批完成後19的時態。

Reviewer獨立核 `source-manifests.json` 六個profile的raw與normalized檔案hash均exact，六profile對應三個distinctcurrentrawSHA，dataChecksum與sourceprofile各別pin。學17normalized73／74、學18 74／74、學19 804／888原rows數不能直接當每階段acceptedcount；reader原year-only／aggregate等政策決定acceptedgrain，最終oracle應按該政策獨立重建，不能為湊rows改reader。

新增學17schemaalignment **核准**：canonicalDDL COUNT nullable，既有DataTable已optional，DataModel目前int確有不一致；只改infra int?與DBNull materialization，businesscount仍required非負Int32。QA已規定先compiledreflectionred再fill，另需nullableDBNull合法control及實際13欄四方alignment。這是必要schema對齊，不是新增缺省count業務政策。

主agent提供完整before雙sourceJSON／DB294／735／20304及SEQ成功；本設計review不將其先當finalacceptance，後續fresharchitecturegate與独立全來源／schema／two-run／actualBulkrollback仍必須完成。Runtime尚未填充，沒有以本PASS預簽實作或正式reference。
