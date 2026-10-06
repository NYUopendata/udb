from pathlib import Path
r=Path.cwd()/'src/cli/docs/school/report-migration';p=r/'school-migration-checklist.yaml';s=p.read_text().replace('version: 1.37.0','version: 1.38.0',1).replace('ordered_next: school_16','ordered_next: school_17').replace('pending_slices: [ school_3, school_16,','pending_slices: [ school_3,').replace('active_slice_review: foreign-language-teacher-and-student/physical-projection/README.md','active_slice_review: member-of-the-board-relatives-by-blood/physical-projection/README.md').replace('school15_done_school3_offline_PASS_formal_pending_other2','school15_school16_done_school3_offline_PASS_formal_pending_other1').replace('migration_complete_count: 15','migration_complete_count: 16').replace('migration_pending_count: 3','migration_pending_count: 2');s=s.replace('revision_log:\n','revision_log:\n  - version: 1.38.0\n    date: 2026-10-06\n    change_set: [school16_shared_JSON_fixed6_original_Excel_SQL_identity_gaps_preserved]\n    status_delta: 16_migration_done_2_pending_school3_formal_issue327_pending\n',1);a=s.index('  - report_code: school_16\n');z=s.index('  - report_code: school_17\n',a);v=s[a:z].replace('status: [DISCOVERED, MIGRATION_PENDING]','status: [DISCOVERED, CLI_DONE, MIGRATION_DONE]').replace('preprocessing_status: PENDING','preprocessing_status: PASS_SHARED_JSON_PROVENANCE').replace('preprocessing_mode: BYTE_COPY_ONLY','preprocessing_mode: SHARED_JSON_PHYSICAL_PROJECTION').replace('cli_input_contract_status: PENDING','cli_input_contract_status: PASS_FIXED6_REQUIRED_MANIFEST').replace('cli_input_gap: PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT','cli_input_gap: NONE_TWO_APPROVED_EXPLICIT_CONFIG_PROFILES').replace('completed_gate_scope: historical_approved_profiles_not_full_latest_SOP','completed_gate_scope: approved_113_43_and_114mixed_60_original_rows_630cells').replace('latest_sop_end_to_end_status: PENDING','latest_sop_end_to_end_status: PASS_ORIGINAL_EXCEL_JSON_SQL_IDENTITY_NO_SEQUENCE').replace('remaining_gates: [MAPPING_PROVENANCE, SHARED_JSON_PYTHON_PREPROCESSING, CLI_NORMALIZED_INPUT_CONTRACT, LATEST_SOP_END_TO_END_ACCEPTANCE]','remaining_gates: []').replace('acceptance: member-of-the-board-relatives-by-blood/acceptance-2026-10-06.md','acceptance: member-of-the-board-relatives-by-blood/physical-projection/README.md').replace('    submission_commit:','    preceding_submission_commit:',1);v+='''    closeout_status: REVIEWED_PENDING_COMMIT
    latest_sop_evidence:
      receipt: member-of-the-board-relatives-by-blood/physical-projection/completion-receipt.json
      original_rows: 103
      original_physical_cells_including_headers: 630
      target_rows_per_round: 103
      fixed_columns: 6
      json_full_state_before_after: PASS
      two_rounds_rollback_retry: PASS_IDENTITY_GAPS_PRESERVED
      all_filtered_noop: PASS
      existing_rows_preserved: 310
      final_rows: 619
      sequence: 0
      live_identity_before: 1353
      final_identity: 1765
      historical_identity_413_to_live_1353_cause: UNKNOWN_PRESERVED_GUARD_FAILURE_ROOT_APPROVED
      formal_connection: NONE
''';p.write_text(s[:a]+v+s[z:])
p=r/'school-migration-checklist.md';s=p.read_text().replace('Version: 1.37.0','Version: 1.38.0').replace('15項完成、3項待補齊','16項完成、2項待補齊').replace('校14與校15已完成','校14、校15與校16已完成').replace('校15本批待覆核提交，提交後下一項校16','校16本批待覆核提交，提交後下一項校17').replace('其中16個共用JSON mapping、0個專用實質轉換、4個只複製既有平面檔並建立manifest','其中18個共用JSON mapping、0個專用實質轉換、0個只複製既有平面檔');s='\n'.join('| `school_16` / 校16 | `FrmMemberOfTheBoardRelativeByBlood.cs` | `sird_member_of_the_board_relatives_by_blood` | `MIGRATION_DONE` | 103原列／630原格→固定6欄；原件JSON9／SQL10雙輪rollback/retry，identity gaps保留、SEQ0；[證據](member-of-the-board-relatives-by-blood/physical-projection/README.md) | 待本批commit |' if line.startswith('| `school_16`')else line for line in s.splitlines())+'\n';p.write_text(s)
p=r/'python-layer-inventory-2026-10-06.md';s=p.read_text().replace('校14與校15已完成','校14、校15與校16已完成').replace('目前17 個身分','目前18 個身分').replace('1 個僅複製','0 個僅複製');s='\n'.join('| 校16 | 共用JSON固定6欄、兩同名來源明示config、原格not-selected保全；格式3數值千分位、字串不改 | 有，103原列／630原格已驗 | `config/school-normalization.headers.json`；`config/school-board-relatives-114-normalization.headers.json`；`tools/excel/normalize_excel.py` |'if line.startswith('| 校16 |')else line for line in s.splitlines())+'\n';p.write_text(s)
text='''校1-1、校1-2、校2、校4至校16已完成核准離線profiles，合計16完成／2待補齊。校16两原件103列／630原格→固定6欄，兩config明示來源，三not-selected欄原值完整保留。原件獨立JSON9／SQL10雙輪及兩真CHECK rollback/retry通過，310→619、SEQ0；identity1353→1765，回滾缺號不重設，allfiltered不消耗identity。歷史identity413與初次live1353不符，完整310列／SEQ相同；保留首FAIL，原因UNKNOWN，root核准且二次完整讀取相同後續驗。3397.NET PASS＋1既有未執行、Python682＋28subtests、原件loss controls3，Roslyn31/7/557 errors=[]及hash gate先於SQL。[校16證據](member-of-the-board-relatives-by-blood/physical-projection/README.md)。

校16待root覆核提交，提交後下一項校17。正式資料庫零連線，identity1,1及合成reference限離線驗收；校3正式Issue327仍pending、維持舊匯入。

'''
for name in ['handoff.md','worklog.md']:
 p=r/name;s=p.read_text();a=s.index('## 目前狀態\n')+len('## 目前狀態\n');z=s.index('## 歷史紀錄',a);p.write_text(s[:a]+'\n'+text+s[z:])
p=r/'member-of-the-board-relatives-by-blood/README.md';s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n目前採共用Python＋JSON固定6欄；103原列／630原格完整保留，原件JSON9／SQL10驗收見[最新證據](physical-projection/README.md)。舊byte-copy入口為歷史證據，新CLI不接受。SQL identity與JSON local序號分開驗，失敗缺號保留、SEQ0。\n'+s.split('\n',1)[1])
