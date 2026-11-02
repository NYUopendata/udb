"""Independent source oracle: stdlib OOXML only, no production normalizer imports."""
import json, hashlib, re, posixpath
from pathlib import Path
from zipfile import ZipFile
from xml.etree import ElementTree as ET
from decimal import Decimal, ROUND_HALF_UP
BASE=Path('/home/cys/core/projects/udb-school')
OUT=Path('/tmp/school17-root-preread');OUT.mkdir(exist_ok=True)
NS={'x':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
S=NS['x']; R='http://schemas.openxmlformats.org/officeDocument/2006/relationships'
def sheet(path, name):
 with ZipFile(path) as z:
  strings=[]
  if 'xl/sharedStrings.xml' in z.namelist():
   strings=[''.join(n.itertext()) for n in ET.fromstring(z.read('xl/sharedStrings.xml')).findall('x:si',NS)]
  rel={x.attrib['Id']:x.attrib['Target'] for x in ET.fromstring(z.read('xl/_rels/workbook.xml.rels'))}
  w=ET.fromstring(z.read('xl/workbook.xml'))
  s=next(s for s in w.findall('x:sheets/x:sheet',NS) if s.attrib['name']==name)
  target=rel[s.attrib['{'+R+'}id']]; target=target.lstrip('/') if target.startswith('/') else posixpath.normpath('xl/'+target)
  rows={}
  for row in ET.fromstring(z.read(target)).findall('x:sheetData/x:row',NS):
   cells={}
   for c in row.findall('x:c',NS):
    v=c.find('x:v',NS); value=None if v is None else v.text
    cache=value;typ=c.get('t'); f=c.find('x:f',NS)
    if typ=='s': value=strings[int(value)]
    elif typ=='inlineStr':value=''.join(t.text or '' for t in c.findall('x:is//x:t',NS))
    cells[c.attrib['r']]={'value':value,'type':typ,'formula':None if f is None else f.text,'formulaPresent':f is not None,'formulaAttributes':{} if f is None else dict(f.attrib),'styleIndex':c.get('s'),'cachedValue':cache}
   rows[int(row.attrib['r'])]=cells
  return rows

def col(i):
 s=''
 while i:i,r=divmod(i-1,26);s=chr(65+r)+s
 return s

audit=json.loads((BASE/'src/cli/docs/school/report-migration/teacher-teaching-ratio/source-audit-2026-10-06.json').read_text())
profiles=[('raw-tvedb',0,'校17',5,152,1,147),('raw-hedb-113',3,'工作表1',4,151,21,74),('raw-hedb-114',4,'工作表1',4,151,21,73),('flat-tvedb-correction',1,'工作表1',2,9,None,8),('flat-tvedb',2,'工作表2',2,148,None,147),('flat-hedb-113',6,'工作表1',2,75,None,74),('flat-hedb-114',7,'工作表2',2,74,None,73)]
result=[]
for id,idx,name,start,end,offset,expected in profiles:
 src=audit[idx];p=Path(src['path']);sha=hashlib.sha256(p.read_bytes()).hexdigest();assert sha==src['sha256']
 rows=sheet(p,name); retained=[]; excluded=[]; selection=[]
 for rn in range(start,end+1):
  cells=rows[rn]
  def cell(i):return cells.get(col(i)+str(rn),{'value':None,'type':None,'formula':None})
  if offset:
   raw=[cell(i)['value'] for i in range(offset,offset+12)]
   if offset==21 and raw[3] not in ['一般大學','宗教研修學院']:
    selection.append({'row':rn,'class':raw[3]});continue
   if offset==1:assert raw[3]=='技專校院'
   values=[raw[i-1] for i in [1,2,5,7,8,9,10,11,12]]
   key=tuple(values[:3])
   if key==('114','上','1148'):
    assert idx==0 and rn==81 and values[3:7]==[None]*4 and values[7:]==['#DIV/0!']*2
    excluded.append({'row':rn,'reason':'closed_school_blank_counts_and_div0','raw':raw,'physicalCells':cells});continue
   if key==('114','上','1R04'):
    assert idx==4 and rn==58 and values[3:7]==['0']*4 and values[7:]==['#DIV/0!']*2
    excluded.append({'row':rn,'reason':'all_zero_counts_and_div0','raw':raw,'physicalCells':cells});continue
  else:values=[cell(i)['value'] for i in range(1,10)]
  assert all(v is not None for v in values)
  counts=[Decimal(v) for v in values[3:7]];assert all(v>=0 and v==v.to_integral() for v in counts)
  total=sum(counts);assert total>0
  ratios=[(Decimal(v)*100).quantize(Decimal('.01'),rounding=ROUND_HALF_UP) for v in values[7:]]
  # Cache matches arithmetic at target precision; cache lexemes remain authoritative output.
  if offset:
   computed=[(sum(counts[a:b])*100/total).quantize(Decimal('.01'),rounding=ROUND_HALF_UP) for a,b in [(0,2),(2,4)]]
   assert ratios==computed,(id,rn,ratios,computed)
  retained.append({'sourceRow':rn,'values':values,'percent2dp':list(map(str,ratios)),'cells':{k:v for k,v in cells.items() if v['formula']}})
 assert len(retained)==expected,(id,len(retained),expected)
 result.append({'id':id,'source':str(p),'sourceSha256':sha,'sheet':name,'retained':retained,'excluded':excluded,'selectionRejected':selection,'allPhysicalRows':rows})
(OUT/'root-source-oracle.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
print(json.dumps([{'id':p['id'],'retained':len(p['retained']),'excluded':len(p['excluded']),'otherClasses':len(p['selectionRejected'])} for p in result]))
