# CLI closeout：Linux legacy hook 範圍不符

版本：1.1.0；日期：2026-10-01；狀態：本批CLI驗收已隔離通過，repository hook portability追蹤未關閉。

## 事件與證據

境外生closeout的staged diff SQL／secret檢查通過，根目錄測試因舊net48 Web專案缺Microsoft.WebApplication.targets而失敗。實際錯誤MSB4019在slnOpenInfo/OpenInfo.csproj:1751。原始本地紀錄在/tmp/foreign-closeout-hook.log與/tmp/foreign-root-test.log；並非runtime／MSSQL資料驗收失敗。

## 根因、處置與驗證

| 項目 | 判定 |
| --- | --- |
| 根因 | repository hook把.NET10 CLI修改送入Windows/net48全solution；Linux不具Visual Studio WebApplication targets。 |
| 影響 | 本輪hook無法提供legacy全solution green；本批沒有修改legacy專案。 |
| 隔離 | 原設定與hook保持不變，只對本次提交程序停用此不適用hook；SQL／secret與staged whitespace事先獨立檢查。 |
| 已做本地驗證 | 完整CLI561／561、Python39／39、build、Roslyn、隔離production-DDL MSSQL488766筆與113分組三方parity、25欄schema通過。不是略過本批測試。 |
| 保留限制 | 不宣稱legacy full-solution測試或遠端CI已通過；沒有因本批範圍而變更共同hook。 |
| 後續 | repository維護者另行處理Windows legacy runner與CLI runner的hook範圍選擇；未將此治理改善偷渡成migration runtime變更。 |

本輪沒有重試不支援的Windows建置迴圈；第二位agent review及完整資料驗收提供本批收尾依據。環境限制與已完成驗證亦記錄commit body與handoff。

## 助學金批次重驗

同日助學金stage完整CLI594/594與Python64/64、build、Roslyn、isolated SQL1212全欄parity通過。手動pre-commit的SQL/secretcheck通過，root `dotnet test --no-build`仍不適用：本次同時有MSB4019缺Microsoft.WebApplication.targets，以及legacy .NETFramework4.8測試DLL不存在／invalid argument；已以本輪實際log核對。新紀錄/tmp/assistance-closeout-hook.log、/tmp/assistance-root-test.log；本批無legacy專案變更。不修改共用hook、不宣稱remoteCI通過，只對本次程序暫時停用該legacy hook。

本批順序缺口已補正：初次contract CHANGELOG與guard projection晚於填充，完整green早於正式architecture判定；已暫存fill、空stage26red、重新填充、Roslyn、完整green。Python64基線發現既有stale module import：測試目標由Dockerwrapper轉為已存在canonical acceptance_db.university_seed，assert完全保留，64/64。

## 住宿批次驗證

同日住宿CLI618/618、Python70/70、build0error、Roslyn10checks／完整329→兩輪658／21欄與43桶parity通過；CITY明示使用授權模擬，正式reference NOT_RUN。沿用本文件已確認的root legacy hook環境限制；本批precommit驗證另記review-process，無legacy工程修改，不宣稱legacy全solution或遠端CI。

## STUDB休學批次

CLI642/642、Python73/73、build0error、freshRoslyn9checks、source631→DB兩輪1262／17schema／8桶／實際failedBulk+SEQrollback通過；SYS_HEIP degree明示授權simulated，realNOT_RUN。沿用Linux legacy hook不適用範圍，SQL/secret/stageddiff本批檢查，無legacyproject修改，不宣稱legacyfullsolution或遠端CI。

## STUDB退學批次

完整CLI666core與analyzer9、Python78、build0error、Roslyn9、source633→DB1266／17schema／8桶／實際failedBulk/SEQ回滾PASS。沿用既有Linux rootlegacyhook範圍限制，stageddiff／SQL／secret另實際核對；本批無legacyproject修改，沒有遠端CI聲稱。HEIP明示simulated／正式NOT_RUN。

## 在學生批次

完整CLI706含analyzer／Python82／build0error／Roslyn9、147source→2352／13schema／8桶／1062zero／actualBulk與SEQ回滾PASS。rootlegacyLinux不適用限制沿用，SQL/secret/stageddiff實際檢查，不變更sharedhook／legacyproject／不宣稱remoteCI。

## 休退學artifact標識／oracle守則修正批次

兩identity＋兩lexical有效red後修正；freshRoslyn兩slice各9／CLI708／Python84／build0error／真實JSON重播631與633／兩DB全欄與numericoraclePASS，DB/SEQ無變。rootlegacyLinux限制沿用，SQL／secret／stageddiff實際檢查，不更改sharedhook，不宣稱遠端CI。
