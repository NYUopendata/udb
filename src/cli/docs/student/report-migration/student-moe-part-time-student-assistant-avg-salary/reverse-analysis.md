# Reverse Analysis

## Legacy entry

- `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantAvgSalary.cs`
- `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Entity/MoePartTimeStudentAssistant.cs`

## Confirmed legacy behavior

1. target table 是 `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`
2. 每筆 source row 會建立一個 `AvgSalary` aggregate，最後固定展成 `12` 筆 target rows：
   - `獎助生` / `3000`
   - `獎助生` / `6000`
   - `獎助生` / `9000`
   - `獎助生` / `9000-half`
   - `獎助生` / `half-base`
   - `獎助生` / `base`
   - `勞僱型學生兼任助理` / `3000`
   - `勞僱型學生兼任助理` / `6000`
   - `勞僱型學生兼任助理` / `9000`
   - `勞僱型學生兼任助理` / `9000-half`
   - `勞僱型學生兼任助理` / `half-base`
   - `勞僱型學生兼任助理` / `base`
3. `ASSISTANT_IMPLEMENTATION_KEY` 由 `SYS_SEQ.SEQ_RPT` 配發
4. `RPT_SEQ` 需支援 sequential dual-source import，因此 CLI MSSQL persistence 仍要補 `MAX(rpt_seq)+1` offset
5. legacy 會呼叫 `GetsysKey("SEQ_RPT", dataList.Count() * 12 * 2 * 6)`，但 insert loop 只消耗 `prepared_row_count` 個 key；CLI 不複製這個 over-allocation 行為

## Raw workbook shape

- row 1：title
- row 2：group headers
- row 3：salary-bucket headers
- row 4 起：data

Observed quirks:

- HEDB data rows 的 `學年度` 多為 merged blank，normalized workbook 不會自動 fill-down
- HEDB count cells 含大量 literal `NULL`
- TVEDB school block 中間有 blank spacer rows
- TVEDB footer 是 `統計說明 / 備註 / 資料來源` 文字列，不是第一個 blank row
- TVEDB 實際 data rows 是 `804`，不是 `school_count × 12`
- downstream view / combo literals 只接受 `1個月..11個月` 與 `12個月內`

## CLI decisions

- primary path：Python normalization -> CLI import
- compatibility path：reader-side grouped-header flattening
- blank year：carry-forward previous nonblank year
- blank spacer row：skip，不是 break
- `NULL` / blank numeric：coerce to `0`
- `WORKING_MONTH` canonicalization：
  - 移除內部空白
  - `12個月` / `12 個月` -> `12個月內`
- `data_source`：依完整路徑或 normalized artifact prefix 判定 `HEDB` / `TVEDB`
- `SEQ_RPT`：只配置 exact prepared-row count，避免人工 sequence gap
