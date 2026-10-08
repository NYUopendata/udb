"""Locate 教8 CLI stage responsibilities without executing database writes."""

import json
from pathlib import Path


ROOT = Path(__file__).resolve().parents[7]
BASE = ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli'
files = {
    'program': BASE / 'Program.cs',
    'command': BASE / 'CommandLine/TeacherEmploymentCounselorCommand.cs',
    'importer': BASE / 'Teacher/TeacherEmploymentCounselorImporter.cs',
    'boundary': BASE / 'Teacher/TeacherEmploymentCounselorContractBoundary.cs',
    'batch': BASE / 'Teacher/TeacherEmploymentCounselorBatchBoundary.cs',
    'write': BASE / 'Teacher/TeacherEmploymentCounselorWriteStages.cs',
}
source = {name: path.read_text() for name, path in files.items()}
checks = {
    'command_registered': 'TeacherEmploymentCounselorCommand.Run' in source['program'],
    'target_policy_before_import': source['command'].find('PersistenceTargetPolicy.TryValidate') < source['command'].find('importer.Import'),
    'two_sources_read_before_processing': source['importer'].find('var technical = ReadSource') < source['importer'].find('var higher = ReadSource') < source['importer'].find('boundary.ProcessRows'),
    'source_manifest_and_original_checked': all(x in source['importer'] for x in ['sourceSha', 'outputSha', 'configSha', 'sourceDataChecksum', 'original.Rows', 'flat.Rows']),
    'invalid_rows_preserved': 'technicalRows.Where(x => x.Status == "rejected")' in source['importer'] and 'higherRows.Where(x => x.Status == "rejected")' in source['importer'],
    'resolved_key_collision_before_commit': source['importer'].find('batch.ValidatePreparedNaturalKeys(prepared)') < source['importer'].find('batch.Run(sources'),
    'json_preview_skips_persistence': 'if (target == "json")' in source['importer'] and 'else if (target == "mssql")' in source['importer'],
    'one_batch_commit_callback': 'commit(prepared)' in source['batch'],
    'sql_transaction_write_order': source['write'].find('table.ReadExisting(context, rows)') < source['write'].find('sequence.GetsysKey(context') < source['write'].find('table.Insert(context') < source['write'].find('context.Commit()'),
    'identity_left_to_database': 'table.Columns.Add("RPT_SEQ"' not in source['write'],
    'rollback_rows_projected': 'TeacherEmploymentCounselorSqlFaultException' in source['batch'] and 'Status = "rolled_back"' in source['batch'],
}
print(json.dumps({'schema': 'teacher8.observed-graph.v1', 'status': 'MATCH' if all(checks.values()) else 'DIFF',
                  'checks': checks, 'files': {k: str(v.relative_to(ROOT)) for k, v in files.items()}},
                 ensure_ascii=False, indent=2))
