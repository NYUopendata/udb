"""Pure pre-state/source oracle. Never derives expectations from target rows."""
from collections import OrderedDict
from copy import deepcopy
from datetime import datetime
import re
from .identity import validate_identity

NUMERIC = {'RPT_SEQ', 'FINANCIAL_SITUATION_SERIAL_KEY', 'YEAR', 'COUNT', 'TRX_USER_SERIAL_KEY'}
COLUMNS = NUMERIC | {'FINANCIAL_SITUATION_KEY','DATA_SOURCE','UNIVERSITY_KEY','AUDIT_RANGE',
    'SITUATION','FACTOR','RESULT','COMMENT','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY'}
NULLABLE = {'FACTOR','RESULT','COMMENT'}
CLOCK = '__IMPORT_TIME__'

def key(row):
    return row['FINANCIAL_SITUATION_KEY'],row['FINANCIAL_SITUATION_SERIAL_KEY']

def valid_date(value):
    if not isinstance(value,str) or not re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',value):
        raise ValueError('Invalid audit timestamp')
    datetime.strptime(value,'%Y/%m/%d %H:%M:%S')

def validate_state(state, *, allow_clock=False):
    if not isinstance(state,dict) or set(state)!= {'main','log','sequence'}:
        raise ValueError('Snapshot requires main, log and sequence')
    if type(state['sequence']) is not int or not 0 <= state['sequence'] <= 2147483647:
        raise ValueError('Invalid SYS_SEQ snapshot')
    for table in ('main','log'):
        rows=state[table]
        if not isinstance(rows,list):raise ValueError('Snapshot rows must be a list')
        expected=COLUMNS | ({'LOG_DATE'} if table=='log' else set())
        for row in rows:
            if not isinstance(row,dict) or set(row)!=expected:raise ValueError('Snapshot column mismatch')
            for name,value in row.items():
                if name in NUMERIC:
                    if type(value) is not int or not -2147483648<=value<=2147483647:
                        raise ValueError('Snapshot integer mismatch')
                elif not isinstance(value,str) and not (name in NULLABLE and value is None):
                    raise ValueError('Snapshot text/null mismatch')
            if not row['FINANCIAL_SITUATION_KEY']:raise ValueError('Empty business key')
            if not (allow_clock and row['TRX_DATE']==CLOCK):valid_date(row['TRX_DATE'])
            if table=='log' and not (allow_clock and row['LOG_DATE']==CLOCK):valid_date(row['LOG_DATE'])
        if len({key(r) for r in rows})!=len(rows):raise ValueError('Duplicate business key/serial snapshot')
    if len({r['RPT_SEQ'] for r in state['main']})!=len(state['main']):raise ValueError('Duplicate main identity')

def project_upsert(source,before,*,main_first,main_increment,log_mode,log_first=None,log_increment=None):
    validate_state(before)
    validate_identity(main_first,main_increment)
    if log_mode not in ('copy','identity'):raise ValueError('Explicit LOG mode required')
    if log_mode=='identity':validate_identity(log_first,log_increment)
    elif log_first is not None or log_increment is not None:raise ValueError('Copy LOG must not specify identity')
    groups=OrderedDict()
    for row in source:
        groups.setdefault((row['YEAR'],row['UNIVERSITY_KEY']),[]).append(row)
    state=deepcopy(before); inserted=[]; new_logs=[]
    for (year,school),incoming in groups.items():
        existing=[r for r in state['main'] if r['YEAR']==year and r['UNIVERSITY_KEY']==school and r['ACTIVE']=='N']
        if existing:
            for row in existing:
                if row['FINANCIAL_SITUATION_SERIAL_KEY']==2147483647:raise ValueError('Serial overflow')
                new_logs.append(dict(row,LOG_DATE=CLOCK))
                row.update(RESULT=incoming[0]['RESULT'],COMMENT=incoming[0]['COMMENT'],TRX_DATE=CLOCK,
                    FINANCIAL_SITUATION_SERIAL_KEY=row['FINANCIAL_SITUATION_SERIAL_KEY']+1)
        else:inserted.extend(incoming)
    validate_identity(main_first,main_increment,len(inserted))
    if before['sequence']+len(inserted)>2147483647:raise ValueError('SYS_SEQ overflow')
    for i,row in enumerate(inserted):
        state['main'].append({k:v for k,v in row.items() if k in COLUMNS} | dict(
            RPT_SEQ=main_first+i*main_increment,FINANCIAL_SITUATION_KEY=f"{before['sequence']+i+1:012X}",TRX_DATE=CLOCK))
    if log_mode=='identity':
        validate_identity(log_first,log_increment,len(new_logs))
        for i,row in enumerate(new_logs):row['RPT_SEQ']=log_first+i*log_increment
    state['log'].extend(new_logs);state['sequence']+=len(inserted)
    validate_state(state,allow_clock=True)
    return dict(state=state,newLogKeys=[key(r) for r in new_logs],logMode=log_mode,
        inserted=len(inserted),updated=len(new_logs))

def compare_state(expected,actual):
    mismatches=[]; sums={}; clocks=set()
    try:validate_state(actual)
    except ValueError as error:return dict(success=False,mismatches=[str(error)],numericSums={})
    wanted=expected['state']; new_keys=set(expected['newLogKeys'])
    for table in ('main','log'):
        left={key(r):r for r in wanted[table]};right={key(r):r for r in actual[table]}
        if left.keys()!=right.keys():mismatches.append(table+': business keys/serials or count differ')
        for identity,row in left.items():
            found=right.get(identity)
            if found is None:continue
            for column,value in row.items():
                if table=='log' and identity in new_keys and column=='RPT_SEQ' and expected['logMode']=='identity':continue
                if column in ('TRX_DATE','LOG_DATE') and value==CLOCK:
                    valid_date(found[column]);clocks.add(found[column])
                elif value!=found[column]:mismatches.append(f'{table}:{identity}:{column}')
        if table=='log' and expected['logMode']=='identity':
            if sorted(r['RPT_SEQ'] for k,r in left.items() if k in new_keys)!=sorted(r['RPT_SEQ'] for k,r in right.items() if k in new_keys):
                mismatches.append('log: new identity set differs')
        sums[table]={}
        for column in ('RPT_SEQ','YEAR','COUNT'):
            source=sum(r[column] for r in wanted[table]);database=sum(r[column] for r in actual[table])
            sums[table][column]=dict(source=source,database=database,matched=source==database)
            if source!=database:mismatches.append(f'{table}:{column}:sum')
    if len(clocks)>1:mismatches.append('New audit timestamps differ')
    if wanted['sequence']!=actual['sequence']:mismatches.append('SYS_SEQ differs')
    return dict(success=not mismatches,mismatches=mismatches,numericSums=sums,
        insertedRowCount=expected['inserted'],updatedRowCount=expected['updated'],
        databaseRowCount=len(actual['main']),logRowCount=len(actual['log']))
