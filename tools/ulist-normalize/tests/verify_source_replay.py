"""Independent raw-to-standard value audit. Does not import the converter implementation."""
import argparse
from collections import Counter
from decimal import Decimal, InvalidOperation
import hashlib
import json
from pathlib import Path
import re

import openpyxl

ROOT=Path(__file__).resolve().parents[3]
PROFILE_ROOT=Path(__file__).resolve().parents[1]/'profiles'
CONTRACT=ROOT/'core/design/ulist-cli-migration/contracts/standard-workbook.v1.json'


def file_hash(path):
    h=hashlib.sha256()
    with Path(path).open('rb') as f:
        while True:
            chunk=f.read(1048576)
            if not chunk:break
            h.update(chunk)
    return h.hexdigest()


def expected_value(raw, kind, fmt):
    if isinstance(raw,str):raw=raw.strip()
    if raw is None or raw=='':return None
    if isinstance(raw,str) and (raw.strip().casefold()=='null' or raw=='-'):return '-'
    if isinstance(raw,str) and any(ord(c) in range(0,9) or ord(c) in (11,12) or 14<=ord(c)<=31 or 0xd800<=ord(c)<=0xdfff for c in raw):
        raise ValueError('XML')
    if kind=='decimal':
        value=str(raw).strip()
        if value.endswith(('+','-')):
            if value.startswith(('+','-')):raise ValueError('sign')
            value=value[-1]+value[:-1].rstrip()
        value=value.replace(',','')
        if any(c not in '0123456789.+-' for c in value):raise ValueError('decimal')
        number=Decimal(value)
        if number.copy_abs()>Decimal('79228162514264337593543950335'):raise ValueError('range')
        fraction=format(number,'f').partition('.')[2].rstrip('0')
        if len(fraction)>28:raise ValueError('scale')
        return number
    if isinstance(raw,(int,float)):
        if fmt and all(c=='0' for c in fmt) and raw==int(raw):return format(int(raw),f'0{len(fmt)}d')
        if fmt not in ('General','@'):raise ValueError('format')
        return str(int(raw)) if raw==int(raw) else str(raw)
    if len(raw)>32767:raise ValueError('length')
    return raw


def verify(request_path, output, report):
    request=json.loads(request_path.read_text());manifest=json.loads((output/'manifest.json').read_text())
    contract=json.loads(CONTRACT.read_text());schemas={s['name']:s for s in contract['sheets']}
    source_by_id={s['id']:s for s in request['sources']}
    counts={name:Counter() for name in schemas};compared=0;source_hashes=0;cleaned=0;cleaning_rules=Counter()
    standard=openpyxl.load_workbook(output/'standard.xlsx',read_only=True,data_only=False)
    # Trailing blank cells are absent in XLSX XML, but present in the declared logical row.
    streams={name:iter(standard[name].iter_rows(max_col=len(schemas[name]['headers']))) for name in schemas}
    for name,rows in streams.items():assert [c.value for c in next(rows)]==schemas[name]['headers']
    row_ids=set()
    with (output/'provenance.jsonl').open() as prov:
        for source in manifest['sources']:
            item=source_by_id[source['id']];path=(request_path.parent/item['path']).resolve()
            assert file_hash(path)==item['sha256'];source_hashes+=1
            profile=json.loads((PROFILE_ROOT/(item['profile']+'.json')).read_text())
            is_xls=profile['format']=='xls'
            if is_xls:import xlrd
            original=xlrd.open_workbook(path,formatting_info=True) if is_xls else openpyxl.load_workbook(path,read_only=False,data_only=False)
            try:
                for name in source['tables']:
                    spec=profile['sheets'][name];schema=schemas[name]
                    rawsheet=original.sheet_by_name(spec['sheet']) if is_xls else original[spec['sheet']]
                    original_rows=rawsheet.get_rows() if is_xls else rawsheet.iter_rows()
                    for number,cells in enumerate(original_rows,1):
                        cells=list(cells)
                        raw=[None if c.ctype in (0,6) else c.value for c in cells] if is_xls else [c.value for c in cells]
                        formats=[original.format_map[original.xf_list[c.xf_index].format_key].format_str for c in cells] if is_xls else [c.number_format for c in cells]
                        row=json.loads(next(prov))
                        assert (row['source_id'],row['source_sheet'],row['source_row'])==(source['id'],spec['sheet'],number)
                        assert row['raw_values']==raw
                        assert row['raw_formats']==formats
                        expected_id=hashlib.sha256(json.dumps([source['provider'],source['id'],spec['sheet'],number],ensure_ascii=False,separators=(',',':')).encode()).hexdigest()
                        assert row['source_row_id']==expected_id and expected_id not in row_ids
                        row_ids.add(expected_id);counts[name]['scanned']+=1
                        values={h:None for h in schema['headers']}
                        invalid=[]
                        if number<=spec['header_row']:disposition='declared_header_or_note'
                        elif all(v is None or v=='' for v in raw):disposition='blank'
                        else:
                            expected_cleanings=[]
                            for column in spec['columns']:
                                target=column['target']
                                i=column['column']-1
                                if i<len(raw) and isinstance(raw[i],str):
                                    value=raw[i].strip()
                                    changed=value!=raw[i]
                                    if changed:
                                        expected_cleanings.append(dict(column=i+1,target=target,rule='TrimWhitespace',replacement=value))
                                        cleaning_rules['TrimWhitespace']+=1
                                    if value.casefold()=='null':
                                        expected_cleanings.append(dict(column=i+1,target=target,rule='NullTokenToDash',replacement='-'))
                                        cleaning_rules['NullTokenToDash']+=1
                                        changed=True
                                    cleaned+=int(changed)
                                if target is None:continue
                                try:values[target]=expected_value(raw[i] if i<len(raw) else None,schema['cell_types'][target],formats[i] if i<len(formats) else 'General')
                                except (ValueError,InvalidOperation):invalid.append(column['column'])
                            assert row['cleanings']==expected_cleanings
                            disposition='rejected' if invalid else 'emitted'
                        assert row['disposition']==disposition
                        if disposition=='rejected':assert [i['column'] for i in row['issues']]==invalid
                        counts[name][disposition]+=1
                        if disposition=='emitted':
                            expected_common=[source['provider'],request['year'],request['semester'],request['batch_id'],expected_id,request['section']]
                            values.update(zip(contract['common_headers'],expected_common))
                            actual=list(next(streams[name]));assert len(actual)==len(schema['headers'])
                            assert row['standard_row']==counts[name]['emitted']+1
                            for header,cell in zip(schema['headers'],actual):
                                assert cell.data_type!='f'
                                value=cell.value
                                if schema['cell_types'][header]=='decimal' and value not in (None,'-'):value=Decimal(str(value))
                                assert value==values[header],f'cell mismatch: {source["id"]}/{name}/{number}/{header}'
                                compared+=1
            finally:
                original.release_resources() if is_xls else original.close()
            assert file_hash(path)==item['sha256']
        assert next(prov,None) is None
    for stream in streams.values():assert next(stream,None) is None
    standard.close()
    result=json.loads((output/'normalization-result.json').read_text())
    assert result['cleaning']==dict(policy='trim-whitespace-null-to-dash-v2',replacements=cleaned,
                                   by_rule={k:cleaning_rules[k] for k in ['TrimWhitespace','NullTokenToDash']})
    assert manifest['cleaning_policy']=='trim-whitespace-null-to-dash-v2' and manifest['missing_value_marker']=='-'
    for name,count in counts.items():
        for key,value in result['counts'][name].items():assert count[key]==value
    for name,digest in manifest['artifacts'].items():assert file_hash(output/name)==digest
    summary={'scope':'raw_to_standard_values_and_provenance_only','status':'pass','source_hashes_verified_before_and_after':source_hashes,
             'source_rows_accounted':len(row_ids),'standard_cells_compared':compared,'null_tokens_replaced':cleaning_rules['NullTokenToDash'],
             'outer_whitespace_trimmed':cleaning_rules['TrimWhitespace'],'counts':{k:dict(v) for k,v in counts.items()},
             'converter_imported_as_oracle':False,'db_acceptance_executed':False}
    report.write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps(summary,ensure_ascii=False))


if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--manifest',required=True,type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--report',required=True,type=Path)
    a=p.parse_args();verify(a.manifest,a.output,a.report)
