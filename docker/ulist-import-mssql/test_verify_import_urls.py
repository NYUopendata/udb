import hashlib
import importlib.util
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import Mock

import openpyxl
from verify_import_urls import verify_url_checks, MESSAGES


class UrlVerificationTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        source = openpyxl.Workbook(); source.remove(source.active)
        self.rows = []
        for sheet, column, raw, status, url, code in [
            ('學校', '學校網址', 'http://school.test/', 'Accessible', 'http://school.test/', 200),
            ('行政單位', '網址', 'https://unit.test/', 'HttpError', 'https://unit.test/', 404),
            ('學系', '學系網址', '無', 'NotProvided', None, None),
        ]:
            ws = source.create_sheet(sheet); ws.append(['來源列識別碼', column]); ws.append([sheet, raw])
            self.rows.append(dict(SourceRowId=sheet, Column=column, OriginalValue=raw, RequestUrl=url,
                                 Result=dict(Status=status, HttpStatus=code, FinalUrl=url, Error=None)))
        source.save(self.root / 'standard.xlsx'); source.close()
        self.summary = dict(UrlInspectionStatus='Completed', UrlInspection=dict(UniqueUrls=2, Rows=self.rows))
        self.book = openpyxl.Workbook(); self.book.remove(self.book.active)
        urls = self.book.create_sheet('UrlChecks'); urls.append(['header'] * 15)
        issues = self.book.create_sheet('Issues'); issues.append(['header'] * 16)
        for row in self.rows:
            result = row['Result']
            urls.append([row['SourceRowId'], '', '', '', '', '', '', row['Column'], row['OriginalValue'],
                         row['RequestUrl'], result['Status'], str(result['HttpStatus']) if result['HttpStatus'] else '',
                         result['FinalUrl'], '', '2026-11-03T00:00:00Z'])
            if result['Status'] in MESSAGES:
                issues.append([row['SourceRowId'], '', '', '', '', '', '', 'UL-R23', row['Column'], MESSAGES[result['Status']]])
        self.addCleanup(self.book.close)

    def test_complete_source_excel_and_issue_coverage(self):
        result = verify_url_checks(self.root, self.book, self.summary)
        self.assertEqual(3, result['source_fields'])
        self.assertEqual(1, result['issues'])
        self.assertFalse(result['live_network_rechecked'])

    def test_missing_source_cannot_be_claimed_as_all_checked(self):
        self.summary['UrlInspection']['Rows'] = self.rows[:2]
        with self.assertRaisesRegex(AssertionError, 'UrlSourceCoverageMismatch'):
            verify_url_checks(self.root, self.book, self.summary)

    def test_failed_url_cannot_be_reported_as_success(self):
        self.rows[1]['Result']['Status'] = 'Accessible'
        with self.assertRaises(AssertionError): verify_url_checks(self.root, self.book, self.summary)

    def test_excel_result_must_match_frozen_observation(self):
        self.book['UrlChecks'].cell(3, 11).value = 'Accessible'
        with self.assertRaisesRegex(AssertionError, 'UrlExcelOutcomeMismatch'):
            verify_url_checks(self.root, self.book, self.summary)

    def test_failed_url_must_appear_in_issues(self):
        self.book['Issues'].delete_rows(2)
        with self.assertRaisesRegex(AssertionError, 'UrlIssueClassificationMismatch'):
            verify_url_checks(self.root, self.book, self.summary)

    def test_original_quality_and_approved_url_counts_are_both_required(self):
        spec = importlib.util.spec_from_file_location('projection_verifier', Path(__file__).with_name('test-import-projection.py'))
        module = importlib.util.module_from_spec(spec); spec.loader.exec_module(module)
        issue = dict(SourceRowId='school', UniversitySourceRowId='school', DataKeyToken='', Table='SYS_B_UNIVERSITY_AREA',
                     Form='U_AREA', Kind='ERROR_ADDRESS', Message='無校本部')
        path = self.root / 'expected-quality-issues.jsonl'; path.write_text(json.dumps(issue) + '\n')
        verification = dict(Scope=dict(BatchId='batch'), Quality=dict(MismatchCount=0, OriginalLoopExecuted=True,
            ExpectedIssuesSha256=hashlib.sha256(path.read_bytes()).hexdigest(), ExpectedIssueCount=1, ActualIssueCount=1,
            OriginalIssueCount=0, ApprovedDifferences={'ApprovedMainCampusRequired': 1}))
        original = ('school', 'school', None, 'SYS_B_UNIVERSITY_AREA', 'U_AREA', 'ERROR_ADDRESS', '無校本部', '', 0)
        url = ('unit', 'school', 'unit:unit', 'SYS_B_UNIT', 'U_UNIT', 'ERROR_WEBSITE', MESSAGES['HttpError'], 'unit-key', 1)
        cursor = Mock(); cursor.fetchall.return_value = [original, url]; cursor.fetchone.return_value = (1,)
        result = module.verify_quality(cursor, self.root, verification)
        self.assertEqual(1, result['verified_issues'])
        self.assertEqual(1, result['approved_url_issue_rows_verified_separately'])
        cursor.fetchall.return_value = [original, url, url]
        with self.assertRaisesRegex(AssertionError, 'UrlQualityTargetCountMismatch'):
            module.verify_quality(cursor, self.root, verification)
        cursor.fetchall.return_value = [original, url, original]
        with self.assertRaisesRegex(AssertionError, 'OriginalQualityIssueMismatch'):
            module.verify_quality(cursor, self.root, verification)


if __name__ == '__main__':
    unittest.main()
