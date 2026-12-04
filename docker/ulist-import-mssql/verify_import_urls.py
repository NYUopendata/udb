"""Compare every standard URL field with the frozen inspection and Excel outcomes; no network or DB writes."""
from collections import Counter
import openpyxl

FIELDS = {'學校': '學校網址', '行政單位': '網址', '學系': '學系網址'}
MESSAGES = {
    'InvalidUrl': '網址須為有效HTTP或HTTPS位址',
    'HttpError': '網址回應非成功HTTP狀態，詳見UrlChecks',
    'Timeout': '網址連線逾時，詳見UrlChecks',
    'ConnectionError': '網址連線失敗，詳見UrlChecks',
    'RedirectLimit': '網址重新導向超過上限，詳見UrlChecks',
    'InvalidRedirect': '網址重新導向位址無效，詳見UrlChecks',
}


def verify_url_checks(package, workbook, summary):
    assert summary['UrlInspectionStatus'] == 'Completed'
    source = openpyxl.load_workbook(package / 'standard.xlsx', read_only=True)
    expected = Counter()
    try:
        for sheet, column in FIELDS.items():
            rows = iter(source[sheet].values)
            headers = list(next(rows))
            for row in rows:
                expected[(row[headers.index('來源列識別碼')], column, row[headers.index(column)] or '')] += 1
    finally:
        source.close()
    checks = summary['UrlInspection']['Rows']
    assert expected == Counter((r['SourceRowId'], r['Column'], r['OriginalValue'] or '') for r in checks), 'UrlSourceCoverageMismatch'
    assert summary['UrlInspection']['UniqueUrls'] == len({r['RequestUrl'] for r in checks if r['RequestUrl']})
    expected_excel, expected_issues = Counter(), Counter()
    for row in checks:
        result = row['Result']; status = result['Status']; code = result['HttpStatus']
        assert status in {'Accessible', 'NotProvided', *MESSAGES}, 'UnknownUrlOutcome'
        if status == 'Accessible': assert row['RequestUrl'] and 200 <= code < 300
        if status == 'HttpError': assert row['RequestUrl'] and code is not None and not 200 <= code < 300
        if status == 'NotProvided': assert (row['OriginalValue'] or '').strip().upper() in ('', '-', '無', 'NULL') and not row['RequestUrl']
        if status == 'InvalidUrl': assert not row['RequestUrl']
        expected_excel[(row['SourceRowId'], row['Column'], row['OriginalValue'] or '', row['RequestUrl'] or '',
                        status, str(code) if code is not None else '', result['FinalUrl'] or '', result['Error'] or '')] += 1
        if status in MESSAGES: expected_issues[(row['SourceRowId'], row['Column'], MESSAGES[status])] += 1
    actual_excel = Counter(tuple(str(row[i]) if row[i] is not None else '' for i in (0, 7, 8, 9, 10, 11, 12, 13))
                           for row in list(workbook['UrlChecks'].values)[1:])
    assert actual_excel == expected_excel, 'UrlExcelOutcomeMismatch'
    actual_issues = Counter((r[0], r[8], r[9]) for r in list(workbook['Issues'].values)[1:] if r[7] == 'UL-R23')
    assert actual_issues == expected_issues, 'UrlIssueClassificationMismatch'
    return dict(source_fields=len(checks), unique_urls=summary['UrlInspection']['UniqueUrls'],
                outcomes=dict(Counter(r['Result']['Status'] for r in checks)), issues=sum(expected_issues.values()),
                coverage_verified=True, frozen_results_verified=True, live_network_rechecked=False)
