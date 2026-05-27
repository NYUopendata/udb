# Reverse Analysis

## Legacy entry

- `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantImplementation.cs`
- `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Command/CreateAssistantImplementationFlattenFormatCommand.cs`
- `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Entity/MoePartTimeStudentAssistant.cs`

## Confirmed legacy behavior

1. target table 是 `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`
2. 每筆 source row 固定展成 5 筆 target rows，順序為：
   - 工讀助學金 / 純助學型
   - 工讀助學金 / 勞僱型
   - 工讀助學金 / 附服務負擔型
   - 生活助學金 / 純助學型
   - 生活助學金 / 附服務負擔型
3. `ASSISTANT_IMPLEMENTATION_KEY` 由 `SYS_SEQ.SEQ_RPT` 配發
4. `RPT_SEQ` 必須支援 sequential dual-source import，因此 CLI 需在 MSSQL persistence 補 `MAX(rpt_seq)+1` offset

## Raw workbook shape

- row 1：title
- row 2：group headers
- row 3：subgroup headers
- row 4：measure headers
- row 5 起：data

Observed quirks:

- HEDB data rows 的 `學年度` 多為 merged blank，normalized workbook 不會自動 fill-down
- TVEDB footer 前保留一列只有 `學年度=113` 的 aggregate row
- numeric cells 經常是 literal `NULL` 或 blank

## CLI decisions

- primary path：Python normalization -> CLI import
- compatibility path：reader-side grouped-header flattening
- blank year：carry-forward previous nonblank year
- `NULL` / blank numeric：coerce to `0`
- aggregate row：若缺 `學校代碼`、缺 `學校名稱` 且沒有任何 measure，直接 skip
