# 校4 第二agent審查範圍

Reviewer：root（本輪唯一writer為school4 agent；不另spawn）。請核對本slice legacy／契約／17欄SQL、current/dedup/first-period與lookup參數、pure/effect邊界及有效RED、真來源兩輪／rollback/retry證據。精確staged檔案列於`school4-staged-files.txt`。

Legacy：`ImportExcel/OpenData/School/FrmMoeLectureInfo.cs`、`Public.cs`、`Specifications/InactiveSchoolSpecification.cs`、`Queries/UniversityQueryService.cs`、`IP_Web.Service.System/UniversityMtlService.cs`；新路徑為`src/cli/src/.../MoeLectureInfo*`，契約`school-moe-lecture-info.contract.yaml`。

驗證：原66.NET/6Python RED、4warnings/3query/6oracle增量RED；17真SQL query cases含U202F失敗修正證據；完整.NET1,834pass/1既有skip、Python362pass，排版token不變與73targeted PASS；真Roslyn29types/7bindings/0error。4JSON／雙輪／各profile真CHECK rollback/retry、root原件openpyxl獨立全欄與snapshots重算PASS。

核定差異：shared v3 key lookup、atomic sequence、ReadSource materialization/clock、structured guards；CP950/DB identity及reference Unicode-state為明示offline overlay/synthetic。正式schema/reference/部署未驗。不得push或擴及校5。
