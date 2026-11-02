"""Independent OOXML source oracle: fixed approved source coordinates, no mapper import."""
import json,zipfile,posixpath
from pathlib import Path
from decimal import Decimal,ROUND_HALF_UP
from xml.etree import ElementTree as E
NS='http://schemas.openxmlformats.org/spreadsheetml/2006/main';REL='http://schemas.openxmlformats.org/officeDocument/2006/relationships';n={'s':NS}
PROFILES=[('technical_raw',147),('higher_raw_113_2',74),('higher_raw_114_1',73),('technical_base',147),('technical_correction',8),('higher_113_2',74),('higher_114_1',73)]

def column(ref):
 result=0
 for c in ref:
  if not c.isalpha():break
  result=result*26+ord(c)-64
 return result

def original(source,profile):
 raw='_raw' in profile;technical=profile=='technical_raw';sheet='校17'if technical else '工作表2'if profile in ['technical_base','higher_114_1']else '工作表1';start=5 if technical else 4 if raw else 2;count=148 if raw else dict(PROFILES)[profile];end=start+count-1
 columns=[1,2,5,7,8,9,10,11,12]if technical else [21,22,25,27,28,29,30,31,32]if raw else list(range(1,10));window=list(range(1,13))if technical else list(range(21,33))if raw else list(range(1,10))
 with zipfile.ZipFile(source)as z:
  wb=E.fromstring(z.read('xl/workbook.xml'));sheets=wb.find('s:sheets',n);rid=next(s.get('{'+REL+'}id')for s in sheets if s.get('name')==sheet);rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(r.get('Target')for r in rels if r.get('Id')==rid);path=target.lstrip('/')if target.startswith('/')else posixpath.normpath('xl/'+target);xml=E.fromstring(z.read(path));strings=[''.join(s.itertext())for s in E.fromstring(z.read('xl/sharedStrings.xml')).findall('s:si',n)]if 'xl/sharedStrings.xml'in z.namelist()else[]
  styles=E.fromstring(z.read('xl/styles.xml'))if 'xl/styles.xml'in z.namelist()else None;formats=[int(x.get('numFmtId','0'))for x in styles.findall('s:cellXfs/s:xf',n)]if styles is not None else[0];codes={0:'General',3:'#,##0',9:'0%',10:'0.00%',49:'@'};codes.update({int(x.get('numFmtId')):x.get('formatCode')for x in styles.findall('s:numFmts/s:numFmt',n)}if styles is not None else{})
  physical=[]
  for row in xml.findall('s:sheetData/s:row',n):
   cells=[]
   for c in row.findall('s:c',n):
    cache=c.findtext('s:v',namespaces=n);typ=c.get('t');inline=c.find('s:is',n);value=strings[int(cache)]if typ=='s'and cache is not None else ''.join(inline.itertext())if typ=='inlineStr'and inline is not None else cache or '';formula=c.find('s:f',n);style=int(c.get('s','0'));fmt=formats[style]if style<len(formats)else None
    cells.append(dict(coordinate=c.get('r'),rawValue=value,type=typ,cachedValue=cache,formula=formula.text or ''if formula is not None else '',formulaPresent=formula is not None,formulaAttributes=dict(formula.attrib)if formula is not None else{},styleIndex=style,numberFormatId=fmt,numberFormatCode=codes.get(fmt,'')))
   physical.append(dict(sourceRow=int(row.get('r')),cells=cells))
  merges=[m.get('ref')for m in xml.findall('s:mergeCells/s:mergeCell',n)];other=[s.get('name')for s in sheets if s.get('name')!=sheet]
 byrow={r['sourceRow']:{column(c['coordinate']):c['rawValue']for c in r['cells']}for r in physical};data=[];retained=[]
 for number in range(start,end+1):
  values=byrow[number];selected=[values.get(c,'')for c in columns];kind='retained';reason=None
  if raw and values[4 if technical else 24]not in (['技專校院']if technical else['一般大學','宗教研修學院']):kind='selection';reason='Source classification is outside the configured values: '+values[4 if technical else 24]
  elif technical and selected[:3]==['114','上','1148']:
   assert selected[3:]==['','','','','#DIV/0!','#DIV/0!'];kind='approved-problem';reason='停辦學校四項授課數空白且兩比例#DIV/0!；依使用者裁定隔離，不補0。'
  elif profile=='higher_raw_114_1'and selected[:3]==['114','上','1R04']:
   assert selected[3:]==['0','0','0','0','#DIV/0!','#DIV/0!'];kind='approved-problem';reason='四項授課數皆0且兩比例#DIV/0!；依使用者裁定隔離，不補0。'
  if kind=='retained':retained.append(selected)
  data.append(dict(sourceRow=number,kind=kind,reason=reason,sourceValues=[values.get(c,'')for c in range(1,max(values,default=0)+1)],projectedSourceValues=[values.get(c,'')for c in window],ratioOrdinal=len(retained)-1 if kind=='retained'else None,allocationOrdinals=list(range((len(retained)-1)*4,len(retained)*4))if kind=='retained'else[]))
 return dict(sheet=sheet,physicalRows=physical,merges=merges,scopeExcluded=other,dataRows=data,retained=retained,columns=columns,window=window,start=start,end=end)

def verify_source(m):
 expected=original(m['sourcePath'],m['profile']);ledger=m['sourceWorksheetLedger'];actual=ledger['physicalRows'];assert len(actual)==len(expected['physicalRows']);disposition={r['sourceRow']:r['kind']for r in expected['dataRows']}
 for want,got in zip(expected['physicalRows'],actual):
  assert want['sourceRow']==got['sourceRow'];assert len(want['cells'])==len(got['cells'])
  for a,b in zip(want['cells'],got['cells']):
   assert all(b[k]==v for k,v in a.items()),(m['profile'],a['coordinate'],'raw facts differ')
   number=want['sourceRow'];col=column(a['coordinate']);kind='header'if number<expected['start']else 'after-data-boundary'if number>expected['end']else 'outside-source-range'if col not in expected['window']else disposition[number]if disposition[number]!='retained'else'retained-output'if col in expected['columns']else'source-column-not-selected';assert b['disposition']==kind
   if kind=='retained-output':assert b['outputColumn']==expected['columns'].index(col)+1
 assert ledger['physicalCellCount']==sum(len(r['cells'])for r in expected['physicalRows']);assert ledger['merges']==expected['merges'];assert m['scopeExcluded']==[dict(sheetName=s,sourceSha256=m['sourceSha256'],reason='not-selected-worksheet')for s in expected['scopeExcluded']]
 assert len(ledger['dataRows'])==len(expected['dataRows']);ex={r['sourceRow']:r for r in m['excludedRows']}
 for want,got in zip(expected['dataRows'],ledger['dataRows']):
  assert want['sourceRow']==got['sourceRow'];assert got['kind']==('retained'if want['kind']=='retained'else'excluded')
  if want['kind']=='retained':assert got['outputRow']==want['ratioOrdinal']+2
  else:
   row=ex.pop(want['sourceRow']);assert row['kind']==want['kind']and row['reason']==got['reason']==want['reason'];width=max(len(row['sourceValues']),len(want['sourceValues']));assert row['sourceValues']+['']*(width-len(row['sourceValues']))==want['sourceValues']+['']*(width-len(want['sourceValues']));assert row['projectedSourceValues']==want['projectedSourceValues']
 assert not ex
 from openpyxl import load_workbook
 b=load_workbook(m['outputPath'],data_only=False);rows=[list(row)for row in b[m['outputSheet']].iter_rows(min_row=2,values_only=True)];b.close();assert rows==expected['retained'];return expected

def project(m,universities,periods):
 expected=original(m['sourcePath'],m['profile']);result=[[],[]]
 for i,row in enumerate(expected['retained']):
  year,semester,school=row[:3];semester={'上':'1','下':'2'}[semester];school=school.zfill(4);key=f'{year}-S20-{school}-{semester}';common=dict(serialNumber=1,active='N',transactionUser='Robot',transactionUserSerialKey=1)
  ratio=dict(common,rptSeq=i,id=key,dataSource='HEDB'if m['profile'].startswith('higher')else'TVEDB',periodKey=periods[(int(year),int(semester))],universityKey=universities[school],fullTimeTeacherTeachingRatio=(Decimal(row[7])*100).quantize(Decimal('.01'),rounding=ROUND_HALF_UP),partTimeTeacherTeachingRatio=(Decimal(row[8])*100).quantize(Decimal('.01'),rounding=ROUND_HALF_UP));result[0].append(ratio)
  for j,(value,teacher,course)in enumerate(zip(row[3:7],['Full','Full','Part','Part'],['Required','Elective','Required','Elective'])):
   count=Decimal(value);assert count==int(count);result[1].append(dict(common,rptSeq=i*4+j,teacherCourseId=key,teacherType=teacher,courseType=course,allocation=int(count)))
 return result
