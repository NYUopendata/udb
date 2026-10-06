from pathlib import Path
import json,copy,hashlib
r=Path.cwd();p=r/'src/cli/config/school-normalization.headers.json';j=json.loads(p.read_text());base=copy.deepcopy(next(m for m in j['mappings']if m['id']=='school-foreign-language-teacher-and-student-hedb-113'));fields=['學年度','學校代碼','人數'];headers=['原始列號','原始列序']+fields+['存在欄位順序'];raw=['學年度','設立別','學校類別','學校代碼','學校名稱','人數']
for year,profile in [('113','hedb'),('114','mixed')]:
 m=copy.deepcopy(base);m['id']=f'school-member-of-the-board-relatives-by-blood-{profile}-{year}';m['fileNamePattern']='.*校16\\.私立學校董事會成員三親等於學校之任職情形-以「校」統計\\.xlsx$';m['sourceHeaders']=[raw];m['headers']=headers;m['target']={'titleZh':'校16私校董事三親等-'+year,'legacyForm':'FrmMemberOfTheBoardRelativeByBlood.cs','table':'sird_member_of_the_board_relatives_by_blood','dataSource':'MOE'};m['output']['reportName']='校16-'+year;pol=m['physicalProjection'];pol['columns']=[{'sourceColumn':raw.index(h)+1,'targetHeader':h}for h in fields];pol['absentColumns']=[];pol['numericFormats']={'0':'finite-int32-integer'}
 if year=='114':pol['numericFormats']['3']='integer-grouped';other={k:copy.deepcopy(v)for k,v in j.items() if k!='mappings'};other['mappings']=[m];(r/'src/cli/config/school-board-relatives-114-normalization.headers.json').write_text(json.dumps(other,ensure_ascii=False,indent=2)+'\n')
 else:j['mappings'].append(m)
p.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n')
p=r/'src/cli/docs/contracts/school-member-of-the-board-relatives-by-blood.contract.yaml';s=p.read_text().replace('version: 0.1.0','version: 0.2.0').replace('status: approved_gate_a_for_expected_lock','status: shared_normalization_approved_for_red').replace('first_sheet: 工作表1','source_sheet: 工作表1').replace('new_byte_copy_original_path_SHA_normalized_SHA_manifest_no_cell_change','shared_JSON_physicalProjection_fixed6_complete_original_raw_ledger').replace('first_sheet_only: true','worksheet: explicit_mapping_bound_工作表1_no_first_sheet_fallback').replace('text_and_numeric_NPOI_zhTW_formatted_strings_no_formula_merged_630cell_parity','approved_original_text_and_numeric_finite_Int32_General_113_and_General_grouped3_114_no_formulas_merges').replace('first_all_physical_cells_blank_row_or_legacy_blank_column_exceeds_physical_count_cell_stop','Python_declared_blank_stop_and_tail_full_excluded_inventory').replace('Effect_manifest_first_sheet_physical_cells','Effect_fixed6_required_manifest_source_config_output_and_cell_ledger_binding').replace('Pure_approved_header_structure','Pure_fixed_semantic_header_presence_structure').replace('original_NPOI630cells_bytecopy_JSON9_SQL10','independent_original_Excel630cells_JSON9_SQL10').replace('normalizer: src/cli/tools/excel/normalize_member_of_the_board_relatives_by_blood.py','normalizer: src/cli/tools/excel/normalize_excel.py')
s+='''
shared_normalization_amendment:
  authority: user_Python_JSON_fixed_CLI_root_approved_2026_10_06
  fixed_columns: [原始列號, 原始列序, 學年度, 學校代碼, 人數, 存在欄位順序]
  profiles: two_same_basename_explicit_config_selection_not_heuristic_auto_detection
  configs: {year113: school-normalization.headers.json, year114mixed: school-board-relatives-114-normalization.headers.json}
  numeric113: {0: finite-int32-integer}
  numeric114: {0: finite-int32-integer, 3: integer-grouped}
  numeric_scope: finite_signed_Int32_only_reject_fraction_overflow_nonfinite_unapproved_format_no_claim_all_legacy_double_G15_formats
  grouped_display: numeric_format3_thousands_comma_including_negative_text_cells_never_reformatted
  missing_count: CLI_original_TryParse_null_zero_not_python_source_zero
  ignored: 設立別_學校類別_學校名稱_complete_original_raw_cells_not_selected
  ledger: full_original_header_data_cells_raw_value_display_unique_disposition_excluded_rows_retained
  cli: fixed6_required_manifest_no_original_geometry_numeric_display_blank_tail_or_bytecopy_fallback
  business: MOE_constant_original_row_year_lookup_count_filter_order_unchanged
  oracle: original_Excel_direct_independent_expected_JSON9_SQL10_no_normalized_mapping_expected
  identity: SQL_generated_not_JSON_local_RptSeq_failure_gaps_preserved_no_reseed_no_sequence
''';p.write_text(s);d=r/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/physical-projection';d.mkdir(parents=True,exist_ok=True);e=json.loads((d.parent/'expected-graph.json').read_text());e['contractVersion']='0.2.0';e['contractSha256']=hashlib.sha256(p.read_bytes()).hexdigest();(d/'expected-graph.json').write_text(json.dumps(e,ensure_ascii=False,indent=2)+'\n')
