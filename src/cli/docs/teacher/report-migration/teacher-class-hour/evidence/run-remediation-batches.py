"""Rebuild nine behavior stubs against unchanged committed tests in a detached copy.

Run only on disposable detached worktree at commit 16b3baf1d. This records
remediation_red_green; it never changes the historical test-first classification.
"""
from __future__ import annotations

from hashlib import sha256
import json
from pathlib import Path
import subprocess
import sys
import xml.etree.ElementTree as ET

COMMIT = "16b3baf1d"
TEST_PROJECT = "src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj"
ROOT = "src/cli/src/IPWeb.AccountingImport.Cli/"
TEST_ROOT = "src/cli/tests/IPWeb.AccountingImport.UnitTests/"
CASES = [
    ("contract", "Teacher/TeacherClassHourPipeline.cs", 'kind == TeacherClassHourSourceKind.Hedb ? row.AppointmentStatus ?? "-" : "-", "N", Source: row));', 'kind == TeacherClassHourSourceKind.Hedb ? row.AppointmentStatus ?? "-" : "-", "Y", Source: row));', "TeacherClassHourContractTests.Business_rules_preserve_zero_and_set_active_n", "TeacherClassHourContractTests.cs"),
    ("provenance", "Teacher/TeacherClassHourPipeline.cs", '                || !string.Equals(Hash(normalizedPath), root.GetProperty("outputSha256").GetString(), StringComparison.OrdinalIgnoreCase)\n', '', "TeacherClassHourProvenanceTests.Modified_normalized_file_must_be_rejected_before_business_rules", "TeacherClassHourProvenanceTests.cs"),
    ("reference", "Teacher/TeacherClassHourPipeline.cs", 'universityKey = university.UNIVERSITY_KEY;', 'universityKey = row.UniversityId;', "TeacherClassHourReferenceTests.Prepare_write_uses_source_master_university_key_and_report_master_key", "TeacherClassHourReferenceTests.cs"),
    ("shape", "Teacher/TeacherClassHourPipeline.cs", '["EXTERNAL_DEPARTMENT_ID"] = "N",', '["EXTERNAL_DEPARTMENT_ID"] = "-",', "TeacherClassHourShapeTests.Shape_target_projects_all_45_columns_with_approved_defaults_and_aliases", "TeacherClassHourShapeTests.cs"),
    ("transaction", "Infrastructure/Persistence/SqlTeacherClassHourPersistence.cs", '        if (table.BatchExists(context, reportKey, plan.DataSource))\n            throw new InvalidDataException("This class hour year, semester and source batch already exists.");\n', '', "TeacherClassHourTransactionTests.Successful_batch_locks_checks_allocates_inserts_and_commits_once", "TeacherClassHourTransactionTests.cs"),
    ("table", "Infrastructure/Persistence/TeacherClassHourTableGateway.cs", '"TEACHER_KEY" => keys[i], "TRX_DATE" => trxDate,', '"TEACHER_KEY" => "STUB", "TRX_DATE" => trxDate,', "TeacherClassHourDataTableTests.Identity_rpt_seq_is_omitted_from_44_bulk_columns_and_rows_are_not_deduplicated", "TeacherClassHourDataTableTests.cs"),
    ("manifest", "Teacher/TeacherClassHourPipeline.cs", '                || !columnMapping.SequenceEqual(Enumerable.Range(1, expectedWidth))\n', '', "TeacherClassHourProvenanceTests.Manifest_headers_and_column_mapping_must_match_approved_profile", "TeacherClassHourProvenanceTests.cs"),
    ("reader", "Teacher/TeacherClassHourWorksheetReader.cs", 'return cell.InlineString?.InnerText ?? "";', 'return cell.InlineString?.InnerText?.Trim() ?? "";', "TeacherClassHourReaderTests.Normalized_reader_preserves_cell_whitespace_and_equal_rows", "TeacherClassHourReaderTests.cs"),
    ("json", "Infrastructure/Persistence/JsonTeacherClassHourPersistence.cs", 'if (File.Exists(fullPath)) throw new IOException("JSON preview output path already exists.");', 'if (File.Exists(fullPath)) File.Delete(fullPath);', "TeacherClassHourJsonTests.Existing_json_artifact_is_never_overwritten", "TeacherClassHourJsonTests.cs"),
    ("contract_zero", "Teacher/TeacherClassHourPipeline.cs", 'cells[15], cells[16], cells[17], cells[18],', 'cells[15], cells[16], "1", cells[18],', "TeacherClassHourContractTests.Tvedb_normalized_rows_retain_zero_hours_and_original_row_number", "TeacherClassHourContractTests.cs"),
    ("contract_equal", "Teacher/TeacherClassHourPipeline.cs", 'rows.Add(new TeacherClassHourRow(source.OriginalRowNumbers[i],', 'rows.Add(new TeacherClassHourRow(source.OriginalRowNumbers[0],', "TeacherClassHourContractTests.Hedb_identical_values_remain_two_distinct_original_rows", "TeacherClassHourContractTests.cs"),
    ("contract_header", "Teacher/TeacherClassHourPipeline.cs", ' || !source.Workbook.Headers.SequenceEqual(headers, StringComparer.Ordinal)', '', "TeacherClassHourContractTests.Source_profile_must_reject_wrong_header_even_when_width_matches", "TeacherClassHourContractTests.cs"),
    ("provenance_profile", "Teacher/TeacherClassHourPipeline.cs", '"teacher-class-hour-114-tvedb" => TeacherClassHourSourceKind.Tvedb,', '"teacher-class-hour-114-tvedb" => TeacherClassHourSourceKind.Hedb,', "TeacherClassHourProvenanceTests.Another_approved_profile_cannot_be_used_for_the_hedb_sheet", "TeacherClassHourProvenanceTests.cs"),
    ("provenance_rows", "Teacher/TeacherClassHourPipeline.cs", 'Enumerable.Range(sourceStart, count).ToArray());', 'Enumerable.Repeat(sourceStart, count).ToArray());', "TeacherClassHourProvenanceTests.Approved_manifest_maps_normalized_rows_back_to_original_rows", "TeacherClassHourProvenanceTests.cs"),
    ("reference_school", "Teacher/TeacherClassHourPipeline.cs", '                if (string.IsNullOrWhiteSpace(university?.UNIVERSITY_KEY))\n                    throw new InvalidDataException($"No unique active source master university for {row.UniversityId} at source row {row.OriginalRowNumber}.");\n                universityKey = university.UNIVERSITY_KEY;', '                universityKey = university?.UNIVERSITY_KEY ?? "MISSING";', "TeacherClassHourReferenceTests.Missing_source_master_university_rejects_entire_batch", "TeacherClassHourReferenceTests.cs"),
    ("reference_period", "Teacher/TeacherClassHourPipeline.cs", '        if (string.IsNullOrWhiteSpace(reportMasterKey))\n            throw new InvalidDataException("No unique active report master exists for this year and semester.");', '        if (string.IsNullOrWhiteSpace(reportMasterKey)) reportMasterKey = "MISSING";', "TeacherClassHourReferenceTests.Missing_report_master_rejects_entire_batch", "TeacherClassHourReferenceTests.cs"),
    ("transaction_existing", "Infrastructure/Persistence/SqlTeacherClassHourPersistence.cs", '        if (table.BatchExists(context, reportKey, plan.DataSource))\n            throw new InvalidDataException("This class hour year, semester and source batch already exists.");', '        if (table.BatchExists(context, reportKey, plan.DataSource)) return 0;', "TeacherClassHourTransactionTests.Existing_year_semester_source_batch_is_rejected_before_sequence_or_insert", "TeacherClassHourTransactionTests.cs"),
    ("transaction_bulk", "Infrastructure/Persistence/SqlTeacherClassHourPersistence.cs", '        table.Insert(context, plan.Rows, keys, date);', '        try { table.Insert(context, plan.Rows, keys, date); } catch (IOException) { }', "TeacherClassHourTransactionTests.Bulk_insert_failure_cannot_commit_transaction", "TeacherClassHourTransactionTests.cs"),
    ("manifest_checksum", "Teacher/TeacherClassHourPipeline.cs", '                || !string.Equals(dataChecksum, expectedChecksum, StringComparison.Ordinal)\n', '', "TeacherClassHourProvenanceTests.Manifest_checksums_must_agree_and_validation_report_must_be_untouched", "TeacherClassHourProvenanceTests.cs"),
    ("manifest_report", "Teacher/TeacherClassHourPipeline.cs", '            if (!File.Exists(reportPath)\n', '            if (File.Exists(reportPath)) return new(kind, workbook, originalPath, Hash(originalPath), Enumerable.Range(sourceStart, count).ToArray());\n            if (!File.Exists(reportPath)\n', "TeacherClassHourProvenanceTests.Changed_validation_report_is_rejected", "TeacherClassHourProvenanceTests.cs"),
    ("reader_sheet", "Teacher/TeacherClassHourWorksheetReader.cs", 'SingleOrDefault(s => s.Name?.Value == sheetName)', 'SingleOrDefault()', "TeacherClassHourReaderTests.Reader_rejects_wrong_normalized_sheet_instead_of_falling_back", "TeacherClassHourReaderTests.cs"),
    ("json_rows", "Infrastructure/Persistence/JsonTeacherClassHourPersistence.cs", '                        r.OriginalRowNumber,', '                        OriginalRowNumber = 0,', "TeacherClassHourJsonTests.Json_preview_records_source_hash_and_both_original_rows_without_database_write", "TeacherClassHourJsonTests.cs"),
]


def run(args, cwd: Path, logfile: Path) -> int:
    proc = subprocess.run(args, cwd=cwd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, check=False)
    logfile.write_bytes(proc.stdout)
    return proc.returncode


def counters(path: Path) -> dict:
    node = ET.parse(path).getroot().find('.//{*}Counters')
    assert node is not None
    return {k: int(node.attrib[k]) for k in ('total', 'executed', 'passed', 'failed', 'skipped') if k in node.attrib}


def main(worktree: Path, out: Path) -> dict:
    assert str(worktree).startswith('/tmp/') and (worktree / '.git').exists()
    assert subprocess.check_output(['git', 'rev-parse', '--short=10', 'HEAD'], cwd=worktree, text=True).strip().startswith(COMMIT)
    out.mkdir(parents=True, exist_ok=True)
    facts = []
    for name, relative, before, after, test, testfile in CASES:
        target = worktree / ROOT / relative
        original = subprocess.check_output(['git', 'show', f'HEAD:{ROOT}{relative}'], cwd=worktree).decode()
        assert original.count(before) == 1, (name, 'stub anchor')
        assert target.read_text() == original, (name, 'dirty isolated source')
        test_path = worktree / TEST_ROOT / testfile
        committed_test = subprocess.check_output(['git', 'show', f'HEAD:{TEST_ROOT}{testfile}'], cwd=worktree)
        assert test_path.read_bytes() == committed_test, (name, 'changed original test')
        folder = out / name
        folder.mkdir(exist_ok=True)
        stub = original.replace(before, after)
        target.write_text(stub)
        try:
            build = run(['dotnet', 'build', TEST_PROJECT, '--nologo', '-v:q'], worktree, folder / 'red-build.log')
            discover = run(['dotnet', 'test', TEST_PROJECT, '--no-build', '--list-tests', '--filter', f'FullyQualifiedName~{test}'], worktree, folder / 'red-discovery.log')
            red = run(['dotnet', 'test', TEST_PROJECT, '--no-build', '--filter', f'FullyQualifiedName~{test}', '--logger', f'trx;LogFileName=remediation-{name}-red.trx'], worktree, folder / 'red-test.log')
            trx = worktree / TEST_ROOT / 'TestResults' / f'remediation-{name}-red.trx'
            assert build == discover == 0 and red == 1
            assert test.encode() in (folder / 'red-discovery.log').read_bytes()
            count = counters(trx)
            assert count['total'] == count['executed'] == count['failed'] == 1 and count['passed'] == 0
            log = (folder / 'red-test.log').read_text()
            assert '[FAIL]' in log and ('Assert.' in log or 'CallSequenceNotFoundException' in log) and 'testhost' not in log.lower()
            (folder / 'red-results.trx').write_bytes(trx.read_bytes())
        finally:
            target.write_text(original)
        green = run(['dotnet', 'test', TEST_PROJECT, '--filter', f'FullyQualifiedName~{test}', '--logger', f'trx;LogFileName=remediation-{name}-green.trx'], worktree, folder / 'green-test.log')
        green_trx = worktree / TEST_ROOT / 'TestResults' / f'remediation-{name}-green.trx'
        assert green == 0 and counters(green_trx)['passed'] == 1
        (folder / 'green-results.trx').write_bytes(green_trx.read_bytes())
        facts.append({'batch': name, 'test': test, 'sourcePath': ROOT + relative, 'sourceBaseSha256': sha256(original.encode()).hexdigest(),
                      'sourceStubSha256': sha256(stub.encode()).hexdigest(), 'testPath': TEST_ROOT + testfile,
                      'lockedTestSha256': sha256(committed_test).hexdigest(), 'red': {'buildExit': build, 'discoveryExit': discover,
                      'testExit': red, 'trx': count}, 'green': {'testExit': green, 'trx': counters(green_trx)}})
    assert not subprocess.check_output(['git', 'status', '--porcelain'], cwd=worktree).strip()
    return {'schema': 'ipweb.teacher.class-hour.remediation-red-green.v1', 'classification': 'remediation_red_green',
            'historicalSequenceGapRemains': True, 'baseCommit': COMMIT, 'batches': facts}


if __name__ == '__main__':
    assert len(sys.argv) == 3
    print(json.dumps(main(Path(sys.argv[1]).resolve(), Path(sys.argv[2]).resolve()), ensure_ascii=False, indent=2))
