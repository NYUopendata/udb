# Gate 3 TRX 證據索引修正

Gate 3 最終測試使用既有 `teacher13-gate3-final.trx`、`teacher13-gate3-architecture.trx`、`teacher13-gate3-allunit.trx` 名稱重跑，測試 runner 明示 `WARNING: Overwriting results file`。最初產出的 `gate3-artifact-hashes.json` 記錄的是先前 run 的三個 TRX SHA；重跑後 evidence 中同名 TRX 已更新，索引未同步，形成暫時不一致。此為索引未跟隨覆寫產物的證據錯誤，並非變更測試結論；先前 RED 與初次 Gate 3 的紀錄仍保留。

2026-10-12 最終 run 以 `gate3-final-unit.log`、`gate3-architecture.log`、`gate3-allunit.log` 對應的實際 TRX 重新計算 SHA 與位元組數，更新 `gate3-artifact-hashes.json`。TRX XML counters 分別為 24/24、37/37、1,549/1,549，三個 exit 均為 0。最終 SHA 分別為 `889081e9609d9aac9f2fe05a3351add9712bb9b4ac9070ebfa54720a3c82b4bc`、`a848d9212de329605b3fd82921b73c25c61dd0b6edfa84436d1e334ed3fb7bfb`、`642036daaa9afb3f0eb79f592e7fac2f966f750d3ce323b9a7b5734595bfa325`。
