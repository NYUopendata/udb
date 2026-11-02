# 研2 bootstrap 候選審查包

狀態：ATTEMPT1_REVIEW_FAILED_CLASSIFICATION_IDS。Root發現共用baseline把中文分類當ID，雖然join可跑但不符合研2consumer Public/Private/Reg/Rel/Tech；此bundle不能使用。原目錄及以下hash完整保留作失敗審查證據，不原地覆盖；修正後另建attempt2。R15新setup邊界9案RED經root核准後fill；9案green `/tmp/research-2-setup-green.xml`，完整Python suite `/tmp/research-2-setup-fullgreen.log` **305 passed**。未建立新container、未執行SQL、未commit/push。

## 精確產物

目錄 `/home/cys/core/projects/udb-research/src/cli/.local/research-2-acceptance/bootstrap`；DB `IPWEB_RESEARCH_DERIVED_20261003`。預留container `udb-acceptance-research-derived-20261003`、127.0.0.1:14348，尚未run。

|產物|SHA256|
|---|---|
|00-create-database.sql|5513daa27bbeb9c488cd244050aae0b96033dc3dfe20c7f7603afd20190ea15d|
|01-shared-reference-schema.sql|756706544d853e6f9dedfb14303d27137437b0771163a8cbfc824d49492727f2|
|02-slice-target-schema.sql|debd81a553f52a312dc31354cb07c5a021dd229f6ef62e0c5bbbeb00a955d10e|
|03-reference-seed.sql|64c0625346dc970de37ab5e580b7c3d13ecc5e412605763a32e9df5cf34d04e3|
|04-reset-target-tables.sql|f40d55ddbc6c03174f161f95573d8921f984e0ce94cfdebd8c1451a3c357c746|
|90-verify-bootstrap.sql|61b26f18edafd0d7b50d5a87e5ec3df8eb6413f26a5ece442eb90d1379f09073|
|bootstrap-summary.json|8fdd24a23d92dafbd186df2cd268cb1d679ba240245e98f6562aac862c355524|

六檔實hash已重新核對manifest一致，manifest slice contract指向研2正式契約（包含所有原檔路徑/SHA），其hash亦一致。Setup保留baseArtifactSha256及teacherDdlSources；00/01/04 bytes不變。04只是既有renderer產物，operations不執行，禁止拿來reset研1/研2。

## 生成及責任

原112會計workbook唯讀copy到 `src/cli/.local/research-2-acceptance/reference/single-112-school-list.xlsx`；不更動原檔，copy SHA相同。沿既有bootstrap renderer：

```sh
python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/research/report-migration/research-2.contract.yaml --target-table SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT --output-dir src/cli/.local/research-2-acceptance/bootstrap --database IPWEB_RESEARCH_DERIVED_20261003 --university-source-dir src/cli/.local/research-2-acceptance/reference --period 112/1=PERIOD-112-1
```

然後只由獨立 `acceptance_db/research_derived_bootstrap.py` append_bundle追加setup artifacts。Reader/oracle沒有write_text/write_bytes。該小型setup先驗六檔SHA、原view SHA、已擴充標記，再完整記憶體組好02/03/90與manifest後才寫generated文件，不execute SQL。

## Schema 與資料來源

01採完整共用ERD七表；02保留研1 raw完整DDL，僅明示RPT_SEQ IDENTITY(101,3)離線假設；另外三teacher完整ERD原文，teacher RPT_SEQ是fixture明示數值，不宣稱identity正式metadata。總計11表（manifest原baseline7＋target1、extension viewInput3），加原研2view1。

原view markdown SHA `e3ab3ed264a4735cd344e25b16a286840b73ad4d4f138295e24b4f33242b9391`；僅移除Markdown包裝及外圍空白、抽出SQL字串SHA `9eedb7ad87c7215d471babc1a0d0327abd9ce79f459ccb50967e18fe70f2aecd`，保留原業務SQL。MTL仍本地projection表，不建任何正式跨庫連線。

03原有162校均取單一112清單、fixture UT-key/Current；三教師表只有整合表156個view-input fixture（112 cohort78×Full/Part），真來源COUNT聚合16188/16177。Period/school/regular/count有原始資料依據；其餘RPT_SEQ/businesskey/department/nation/age/education/rank/gender/audit皆technical fixture，不宣稱teacher migration。兩歷史teacher表保持空。

90在shared gate後追加三teacher存在、兩舊表空、156列及view存在檢查。**仍須建立後/import前補實DB identity/schema15欄/collation與162學校完整性及156教師逐值核對，不能把此bootstrap檢查當完整驗收。** 實SQL scalar decimal/CI特例亦尚未跑。

4校metadata mismatch、歷史12缺碼、105–111教師缺與formal reference NOT_RUN均保留，不縮74校、不承諾全15欄已通過。待root逐檔review核准後才可呼叫core/operations建全新container。
