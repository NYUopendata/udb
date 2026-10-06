"""Declarative wide projection with semantic presence and original-cell accounting."""
import json
from decimal import Decimal, InvalidOperation
from ._models import NormalizationError, NormalizedSheet
from ._openxml import cell_position
from ._text import pad_row

def fail(code,message):raise NormalizationError('PhysicalProjection'+code,message)
def normalize_physical_projection(matrix,rule,facts,merged):
 from ._normalization import find_header_block
 p=rule.physical_projection
 if not isinstance(p,dict) or p.get('formulaPolicy')!='reject' or p.get('mergedPolicy')!='reject' or p.get('numericFormats')!={'0':'invariant-general','49':'text'} or p.get('blankRowPolicy')!='stop-and-report-remainder' or p.get('blankTailPolicy')!='stop-when-blank-column-index-exceeds-physical-cell-count':fail('InvalidConfig','Explicit physical projection policies required.')
 if merged:fail('MergedCellsNotAllowed','Merged source cells are not supported.')
 columns=p.get('columns');row_header=p.get('sourceRowHeader');presence_header=p.get('presenceHeader')
 if not isinstance(columns,list) or not columns or len(rule.source_headers)!=1 or row_header not in rule.headers or presence_header not in rule.headers or row_header==presence_header or len(set(rule.headers))!=len(rule.headers):fail('InvalidConfig','Unique fixed headers and mappings required.')
 lookup={};targets=set()
 for item in columns:
  c=item.get('sourceColumn');t=item.get('targetHeader')
  if type(c) is not int or not 1<=c<=len(rule.source_headers[0]) or c in lookup or t not in rule.headers or t in (row_header,presence_header) or t in targets:fail('InvalidConfig','Columns must map uniquely to fixed semantic headers.')
  lookup[c]=t;targets.add(t)
 header=find_header_block(matrix,rule.source_headers);by_row={}
 for coordinate,f in facts.items():
  r,c=cell_position(coordinate);r+=1;c+=1
  if r<=header+1:continue
  if c>len(rule.source_headers[0]):fail('UnknownSourceColumn',coordinate)
  raw=pad_row(list(matrix[r-1]) if r<=len(matrix) else [],c)[c-1]
  if f.get('formula') is not None:fail('FormulaNotAllowed',coordinate)
  if f.get('type') not in (None,'n','s','str','inlineStr'):fail('UnsupportedCellType',coordinate)
  value=raw
  if not f.get('physicalBlank') and f.get('type') in (None,'n') and raw:
   if str(f.get('numberFormatId')) not in p['numericFormats']:fail('UnsupportedNumericFormat',coordinate)
   try:
    number=Decimal(raw)
    if not number.is_finite():raise InvalidOperation()
    value=format(number,'f')
    if '.' in value:value=value.rstrip('0').rstrip('.')
   except InvalidOperation:fail('UnsupportedNumericFormat',coordinate)
  by_row.setdefault(r,[]).append(dict(coordinate=coordinate,column=c,rawValue=raw,value=value,physicalBlank=bool(f.get('physicalBlank')),numberFormatId=f.get('numberFormatId'),type=f.get('type')))
 if not by_row:fail('NoDataRows','No physical source rows.')
 first,last=header+2,max(by_row);data=[];ledger=[];excluded=[];source=[];numbers=[];stopped=False
 for number in range(first,last+1):
  cells=by_row.get(number,[]);raw_values=list(matrix[number-1]) if number<=len(matrix) else [];source.append(raw_values)
  entry=dict(sourceRow=number,sourceValues=raw_values,sourceCells=cells,outputs=[],omittedCells=[])
  if not cells or all(c['physicalBlank'] for c in cells):stopped=True
  if stopped:
   excluded.append(dict(sourceRow=number,sourceValues=raw_values,sourceCells=cells,reason='after-first-physical-blank-row'))
   entry['omittedCells']=[dict(coordinate=c['coordinate'],reason='after-first-physical-blank-row') for c in cells]
  else:
   row={h:'' for h in rule.headers};row[row_header]=str(number);presence=[];tail=False
   for cell in cells:
    if cell['physicalBlank'] and cell['column']-1>len(cells):tail=True
    target=lookup.get(cell['column'])
    if tail:entry['omittedCells'].append(dict(coordinate=cell['coordinate'],reason='after-physical-blank-tail-break'))
    elif target:
     row[target]=cell['value'];presence.append(target)
     entry['outputs'].append(dict(outputRow=len(data)+2,targetHeader=target,sourceCoordinate=cell['coordinate'],value=cell['value']))
    else:entry['omittedCells'].append(dict(coordinate=cell['coordinate'],reason='not-selected-column'))
   row[presence_header]=json.dumps(presence,ensure_ascii=False,separators=(',',':'));data.append([row[h] for h in rule.headers]);numbers.append(number)
  ledger.append(entry)
 metadata=dict(normalizationMode='physicalProjection',sourceRowCount=len(ledger),sourceRowLedger=ledger,excludedRows=excluded,sourceRowNumbers=numbers)
 return NormalizedSheet(rule.id,list(rule.headers),data,source,data,[header+1],first,last,['physicalProjectionWithPresence'],metadata)
