# 研7最終獨立Review請求

請root以code review及legacy equivalence角度覆核本批，列findings或明示無阻擋findings與正式限制。不要把既有dirty整檔stage。

批次：14研7來源320列、category2/investment0/r6尾2、fixed113補零；七角色（共享ReadSource/Commit/ProjectResult+研7四stage），唯一共表ISpinOutPersistence/JSON/SQL。鎖Contract→stub63RED→Expected lock→fill→fresh Observed→1826 .NET PASS/1formalSKIP、406 Python PASS；兩輪真Excel/SQL全欄/合計、schema5負向、child真rollback/retry已root Gate4 OFFLINE_ACCEPTED。

Legacy：ImportExcel/OpenData/Research/FrmSirdSpinOutAndCooperativeInfo.cs；OpenDataInputModel/Research/SirdSpinOutAndCooperative/{Commands,Entity,Repository}；Queries/UniversityQueryService.cs。新runtime：src/cli/src/IPWeb.AccountingImport.Cli/{CommandLine/CooperativeCommand.cs,Research/CooperativeImporter.cs,Research/CooperativeStages.cs}，contracts/Research/CooperativeContracts.cs；共享研6runtime未改。

精確交付範圍：src/cli/docs/research/report-migration/cooperative/delivery-files.json。shared-head.patch為對HEAD只加入研7變動的index patch；shared-delta.patch為此次在dirty working tree追加的純delta。未stage，root review後選擇性stage再git diff --cached --check與hook。已有git diff --check PASS；build/test/log與實際命令見skeleton-red.md、architecture-review.md、acceptance.md、usage.md。root負責最後scoped commit與同closeout hash receipt。

已知刻意差異：未知校/超精度提前整批拒絕、warnings不改數值、兩表同交易、ERD trx_user、category混合filename拒絕；均Contract核准。正式schema/reference NOT_VERIFIED/NOT_RUN；identity/CP950與SIM-key是離線overlay。shared SQL error文案仍有研6字樣但code/rules正確，本批保留。

重點：入口無旁路、shared DI/port正確、七stage順序、warning lifetime、category1與既有列保持、schema與rollback實證、原Excel不改及dirty範圍隔離；四gate現成review不取代最終scoped diff檢查。其他研2metadata/歷史分母與研3candidate未解除。
