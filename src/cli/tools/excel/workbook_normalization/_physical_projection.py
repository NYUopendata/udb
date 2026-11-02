"""Declarative wide projection with semantic presence and original-cell accounting."""
import json
import math
from decimal import Decimal, InvalidOperation
from ._models import NormalizationError, NormalizedSheet
from ._openxml import cell_position
from ._text import pad_row

def fail(code,message):raise NormalizationError('PhysicalProjection'+code,message)
def normalize_physical_projection(matrix,rule,facts,merged,physical_row_numbers=None):
 from ._normalization import find_header_block
 p=rule.physical_projection
 if not isinstance(p,dict):fail('InvalidConfig','Physical projection policy required.')
 multi=p.get('mergedPolicy')=='declared-header-only'
 formats=p.get('numericFormats')
 lexical=isinstance(formats,dict) and bool(formats) and all(str(k).isdigit() and isinstance(v,dict) and set(v)=={'policy','formatCode'} and v['policy']=='finite-raw-lexeme' and isinstance(v['formatCode'],str) and v['formatCode'] for k,v in formats.items())
 if p.get('formulaPolicy')!='reject' or p.get('mergedPolicy') not in ('reject','declared-header-only') or (not lexical and formats not in ({},{'0':'invariant-general','49':'text'},{'0':'finite-int32-integer'},{'0':'finite-int32-integer','3':'integer-grouped'},{'0':'binary64-g15-finite-abs-lt-1e8-scale-lte-2','49':'binary64-g15-finite-abs-lt-1e8-scale-lte-2'})) or p.get('blankRowPolicy')!='stop-and-report-remainder' or p.get('blankTailPolicy')!='stop-when-blank-column-index-exceeds-physical-cell-count':fail('InvalidConfig','Explicit physical projection policies required.')
 header=find_header_block(matrix,rule.source_headers)
 header_end=header+len(rule.source_headers)
 if multi:
  from ._openxml import column_name
  if header!=0 or p.get('headerRows')!=list(range(1,header_end+1)) or not isinstance(p.get('headerMergedRanges'),list):fail('InvalidConfig','Declared contiguous original header rows required.')
  if any(m.end_row>=header_end or m.start_row<0 for m in merged):fail('MergedCellsNotAllowed','Data merges are not supported.')
  merge_names=[f'{column_name(m.start_col+1)}{m.start_row+1}:{column_name(m.end_col+1)}{m.end_row+1}' for m in merged]
  if len(set(p['headerMergedRanges']))!=len(p['headerMergedRanges']) or sorted(merge_names)!=sorted(p['headerMergedRanges']):fail('HeaderMergeMismatch','Header merge inventory differs.')
  if any(f.get('formula') is not None for f in facts.values()):fail('FormulaNotAllowed','Original formulas are not supported.')
 elif merged:fail('MergedCellsNotAllowed','Merged source cells are not supported.')
 columns=p.get('columns');row_header=p.get('sourceRowHeader');presence_header=p.get('presenceHeader')
 ordinal_header=p.get('sourceRowOrdinalHeader');physical_inventory=p.get('rowInventoryPolicy')=='physical-rows'
 if (ordinal_header is not None or p.get('rowInventoryPolicy') is not None) and (not physical_inventory or ordinal_header not in rule.headers or ordinal_header in (row_header,presence_header) or not physical_row_numbers):fail('InvalidConfig','Physical inventory and a distinct ordinal header must be enabled together.')
 if not isinstance(columns,list) or not columns or (not multi and len(rule.source_headers)!=1) or row_header not in rule.headers or presence_header not in rule.headers or row_header==presence_header or len(set(rule.headers))!=len(rule.headers):fail('InvalidConfig','Unique fixed headers and mappings required.')
 lookup={};targets=set()
 for item in columns:
  c=item.get('sourceColumn');t=item.get('targetHeader')
  if type(c) is not int or not 1<=c<=len(rule.source_headers[0]) or c in lookup or t not in rule.headers or t in (row_header,presence_header,ordinal_header) or t in targets:fail('InvalidConfig','Columns must map uniquely to fixed semantic headers.')
  lookup[c]=t;targets.add(t)
 derived_policy='constantColumns' in p or 'absentColumns' in p
 constants=p.get('constantColumns',[]);absent=p.get('absentColumns',[])
 if not isinstance(constants,list) or not isinstance(absent,list):fail('InvalidConfig','Derived/absent declarations must be lists.')
 derived_targets=set();reserved={row_header,presence_header,ordinal_header}
 for item in constants:
  if not isinstance(item,dict) or set(item)!={'targetHeader','value','reason'}:fail('InvalidConfig','Explicit constant metadata declaration required.')
  t=item['targetHeader']
  if not isinstance(t,str) or t not in rule.headers or t in reserved or t in targets or t in derived_targets or not isinstance(item['value'],str) or not item['value'] or item['reason']!='profile-metadata':fail('InvalidConfig','Constants must be unique text metadata outside physical mappings.')
  derived_targets.add(t)
 if any(not isinstance(t,str) or t not in rule.headers or t in reserved or t in targets or t in derived_targets for t in absent) or len(set(absent))!=len(absent):fail('InvalidConfig','Absent columns must be unique unmapped semantic headers.')
 if derived_policy and set(rule.headers)!=targets|derived_targets|set(absent)|reserved:fail('InvalidConfig','Every semantic column requires physical, constant or absent disposition.')
 by_row={};header_cells={}
 if physical_inventory and (header!=0 or physical_row_numbers[:header_end]!=list(range(1,header_end+1))):fail('InvalidConfig','Physical inventory requires original header row one.')
 for coordinate,f in facts.items():
  r,c=cell_position(coordinate);r+=1;c+=1
  if r<=header_end:
   if multi:
    value=f.get('decodedRawValue','')
    header_cells.setdefault(r,[]).append(dict(coordinate=coordinate,column=c,rawValue=value,value=value,physicalBlank=bool(f.get('physicalBlank')),numberFormatId=f.get('numberFormatId'),numberFormatCode=f.get('numberFormatCode'),type=f.get('type')))
   continue
  if c>len(rule.source_headers[0]):fail('UnknownSourceColumn',coordinate)
  raw=pad_row(list(matrix[r-1]) if r<=len(matrix) else [],c)[c-1]
  if f.get('formula') is not None:fail('FormulaNotAllowed',coordinate)
  if f.get('type') not in (None,'n','s','str','inlineStr'):fail('UnsupportedCellType',coordinate)
  value=raw
  if not f.get('physicalBlank') and f.get('type') in (None,'n') and raw:
   if str(f.get('numberFormatId')) not in p['numericFormats']:fail('UnsupportedNumericFormat',coordinate)
   if lexical and f.get('numberFormatCode')!=formats[str(f.get('numberFormatId'))]['formatCode']:fail('UnsupportedNumericFormat',coordinate)
   try:
    if lexical:
     number=Decimal(raw)
     if not number.is_finite():fail('UnsupportedNumericPrecision',coordinate)
    elif p['numericFormats'][str(f.get('numberFormatId'))]=='binary64-g15-finite-abs-lt-1e8-scale-lte-2':
     binary=float(raw)
     if not math.isfinite(binary):fail('UnsupportedNumericPrecision',coordinate)
     number=Decimal(format(binary,'.15g'))
     if abs(number)>=Decimal('100000000') or number*100!=(number*100).to_integral_value():fail('UnsupportedNumericPrecision',coordinate)
    elif p['numericFormats'][str(f.get('numberFormatId'))] in ('finite-int32-integer','integer-grouped'):
     number=Decimal(raw)
     if not number.is_finite() or number!=number.to_integral_value() or not -2147483648<=number<=2147483647:fail('UnsupportedNumericPrecision',coordinate)
    else:
     number=Decimal(raw)
     if not number.is_finite():raise InvalidOperation()
    if not lexical:
     value=format(number,'f')
     if '.' in value:value=value.rstrip('0').rstrip('.')
     if number==0:value='0'
     if p['numericFormats'][str(f.get('numberFormatId'))]=='integer-grouped':value=format(number,',.0f')
   except (InvalidOperation,ValueError,OverflowError):
    fail('UnsupportedNumericPrecision' if lexical or p['numericFormats'][str(f.get('numberFormatId'))].startswith('binary64') or p['numericFormats'][str(f.get('numberFormatId'))] in ('finite-int32-integer','integer-grouped') else 'UnsupportedNumericFormat',coordinate)
  stored=dict(coordinate=coordinate,column=c,rawValue=raw,value=value,physicalBlank=bool(f.get('physicalBlank')),numberFormatId=f.get('numberFormatId'),type=f.get('type'))
  if multi:stored['numberFormatCode']=f.get('numberFormatCode')
  by_row.setdefault(r,[]).append(stored)
 if not by_row:fail('NoDataRows','No physical source rows.')
 first,last=header_end+1,(physical_row_numbers[-1] if physical_inventory else max(by_row));data=[];ledger=[];excluded=[];source=[];numbers=[];stopped=False
 inventory_numbers=[n for n in physical_row_numbers if n>header_end] if physical_inventory else range(first,last+1)
 if physical_inventory and any(n not in physical_row_numbers for n in by_row):fail('InvalidPhysicalRowInventory','Cell row outside physical row inventory.')
 for ordinal,number in enumerate(inventory_numbers):
  cells=by_row.get(number,[]);raw_values=list(matrix[number-1]) if number<=len(matrix) else [];source.append(raw_values)
  entry=dict(sourceRow=number,sourceValues=raw_values,sourceCells=cells,outputs=[],omittedCells=[])
  if physical_inventory:entry['sourceRowOrdinal']=ordinal
  if derived_policy:entry.update(derivedColumns=[],missingColumns=[dict(targetHeader=h,reason='source-column-absent') for h in absent])
  if not cells or all(c['physicalBlank'] for c in cells):stopped=True
  if stopped:
   excluded.append(dict(sourceRow=number,sourceValues=raw_values,sourceCells=cells,reason='after-first-physical-blank-row'))
   if physical_inventory:excluded[-1]['sourceRowOrdinal']=ordinal
   entry['omittedCells']=[dict(coordinate=c['coordinate'],reason='after-first-physical-blank-row') for c in cells]
  else:
   row={h:'' for h in rule.headers};row[row_header]=str(number);presence=[];tail=False
   if physical_inventory:row[ordinal_header]=str(ordinal)
   for cell in cells:
    if cell['physicalBlank'] and cell['column']-1>len(cells):tail=True
    target=lookup.get(cell['column'])
    if tail:entry['omittedCells'].append(dict(coordinate=cell['coordinate'],reason='after-physical-blank-tail-break'))
    elif target:
     row[target]=cell['value'];presence.append(target)
     entry['outputs'].append(dict(outputRow=len(data)+2,targetHeader=target,sourceCoordinate=cell['coordinate'],value=cell['value']))
    else:entry['omittedCells'].append(dict(coordinate=cell['coordinate'],reason='not-selected-column'))
   for item in constants:
    row[item['targetHeader']]=item['value'];entry['derivedColumns'].append(dict(outputRow=len(data)+2,**item))
   row[presence_header]=json.dumps(presence,ensure_ascii=False,separators=(',',':'));data.append([row[h] for h in rule.headers]);numbers.append(number)
  ledger.append(entry)
 metadata=dict(normalizationMode='physicalProjection',sourceRowCount=len(ledger),sourceRowLedger=ledger,excludedRows=excluded,sourceRowNumbers=numbers)
 if physical_inventory:metadata.update(sourcePhysicalRowNumbers=physical_row_numbers,sourceLastRowNumber=last)
 if multi:metadata.update(sourceHeaderLedger=[dict(sourceRow=n,sourceValues=list(matrix[n-1]),sourceCells=header_cells.get(n,[])) for n in range(1,header_end+1)],sourceHeaderMergedRanges=sorted(merge_names))
 return NormalizedSheet(rule.id,list(rule.headers),data,source,data,list(range(header+1,header_end+1)),first,last,['physicalProjectionWithPresence'],metadata)
