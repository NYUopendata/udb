"""Read-only source / ordered JSON / exported MSSQL oracle, using only Python stdlib."""
from pathlib import Path
import argparse, collections, hashlib, itertools, json, re, unicodedata, zipfile
import xml.etree.ElementTree as E
def _validate_db_row(row, want, column_names, sequence_key, mapping, sequence):
    assert set(row) == set(column_names), "SQL column names differ from the target contract"
    assert row['RPT_SEQ'] == sequence
    assert row[sequence_key] == f'{sequence+1:012X}'
    assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', row['TRX_DATE'])
    for column in column_names:
        if column not in ['RPT_SEQ', sequence_key, 'TRX_DATE']:
            assert row[column] == want.get(mapping[column]), column

def _validate_schema_column(actual, table, model, canonical):
    assert actual['name'] == table['name'] == model['name'] == canonical['name']
    assert actual['sqlType'] == canonical['sqlType'], "SQL type differs from canonical DDL"
    clr = {'int': 'Int32', 'varchar': 'String', 'nvarchar': 'String'}[actual['sqlType']]
    assert clr == table['clrType'] == model['clrType']
    assert bool(actual['nullable']) == table['nullable'] == model['nullable'] == canonical['nullable']
    assert actual['maxLength'] == canonical['maxLength']
    if clr == 'String':
        assert actual['maxLength'] == table['maxLength'] * (2 if actual['sqlType'] == 'nvarchar' else 1)
    else:
        assert actual['precision'] == 10 and actual['scale'] == 0 and actual['maxLength'] == 4


def _canonical_columns(path):
    text = path.read_text(); text = text[text.index('CREATE TABLE'):]
    fields = re.findall(r'^\s*\[([A-Z_]+)\] (INT|VARCHAR|NVARCHAR)(?:\((\d+)\))?( NOT NULL)?[,)]', text, re.M)
    assert fields, "Canonical DDL has no recognized columns"
    return [dict(name=name, sqlType=sqltype.lower(), nullable=not required,
                 maxLength=4 if sqltype == 'INT' else int(length) * (2 if sqltype == 'NVARCHAR' else 1))
            for name, sqltype, length, required in fields]


def main():
    p=argparse.ArgumentParser();p.add_argument('--workdir',type=Path,required=True);p.add_argument('--kind',choices=['suspend','dropout'],required=True);p.add_argument('--db-export-dir',type=Path);p.add_argument('--schema-probe-dir',type=Path);a=p.parse_args();out=a.workdir;suspend=a.kind=='suspend';width=28
    N={'m':'http://schemas.openxmlformats.org/spreadsheetml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
    def read(path,sheet):
     with zipfile.ZipFile(path) as z:
      wb=E.fromstring(z.read('xl/workbook.xml'));rid=next(s for s in wb.findall('m:sheets/m:sheet',N) if s.attrib['name']==sheet).attrib['{'+N['r']+'}id'];rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.attrib['Target'] for x in rels if x.attrib['Id']==rid);target=target.lstrip('/') if target.startswith('/') else 'xl/'+target
      strings=[]
      if 'xl/sharedStrings.xml' in z.namelist():strings=[''.join(t.text or '' for t in x.findall('.//m:t',N)) for x in E.fromstring(z.read('xl/sharedStrings.xml'))]
      rows={}
      for row in E.fromstring(z.read(target)).findall('m:sheetData/m:row',N):
       cells=['']*width
       for c in row:
        idx=0
        for ch in ''.join(x for x in c.attrib['r'] if x.isalpha()):idx=idx*26+ord(ch)-64
        if idx>width:continue
        cell_value=c.findtext('m:v',default='',namespaces=N)
        if c.attrib.get('t')=='s':cell_value=strings[int(cell_value)]
        elif c.attrib.get('t')=='inlineStr':cell_value=''.join(t.text or '' for t in c.findall('.//m:t',N))
        cells[idx-1]=cell_value
       rows[int(row.attrib['r'])]=cells
      return rows

    def items(path,field=None):
     """Stream a flat array of JSON objects without loading large dual-table plans."""
     decoder=json.JSONDecoder();pattern=re.compile(r'"'+re.escape(field)+r'"\s*:\s*\[') if field else re.compile(r'^\s*\[')
     with path.open(encoding='utf-8') as f:
      buf='';pos=0
      while True:
       chunk=f.read(65536);assert chunk,('array not found',path,field)
       buf+=chunk;m=pattern.search(buf)
       if m:pos=m.end();break
       buf=buf[-256:]
      while True:
       while pos<len(buf) and (buf[pos].isspace() or buf[pos]==','):pos+=1
       if pos==len(buf):buf=f.read(65536);pos=0;assert buf;continue
       if buf[pos]==']':return
       try:obj,end=decoder.raw_decode(buf,pos)
       except json.JSONDecodeError:
        tail=f.read(65536);assert tail,('incomplete JSON',path);buf=buf[pos:]+tail;pos=0;continue
       assert isinstance(obj,dict);yield obj;pos=end
       if pos>65536:buf=buf[pos:];pos=0

    m=json.loads(next((out/'normalized').glob('*.manifest.json')).read_text());sheet=m['sourceSheet'];assert hashlib.sha256(Path(m['sourcePath']).read_bytes()).hexdigest()==m['sourceSha256'];assert hashlib.sha256(Path(m['outputPath']).read_bytes()).hexdigest()==m['outputSha256'];raw=read(m['sourcePath'],sheet);norm=read(m['outputPath'],sheet);source=[r for n,r in sorted(norm.items()) if n>=2];assert [r for n,r in sorted(raw.items()) if n>=6]==source
    ledger=json.loads((out/'before-ledger.json').read_text());assert ledger['sourceSha256']==m['outputSha256'];keys={r['UNIVERSITY_ID'].strip():r['UNIVERSITY_KEY'].strip() for r in json.loads((out/'reference-snapshot.json').read_text())};ids={r[26].strip().zfill(4) for r in source};assert ids<=keys.keys();assert len(ids)==148 and len(keys)==150
    factors=['-']+([f'N{i:03}' for i in range(1,16)]+['N014'] if suspend else [f'L{i:03}' for i in range(1,13)]);countindices=[8]+list(range(10,26)) if suspend else [10]+list(range(13,20))+list(range(21,26));statusfield='suspendStatus' if suspend else 'dropoutStatus';prefix='SUSPEND' if suspend else 'DROPOUT';keyfield='temporarySuspendKey' if suspend else 'temporaryDropOutKey';serial='suspendSerialKey' if suspend else 'dropOutSerialKey';groupfields=['rptMstKey','dataSource','universityKey','level','dns']+(['term'] if suspend else [])+['factor','identityStatus','gender',statusfield];groups=collections.defaultdict(int);buckets=collections.defaultdict(lambda:{'rows':0,'countSum':0})
    def details(collect=False):
     idx=0
     for cells in source:
      c=[x.strip() for x in cells];year=c[0];sem='2' if suspend else c[1];assert year=='113' and sem in ['1','2'];counts=[int(c[i]) for i in countindices]
      if suspend:assert int(c[9])==sum(counts[1:])
      else:assert int(c[11])==int(c[12])+int(c[20]) and int(c[12])==sum(counts[1:8]) and int(c[20])==sum(counts[8:])
      dept=c[4] if suspend else c[5];gender=c[7] if suspend else c[9];gender={'男':'Male','女':'Female'}.get(gender,gender)
      for j,count in enumerate(counts):
       status='-' if j==0 else 'StudentInitiatedSuspend' if j<=(14 if suspend else 7) else 'UniversityOrderedSuspend'
       row=dict(rptSeq=idx,**{keyfield:f'DRYRUN-STAT-{prefix}-DETAIL-{idx+1:06}',serial:1},rptMstKey=f'PERIOD-{year}-{sem}',dataSource='STAT',universityKey=keys[c[26].zfill(4)],departmentId=c[27],departmentName=unicodedata.normalize('NFKC',dept),level=c[6] if suspend else c[8],dns=c[5] if suspend else c[7],factor=factors[j],gender=gender,count=count,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1,**{'class':None if suspend or not c[6] else unicodedata.normalize('NFKC',c[6]),'identityStatus':'Normal' if j==0 else 'Suspend' if suspend else 'DropOut',statusfield:status})
       if suspend:row['term']='-' if j==0 else 'TOTAL'
       if collect:
        groups[tuple(row[f] for f in groupfields)]+=count;b=buckets[row['rptMstKey']+'|'+row['identityStatus']+'|'+row['factor']+'|'+status];b['rows']+=1;b['countSum']+=count
       idx+=1;yield row

    def summaries():
     for idx,(key,count) in enumerate(sorted(groups.items())):
      assert -2147483648<=count<=2147483647
      yield dict(rptSeq=idx,**{keyfield:f'DRYRUN-STAT-{prefix}-UNIVERSITY-{idx+1:06}',serial:1},**dict(zip(groupfields,key)),count=count,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1)

    def plan_header(path):
     with path.open(encoding='utf-8') as f:prefix=f.read(8192)
     start=prefix.index('"writePlan"');start=prefix.index('{',start);end=prefix.index('"detailRows"',start)
     return json.loads(prefix[start:end].rstrip().rstrip(',')+'}')
    expected_header=dict(detailTableName='STAT_SUSPEND_STUDENT_STATISTICS' if suspend else 'STAT_DROP_OUT_STUDENT_STATISTICS',universityTableName='STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS' if suspend else 'STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS',dryRun=True,universityResolutionMode='Legacy')
    assert plan_header(out/'before-plan.json')==plan_header(out/'after-plan.json')==expected_header

    rowcounts={}
    for field,expected in [('detailRows',details(True)),('universityRows',summaries())]:
     n=0
     for n,(before,after,want) in enumerate(itertools.zip_longest(items(out/'before-plan.json',field),items(out/'after-plan.json',field),expected),1):assert before==after=={k:v for k,v in want.items() if v is not None},(field,n)
     rowcounts[field]=n
    assert rowcounts==({'detailRows':322762,'universityRows':25330} if suspend else {'detailRows':506857,'universityRows':39039})
    facts=dict(sourceRows=len(source),rawNormalizedAll28TokensExact=True,rawSha256=m['sourceSha256'],normalizedSha256=m['outputSha256'],dataChecksum=m['dataChecksum'],sourceSchoolCoverage=len(ids),referenceSchoolCount=len(keys),missingSchools=[],beforeAfterWholeWritePlanExact=True,independentSourceAllFieldsExact=True,**rowcounts,numericBuckets=dict(buckets),formalReferenceAcceptance='NOT_RUN')
    if a.db_export_dir:
     mapping={'RPT_MST_KEY':'rptMstKey','DATA_SOURCE':'dataSource','UNIVERSITY_KEY':'universityKey','DEPARTMENT_ID':'departmentId','DEPARTMENT_NAME':'departmentName','LEVEL':'level','DNS':'dns','TERM':'term','FACTOR':'factor','GENDER':'gender','COUNT':'count','HAVE_DATA':'haveData','ACTIVE':'active','TRX_USER_KEY':'transactionUserKey','TRX_USER_SERIAL_KEY':'transactionUserSerialKey','CLASS':'class','IDENTITY_STATUS':'identityStatus','SUSPEND_STATUS':statusfield,'DROPOUT_STATUS':statusfield,('SUSPEND_SERIAL_KEY' if suspend else 'DROP_OUT_SERIAL_KEY'):serial}
     seqkey='SUSPEND_KEY' if suspend else 'DROP_OUT_KEY';total=sum(rowcounts.values())
     for label,expected,n,offset,colcount in [('detail',details,rowcounts['detailRows'],0,22 if suspend else 21),('university',summaries,rowcounts['universityRows'],rowcounts['detailRows'],19 if suspend else 18)]:
      column_names=['RPT_SEQ',seqkey,'SUSPEND_SERIAL_KEY' if suspend else 'DROP_OUT_SERIAL_KEY']+(['DATA_SOURCE','RPT_MST_KEY'] if suspend else ['RPT_MST_KEY','DATA_SOURCE'])+['UNIVERSITY_KEY']+(['DEPARTMENT_ID','DEPARTMENT_NAME'] if label=='detail' else [])+['LEVEL','DNS']+(['TERM'] if suspend else [])+['FACTOR']+(['IDENTITY_STATUS'] if label=='university' else [])+['GENDER','COUNT','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY']+(['CLASS','IDENTITY_STATUS'] if label=='detail' else [])+['SUSPEND_STATUS' if suspend else 'DROPOUT_STATUS']
      assert len(column_names)==colcount
      assert a.schema_probe_dir,'--schema-probe-dir is required for complete DB schema validation'
      title='Suspend' if suspend else 'DropOut';factory='Detail' if label=='detail' else 'University'
      probe=json.loads((a.schema_probe_dir/(title+'-'+factory+'-schema-probe.json')).read_text());schema=json.loads((a.db_export_dir/(label+'-schema.json')).read_text())
      assert [c['name'] for c in schema]==column_names
      assert [c['name'] for c in probe['columns']]==column_names
      assert [c['name'] for c in probe['model']]==column_names
      tablename=expected_header['detailTableName' if label=='detail' else 'universityTableName']
      canonical=_canonical_columns(Path(__file__).resolve().parents[7]/'Docs/ERD/HEIP_114_PRODUCTION/tables'/(tablename+'.md'))
      assert [c['name'] for c in canonical]==column_names
      for actual,table,model,want_column in zip(schema,probe['columns'],probe['model'],canonical):
       _validate_schema_column(actual,table,model,want_column)
      exported=items(a.db_export_dir/(label+'.json'));seen=0
      for run in range(2):
       for i,want in enumerate(expected()):
        row=next(exported);seq=run*total+offset+i;_validate_db_row(row,want,column_names,seqkey,mapping,seq);seen+=1
      assert seen==2*n and next(exported,None) is None
     metadata=json.loads((a.db_export_dir/'metadata.json').read_text());assert metadata['sequenceValue']==2*total;assert metadata['detailRows']==2*rowcounts['detailRows'] and metadata['universityRows']==2*rowcounts['universityRows'];facts.update(database=metadata['database'],databaseTwoRunsAllColumnsExact=True,actualDdlDataTableModelAllColumnsExact=True,sequenceValue=2*total,continuousAllocatedKeysAndRptSeq=True)
    print(json.dumps(facts,ensure_ascii=False,indent=2))

if __name__ == '__main__':
    main()
