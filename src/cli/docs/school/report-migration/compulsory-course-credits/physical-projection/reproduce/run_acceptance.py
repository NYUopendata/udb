"""Append-only acceptance against the existing isolated school 2 database."""
from datetime import datetime
import hashlib
import importlib.util
import json
import os
from pathlib import Path
import subprocess
from types import SimpleNamespace

REPO = Path('/home/cys/core/projects/udb-school')
ROOT = REPO / 'src/cli/.local/school2-physical-projection/acceptance-final'
SPEC = importlib.util.spec_from_file_location('school2_oracle', REPO / 'src/cli/tools/acceptance/school_compulsory_course_credits_acceptance.py')
oracle = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(oracle)
CONTAINER = 'udb-acceptance-school2-20261005'
IDENTITY = '20c47c37f119e6189d07c64b5b8760f16e923fa79e98560511d01d0eb6ef0b98'


def save(name, value):
    path = ROOT / name
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('x') as stream:
        stream.write(value if isinstance(value, str) else json.dumps(value, ensure_ascii=False, indent=2, default=str))
    return {'path': str(path), 'sha256': oracle.sha(path)}


def main():
    ROOT.mkdir(parents=True, exist_ok=False)
    args = SimpleNamespace(endpoint='127.0.0.1,14367', database='IPWEB_SCHOOL2_20261005', container=CONTAINER,
        settings=Path('/home/cys/core/projects/udb-school/src/cli/.local/udb-acceptance-school2-20261005/appsettings.local.json'))
    sql = oracle.LocalSql(args)
    assert sql.container == IDENTITY
    assert sql.execute('SELECT DB_NAME() name FOR JSON PATH', True) == [{'name': args.database}]
    initial = sql.state()
    assert initial['rows'] and initial['sequence'] > 0, 'Existing fixture must be preserved; no bootstrap/reset allowed.'
    save('initial-state.json', initial)
    schema_query = f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{oracle.TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES"
    schema = sql.execute(schema_query, True)
    assert [c['name'] for c in schema] == oracle.COLUMNS and schema[0]['is_identity'] and schema[7]['is_nullable']
    save('schema.json', schema)
    references = sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES', True)
    save('reference-snapshot.json', references)
    keys = {str(row['UNIVERSITY_ID']): row['UNIVERSITY_KEY'] for row in references if row['ACTIVE'] == 'Y' and row.get('IS_OLD') != 'Y'}
    reference_queries = {
        'university-projection': 'SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',
        'system': 'SELECT * FROM SYS_SYSTEM_DET ORDER BY SYSTEM_DET_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',
        'master': 'SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES'}
    other_refs = {name: sql.execute(query, True) for name,query in reference_queries.items()}
    for name,value in other_refs.items(): save(name+'-reference-snapshot.json',value)
    systems = {}
    for r in other_refs['system']:
        systems.setdefault('code:'+r['SCHOOL_SYSTEM'],r['SYSTEM_DET_KEY'].strip())
        systems.setdefault('name:'+r['SYSTEM_NAME'],r['SYSTEM_DET_KEY'].strip())
    masters = {}
    for r in other_refs['master']:
        if r['ACTIVE']=='Y': masters.setdefault(str(r['YEAR'])+'/'+str(r['SEMESTER']),r['RPT_MST_KEY'])
    identity_meta = sql.execute(f"SELECT IDENT_SEED('dbo.{oracle.TABLE}') seed,IDENT_INCR('dbo.{oracle.TABLE}') increment,(SELECT COUNT(*) FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.{oracle.TABLE}') AND is_primary_key=1) pk FOR JSON PATH", True)
    assert identity_meta == [dict(seed=101,increment=3,pk=1)]
    assert schema[8]['is_nullable'] and schema[11]['precision']==10 and schema[11]['scale']==2
    assert schema[6]['type']=='nvarchar' and schema[6]['max_length']==100
    save('identity-pk.json',identity_meta)
    facts = json.loads(oracle.DEFAULT_FACTS.read_text())
    definitions = []
    for index, profile in enumerate(facts['sources']):
        files = list((REPO / f'src/cli/.local/school2-physical-projection/normalized/profile{index}').glob('*.manifest.json'))
        assert len(files) == 1
        metadata = json.loads(files[0].read_text())
        assert metadata['sourcePath'] == profile['path'] and metadata['sourceSha256'] == profile['sha256'] == oracle.sha(profile['path'])
        assert metadata['outputSha256'] == oracle.sha(metadata['outputPath'])
        # Expected comes directly from original OOXML, independently of normalization code or JSON mapping.
        raw_rows = oracle.physical(profile)
        expected = oracle.oracle(profile, raw_rows, keys, systems, masters)
        ledger = metadata['sourceRowLedger']
        assert len(ledger) == profile['rows'] == len(raw_rows)
        independent_ledger = []
        # Direct OOXML coordinates/raw values, separate from the normalizer/mapping implementation.
        import zipfile
        from xml.etree import ElementTree as ET
        ns = {'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
        with zipfile.ZipFile(profile['path']) as archive:
            shared = [''.join(item.itertext()) for item in ET.fromstring(archive.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in archive.namelist() else []
            original_rows = ET.fromstring(archive.read('xl/worksheets/sheet1.xml')).findall('.//s:row',ns)[1:]
        assert len(original_rows)==len(ledger)
        for number,(raw,observed,original) in enumerate(zip(raw_rows,ledger,original_rows),2):
            assert observed['sourceRow']==number==int(original.get('r'))
            cells=[]
            for cell in original:
                value=cell.findtext('s:v',default='',namespaces=ns)
                if cell.get('t')=='s':value=shared[int(value)]
                elif cell.get('t')=='inlineStr':value=''.join(cell.find('s:is',ns).itertext())
                cells.append((cell.get('r'),value))
            assert [(c['coordinate'],c['rawValue']) for c in observed['sourceCells']]==cells
            actual = [(x['sourceCoordinate'],x['value']) for x in observed['outputs']]
            dispositions=[x['sourceCoordinate'] for x in observed['outputs']]+[x['coordinate'] for x in observed['omittedCells']]
            assert len(dispositions)==len(set(dispositions))==len(cells) and set(dispositions)=={c[0] for c in cells}
            independent_ledger.append(dict(sourceRow=number,originalPhysicalCells=cells,businessValues=raw,expectedTargetRows=1))
        save(f'profile{index}-original-expected.json', expected)
        save(f'profile{index}-original-row-ledger.json', independent_ledger)
        definitions.append(dict(index=index, profile=profile, manifest=str(files[0]), metadata=metadata, expected=expected))
    env = dict(os.environ, IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test', IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection, TZ='Asia/Taipei')
    save('appsettings.local.json', dict(EnvironmentName='Test', Persistence=dict(AllowedTargets=['json', 'mssql'])))
    receipts = []
    def invoke(entry, label, kind='sql', constraint=None):
        before = sql.state()
        before_identity = sql.identity()
        artifact = ROOT / (label + '.artifact.json')
        argv = ['dotnet', str(REPO / 'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'), 'compulsory-course-credits', 'import', '--file', entry['metadata']['outputPath'], '--manifest', entry['manifest'], '--target', 'json' if kind == 'json' else 'mssql']
        if kind == 'json': argv += ['--output', str(artifact)]
        start = datetime.now().replace(microsecond=0)
        process = subprocess.run(argv, cwd=ROOT, env=env, capture_output=True, text=True, timeout=180)
        end = datetime.now().replace(microsecond=0)
        after = sql.state()
        paths = {'before': save(label + '.before.json', before), 'after': save(label + '.after.json', after),
                 'stdout': save(label + '.stdout.log', process.stdout), 'stderr': save(label + '.stderr.log', process.stderr)}
        receipt = dict(label=label, kind=kind, profile=entry['index'], argv=argv, exit=process.returncode, begin=start.isoformat(), end=end.isoformat(), beforeIdentity=before_identity, afterIdentity=sql.identity(), **paths)
        save(label + '.process.json', receipt)
        result = json.loads(process.stdout)
        if kind == 'failure':
            assert process.returncode == 2 and not result['success']
            assert 'PrepareWrite' in [t['stage'] for t in result['stageTraces']] and 'Commit' not in [t['stage'] for t in result['stageTraces']]
            assert any(constraint in issue['message'] for issue in result['issues']) and before == after
            assert sql.identity() > before_identity
            receipt.update(constraint=constraint, rowsAndSequenceUnchanged=True)
        else:
            assert process.returncode == 0 and result['success'], result
            assert result['sourceRowCount'] == entry['profile']['rows'] and result['preparedRowCount'] == len(entry['expected'])
            assert [t['stage'] for t in result['stageTraces']] == ['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
            if kind == 'json':
                assert before == after
                raw = json.loads(artifact.read_text())['writePlan']['Rows']
                actual = [dict(zip(oracle.COLUMNS, [row[key] for key in oracle.PLAN_NAMES])) for row in raw]
                checked = oracle.compare(actual, entry['expected'], 0, True)
                receipt['artifact'] = dict(path=str(artifact), sha256=oracle.sha(artifact))
            else:
                previous = {row['RPT_SEQ']: row for row in before['rows']}
                current = {row['RPT_SEQ']: row for row in after['rows']}
                assert all(current.get(key) == value for key, value in previous.items())
                added = [row for row in after['rows'] if row['RPT_SEQ'] not in previous]
                checked = oracle.compare(added, entry['expected'], before['sequence'])
                assert after['sequence'] == before['sequence'] + len(added)
                assert [row['RPT_SEQ'] for row in added] == [before_identity + 3 * (i + 1) for i in range(len(added))]
                receipt['addedRows'] = save(label + '.added.json', added)
            assert start <= datetime.strptime(checked['auditMin'], '%Y/%m/%d %H:%M:%S') <= datetime.strptime(checked['auditMax'], '%Y/%m/%d %H:%M:%S') <= end
            receipt['comparison'] = checked
        receipts.append(receipt)
        print(json.dumps(dict(label=label, exit=process.returncode, beforeRows=len(before['rows']), afterRows=len(after['rows']), sequence=after['sequence'])), flush=True)
    for entry in definitions: invoke(entry, f"profile{entry['index']}-json", 'json')
    for round_number in (1, 2):
        for entry in definitions: invoke(entry, f"round{round_number}-profile{entry['index']}")
    for entry in definitions:
        constraint = 'CK_SCHOOL2_PROJECTION_20261006_' + str(entry['index'])
        classification = entry['expected'][0]['ISCED_ID']
        assert classification.replace('-','').isalnum()
        sql.execute(f"ALTER TABLE dbo.{oracle.TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(ISCED_ID <> '{classification}');")
        try: invoke(entry, f"failure-profile{entry['index']}", 'failure', constraint)
        finally: sql.execute(f'ALTER TABLE dbo.{oracle.TABLE} DROP CONSTRAINT {constraint};')
        invoke(entry, f"retry-profile{entry['index']}")
    assert schema == sql.execute(schema_query, True)
    assert references == sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES', True)
    assert all(other_refs[name]==sql.execute(query,True) for name,query in reference_queries.items())
    final = sql.state()
    save('final-state.json', final)
    for entry in definitions:
        assert oracle.sha(entry['profile']['path']) == entry['profile']['sha256']
        assert oracle.sha(entry['metadata']['outputPath']) == entry['metadata']['outputSha256']
    save('receipt.json', dict(success=True, containerId=sql.container, endpoint=args.endpoint, database=args.database,
        initialRows=len(initial['rows']), finalRows=len(final['rows']), addedRows=len(final['rows'])-len(initial['rows']),
        initialSequence=initial['sequence'], finalSequence=final['sequence'], receipts=receipts,
        expectedAuthority='Independent original OOXML physical cell oracle; no normalized or mapping expected',
        profiles=[dict(index=e['index'], sourceRows=e['profile']['rows'], targetRows=len(e['expected'])) for e in definitions],
        formalSchema='NOT_VERIFIED', formalReference='NOT_VERIFIED', referenceMode='EXISTING_SYNTHETIC_FIXTURE'))
    print('PASS: original source to JSON/SQL, two rounds without reset, both rollback/retry.')

if __name__ == '__main__': main()
