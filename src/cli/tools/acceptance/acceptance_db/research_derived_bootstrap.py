"""Setup-only research view extension for shared acceptance bootstrap artifacts."""
import hashlib
import json
from pathlib import Path
import re

from bootstrap_acceptance_db import extract_create_table, sql_literal
from research_industry_acceptance import sha256, identity_overlay

RAW = 'SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT'
TEACHERS = ('STAT_UNIVERSITY_TEACHER_STATISTICS', 'STAT_TEACHER_STATISTICS',
            'STAT_TEACHER_INTEGATION_STATISTICS')
FILES = ('00-create-database.sql','01-shared-reference-schema.sql',
         '02-slice-target-schema.sql','03-reference-seed.sql',
         '04-reset-target-tables.sql','90-verify-bootstrap.sql')
VIEW = 'OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW'


def append_bundle(bundle, teacher_rows, repo_root, expected_view_sha, identity_seed, identity_increment, school_rows=None):
    """Verify all base hashes before extending files; never execute SQL."""
    bundle, repo_root = Path(bundle), Path(repo_root)
    manifest_path = bundle/'bootstrap-summary.json'
    manifest = json.loads(manifest_path.read_text())
    if 'derivedExtension' in manifest:
        raise ValueError('Derived extension already exists')
    originals = {}
    for name in FILES:
        path = bundle/name
        if not path.is_file() or manifest.get('artifacts',{}).get(name,{}).get('sha256') != sha256(path):
            raise ValueError(f'Base artifact hash mismatch: {name}')
        originals[name] = path.read_text()
    view_path = repo_root/f'Docs/ERD/HEIP_114_PRODUCTION/views/{VIEW}.md'
    if sha256(view_path) != expected_view_sha:
        raise ValueError('Original view hash mismatch')
    match = re.search(r'```sql\s*(.*?)```',view_path.read_text(),re.S)
    if match is None or not re.search(r'CREATE\s+VIEW\s+\[dbo\]\.\['+VIEW+r'\]',match[1],re.I):
        raise ValueError('Original view CREATE VIEW block missing')
    view_sql = match[1].strip()
    schema = identity_overlay(originals['02-slice-target-schema.sql'],identity_seed,identity_increment)
    ddl_sources = {}
    for table in TEACHERS:
        path = repo_root/f'Docs/ERD/HEIP_114_PRODUCTION/tables/{table}.md'
        schema += '\n'+extract_create_table(path,table)+'\nGO\n'
        ddl_sources[table] = dict(path=str(path),sha256=sha256(path),size=path.stat().st_size)
    schema += '\n'+view_sql+'\nGO\n'
    values = []
    teacher_keys = set()
    for index,row in enumerate(teacher_rows,1):
        year,code,regular,count = (row[name] for name in ('YEAR','UNIVERSITY_ID','REGULAR','COUNT'))
        if not isinstance(code,str) or not re.fullmatch(r'[0-9]{4}',code) or regular not in ('Full','Part') or type(count) is not int or not 0 <= count <= 2147483647:
            raise ValueError('Invalid teacher view-input fixture')
        if (year,code,regular) in teacher_keys:
            raise ValueError('Duplicate teacher view-input group')
        teacher_keys.add((year,code,regular))
        periods = [p for p in manifest.get('periodSeeds',[]) if p['year']==year and p['semester']==1]
        if len(periods) != 1:
            raise ValueError('Teacher fixture requires one matching semester1 period')
        period_key = periods[0]['periodKey']
        values.append('('+','.join([str(index),sql_literal(f'R2T{index:09d}'),'1',
            sql_literal(period_key),"'STAT'",sql_literal('UT-'+code),"'-'","'fixture'",
            "'-'","'-'",'0',sql_literal(regular),"'-'","'-'","N'-'","'-'",str(count),
            "'Y'","'N'","'2000/01/01 00:00:00'","'Robot'",'1'])+')')
    if not values:
        raise ValueError('Teacher fixture must not be empty')
    columns = 'RPT_SEQ,STAT_TEACHER_KEY,STAT_TEACHER_SERIAL_KEY,RPT_MST_KEY,DATA_SOURCE,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,NATION_ID,OFFICIAL_POST,AGE,REGULAR,EDUCATION,TEACHER_KIND,CONTRACT_RANK,GENDER,COUNT,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY'
    classifications = classification_rows(school_rows)
    seed = originals['03-reference-seed.sql']+classification_seed_sql(school_rows)+'\n-- TECHNICAL VIEW-INPUT FIXTURE: only period/school/regular/count derive from source.\nSET XACT_ABORT ON;\nBEGIN TRANSACTION;\n'
    for start in range(0,len(values),500):
        seed += f'INSERT INTO dbo.[{TEACHERS[2]}] ({columns}) VALUES\n'+',\n'.join(values[start:start+500])+';\n'
    seed += 'COMMIT TRANSACTION;\nGO\n'
    verify = originals['90-verify-bootstrap.sql']+'\n-- Derived report extension checks.\n'
    for table in TEACHERS:
        verify += f"IF OBJECT_ID(N'dbo.{table}',N'U') IS NULL THROW 51300, 'Teacher input table missing.', 1;\n"
    for table in TEACHERS[:2]:
        verify += f"IF EXISTS (SELECT 1 FROM dbo.[{table}]) THROW 51301, 'Historical teacher fixture must be empty.', 1;\n"
    verify += f"IF (SELECT COUNT(*) FROM dbo.[{TEACHERS[2]}]) <> {len(values)} THROW 51302, 'Teacher fixture count differs.', 1;\n"
    verify += f"IF OBJECT_ID(N'dbo.{VIEW}',N'V') IS NULL THROW 51303, 'Original derived view missing.', 1;\nGO\n"
    replacements = {'02-slice-target-schema.sql':schema,'03-reference-seed.sql':seed,'90-verify-bootstrap.sql':verify}
    manifest['derivedExtension'] = dict(sourceView=str(view_path),sourceViewSha256=expected_view_sha,
        extractedViewSha256=hashlib.sha256(view_sql.encode()).hexdigest(),
        baseSchemaSha256=manifest['artifacts']['02-slice-target-schema.sql']['sha256'],
        baseArtifactSha256={name:manifest['artifacts'][name]['sha256'] for name in FILES},
        identity=dict(table=RAW,column='RPT_SEQ',seed=identity_seed,increment=identity_increment,formalMetadata='NOT_VERIFIED'),
        teacherFixtureRows=len(values),teacherFixtureFields=['period','school','regular','count'],
        technicalFixtureFields=['RPT_SEQ','business_key','serial','department','nation','official_post','age','education','teacher_kind','contract_rank','gender','audit_metadata'],
        teacherDdlSources=ddl_sources,classificationMapping=classifications,
        classificationScope='SYS_B_UNIVERSITY kind/type; MTL build/type; existing COMBO DATA_ID only',
        formalReference='NOT_RUN',sqlExecuted=False)
    # All validation and rendering above is read-only. Only generated artifacts
    # below are replaced; upstream originals remain in manifest provenance.
    for name,text in replacements.items():
        (bundle/name).write_text(text,encoding='utf-8')
    for name in FILES:
        path = bundle/name
        manifest['artifacts'][name] = dict(path=name,sha256=sha256(path),size=path.stat().st_size)
    manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    return manifest['derivedExtension']


def classification_rows(school_rows):
    """Preserve independent names/labels while mapping explicit repository codes."""
    build = {'公立':'Public','私立':'Private'}
    kinds = {'一般大學':'Reg','宗教研修學院':'Rel','技專校院':'Tech'}
    result, seen = [], set()
    for row in school_rows or []:
        if len(row) != 5:
            raise ValueError('School classification requires five source fields')
        _,build_label,type_label,code,name = row
        if build_label not in build or type_label not in kinds:
            raise ValueError('Unknown source classification')
        if not isinstance(code,str) or not (re.fullmatch(r'[0-9]{1,4}',code) or re.fullmatch(r'[A-Za-z0-9]{4}',code)):
            raise ValueError('Invalid source school code')
        code = code.zfill(4) if code.isdigit() else code
        if code in seen:
            raise ValueError('Duplicate source school code')
        seen.add(code)
        result.append(dict(school_code=code,school_name=name,build_label=build_label,
            type_label=type_label,build_id=build[build_label],
            build_combo_id=build[build_label].upper(),type_id=kinds[type_label]))
    if not result:
        raise ValueError('School classification source must not be empty')
    return result


def classification_seed_sql(school_rows):
    """Generate field-scoped classification updates without changing names."""
    rows = classification_rows(school_rows)
    values = ',\n'.join('('+','.join(sql_literal(row[k]) for k in
        ('school_code','build_id','type_id'))+')' for row in rows)
    combos = sorted({('BUILD_TYPE',r['build_label'],r['build_combo_id']) for r in rows}
        | {('UNIVERSITY_TYPE',r['type_label'],r['type_id']) for r in rows})
    sql = '''\n-- CLASSIFICATION CODE OVERLAY: preserve independent source names and labels.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @Schools TABLE (Code varchar(4) PRIMARY KEY, BuildId varchar(10), TypeId varchar(10));
INSERT INTO @Schools VALUES\n'''+values+''';
IF EXISTS (SELECT S.Code FROM @Schools S LEFT JOIN dbo.SYS_B_UNIVERSITY U ON U.UNIVERSITY_ID=S.Code GROUP BY S.Code HAVING COUNT(U.UNIVERSITY_KEY)<>1)
    THROW 51310, 'School classification reference must be unique.', 1;
IF EXISTS (SELECT S.Code FROM @Schools S LEFT JOIN dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL M ON M.STAT_UNIVERSITY_ID=S.Code GROUP BY S.Code HAVING COUNT(M.UNIVERSITY_KEY)<>1)
    THROW 51311, 'MTL classification reference must be unique.', 1;
UPDATE U SET UNIVERSITY_KIND=S.BuildId, UNIVERSITY_TYPE=S.TypeId
FROM dbo.SYS_B_UNIVERSITY U JOIN @Schools S ON S.Code=U.UNIVERSITY_ID;
UPDATE M SET BUILD_TYPE=S.BuildId, UNIVERSITY_TYPE=S.TypeId
FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL M JOIN @Schools S ON S.Code=M.STAT_UNIVERSITY_ID;
'''
    for data_type,label,code in combos:
        kind,old,new = map(sql_literal,(data_type,label,code))
        sql += f"IF (SELECT COUNT(*) FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE={kind} AND DATA_ID={old})<>1 OR EXISTS (SELECT 1 FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE={kind} AND DATA_ID={new}) THROW 51312, 'Combo classification source or destination not unique.', 1;\n"
        sql += f"UPDATE dbo.SSYS_COMBOBOX_LIST SET DATA_ID={new} WHERE DATA_TYPE={kind} AND DATA_ID={old};\n"
    return sql+'COMMIT TRANSACTION;\nGO\n'
