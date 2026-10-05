# 研6真實來源隔離驗收獨立複核

日期：2026-10-05。結論：PASS_OFFLINE_ALL_17_PROFILES。正式schema與reference仍為NOT_VERIFIED／NOT_RUN。

執行agent receipt SHA-256：`582ff3ec0fb80d9c942b5ca14c77c3e4c5135dc09c5c62612a793abc61cd67c3`；產物位於 `src/cli/.local/research6-replay-20261005/`。

root另寫独立驗證程式 `/tmp/research6-root-independent-verify.py`，沒有import或呼叫執行agent的source oracle／compare函式。直接重讀17份原始Excel、核SHA及596來源列，以完整reference snapshot重建全active master與三個LEFT JOIN，依Legacy路徑token、補零規則、固定113年度及主從grain產生預期資料。

- 17份JSON主14／從9欄逐格、七個來源數值欄及主從合計、稽核时间窗口與identity placeholder一致；每份JSON前後两表與七參照表全欄相同。
- 第一輪及第二輪各17份來源，無reset；每個append區段主從逐欄、有序identity與金額／件數合計一致。來源列與模擬cohort補零列均核對，sourceRowCount與profile一致。
- 五個schema負向（audit欄名、nullable、precision、scale、identity）均精確exit2／TargetSchemaMismatch，還原後完整sys.columns等於起始schema。
- 指定第二表CHECK失敗精確exit2，issue包含 `CK_RESEARCH6_ROLLBACK`；rollback-before、failed、cleanup兩表全列與七參照表一致。主表identity前進證明第一個bulk曾執行；identity gap不視為rollback失敗。解除constraint後retry逐欄通過。
- 最終主表2011／明細8041列，各含1列sentinel，其餘精確等於兩輪來源及補零加一份retry；無額外列。SYS_SEQ整列及其他六張reference全欄不變。

root又直接唯讀查詢固定container `ed698a7626327afa1128d7c600cb277e84e3d3a54fadea54ac655c63a6c29935`、`127.0.0.1:14357`、`IPWEB_RESEARCH6_20261005`：DB_NAME正確，當前兩表所有欄與final snapshots完全相同，七reference表也一致。执行lock142個runtime／binary／normalized／原始來源雜湊於重播後全部保持。

独立結果：`/tmp/research6-root-independent-result.json`、`/tmp/research6-root-live-verified.json`。本結論覆蓋17份真實來源及明示模擬校群、identity／collation overlay；不等於正式校群、正式schema或上線驗收。保留固定113補零與同ID snapshot SQL未定tie-order的Legacy限制。
