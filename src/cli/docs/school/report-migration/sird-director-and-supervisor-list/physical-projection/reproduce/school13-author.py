from pathlib import Path
import json,copy,hashlib
r=Path.cwd();p=r/'src/cli/config/school-normalization.headers.json';j=json.loads(p.read_text());base=copy.deepcopy(next(m for m in j['mappings'] if m['id']=='school-tuition-fees-exemption-tvedb-113'))
fields=['學年度','學校代碼','學校名稱','學校財團法人名稱','類別','性別','姓名','本屆屆數','本屆任期起日','本屆任期迄日'];heads=['原始列號','原始列序']+fields+['存在欄位順序']
for sector,sheet,label in [('hedb','工作表1','高教'),('tvedb','工作表2','技專')]:
 m=copy.deepcopy(base);m['id']='school-sird-director-and-supervisor-list-'+sector+'-114';m['fileNamePattern']='.*114-'+label+'校13\\.私立學校董事、監察人名單及其任期資訊\\.xlsx$';m['sheetName']=sheet;m['sourceHeaders']=[fields];m['headers']=heads;m['target']={'titleZh':'校13董事監察人-'+sector,'legacyForm':'FrmSirdDirectorAndSupervisorList.cs','table':'SIRD_DIRECTOR_AND_SUPERVISOR_LIST','dataSource':sector.upper()};m['output']['reportName']='校13-'+sector;m['physicalProjection']['columns']=[{'sourceColumn':i+1,'targetHeader':h} for i,h in enumerate(fields)];m['physicalProjection']['numericFormats']={};j['mappings'].append(m)
p.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n')
p=r/'src/cli/docs/contracts/school-sird-director-and-supervisor-list.contract.yaml';s=p.read_text().replace('version: 0.1.0','version: 0.2.0').replace('status: approved_gate_a_for_expected_lock','status: shared_normalization_approved_for_red').replace('new_byte_copy_manifest_original_and_output_SHA_and_exact_bytes','shared_JSON_physicalProjection_fixed13_source_config_output_hashes_complete_original_ledger').replace('first_sheet_only: true','worksheet: explicit_mapping_bound_approved_sheet_no_first_sheet_fallback').replace('text_and_numeric_General_no_formula_merged_or_styled_numeric','text_only_original_cells_no_numeric_formula_or_merges').replace('termination: all_physical_cells_blank_row_or_legacy_blank_column_exceeds_physical_count_cell_stop','termination: Python_declared_blank_row_and_tail_policy_full_excluded_original_inventory').replace('Effect_manifest_and_first_sheet_physical_cells_original_path_classification','Effect_fixed13_manifest_config_source_output_binding_full_ledger_original_path_classification').replace('Pure_nonempty_unique_ten_headers_and_complete_physical_cells','Pure_nonempty_fixed_semantic_ten_fields_and_complete_presence').replace('original_NPOI_allcells_to_bytecopy_JSON17_SQL18_every_field','independent_original_Excel_allcells_to_JSON17_SQL18_every_field').replace('normalizer: src/cli/tools/excel/normalize_sird_director_and_supervisor_list.py','normalizer: src/cli/tools/excel/normalize_excel.py')
s+='''
shared_normalization_amendment:
  authority: user_Python_JSON_fixed_CLI_and_root_approved_2026_10_06
  fixed_columns: [原始列號, 原始列序, 學年度, 學校代碼, 學校名稱, 學校財團法人名稱, 類別, 性別, 姓名, 本屆屆數, 本屆任期起日, 本屆任期迄日, 存在欄位順序]
  profiles: two_114_explicit_source_headers_and_sheet_mappings
  numericFormats: {}
  numeric_policy: empty_allowlist_rejects_all_nonblank_numeric_data_cells_text_and_physical_blank_preserved
  dates: original_text_including_five_digit_OADate_stays_legacy_CLI_business_not_Python_conversion
  presence: JSON_array_unique_fixed_semantic_headers_in_original_physical_cell_order
  source_count: full_inventory_including_structurally_excluded_rows_never_flat_count
  cli: no_raw_geometry_numeric_display_blank_tail_or_bytecopy_fallback
  ledger: every_original_header_and_data_cell_raw_value_type_format_and_unique_disposition
  filter: all_1350_original_rows_enter_Python_38_technical_roles_filtered_only_after_existing_CLI_lookup_date_year_diagnostics
  reconciliation: retained_target_ordinal_or_full_original_row_and_business_filter_reason
  oracle: independent_original_Excel_not_normalized_or_shared_mapping_execution
  business_and_SQL: unchanged_legacy_date_quirks_empty_period_name_current_lookup_append_global_sequence_single_batch_clock
  acceptance: two_profiles_JSON_full_before_after_SQL_two_noreset_rounds_each_CHECK_rollback_retry_allfiltered_noop
''';p.write_text(s)
d=r/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/physical-projection';d.mkdir(parents=True,exist_ok=True);e=json.loads((d.parent/'expected-graph.json').read_text());e['contractVersion']='0.2.0';e['contractSha256']=hashlib.sha256(p.read_bytes()).hexdigest();(d/'expected-graph.json').write_text(json.dumps(e,ensure_ascii=False,indent=2)+'\n')
# Schema is an approved contract change, runtime remains RED.
p=r/'src/cli/docs/contracts/schemas/school-normalization-config.schema.json';j=json.loads(p.read_text())
def visit(x):
 if isinstance(x,dict):
  if 'physicalProjection' in x:
   x['physicalProjection']['properties']['numericFormats']['oneOf'].append({'const':{}})
  for v in x.values():visit(v)
 elif isinstance(x,list):
  for v in x:visit(v)
visit(j);p.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n')
