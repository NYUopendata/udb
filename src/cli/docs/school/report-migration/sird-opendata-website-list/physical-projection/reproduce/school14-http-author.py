from pathlib import Path
r=Path.cwd();d=r/'src/cli/docs/school/report-migration/sird-opendata-website-list/physical-projection/reproduce';s=(r/'src/cli/tools/acceptance/school14_http_report_probe.py').read_text().replace('import argparse,hashlib,json,os,subprocess,threading,time','import argparse,hashlib,json,os,subprocess,threading,time,sys').replace('ROOT=Path(__file__).resolve().parents[4]','ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())');s=s.replace("HEADERS=['學年度','學校代碼','學校名稱','課程資訊公開網址','採購案件公告網址','學校資訊公開網址','採購案件公告網址2']","HEADERS=['學年度','學校代碼','學校名稱','課程資訊公開網址','採購案件公告網址2','採購案件公告網址','學校資訊公開網址']")
s=s.replace("original=a.output/(label+'-高教.xlsx');normalized=a.output/(label+'.normalized.xlsx');manifest=a.output/(label+'.manifest.json');artifact=", "original=a.output/(label+'-高教-校14-seven-column-controlled.xlsx');artifact=")
s=s.replace('w.save(original);w.close();normalized.write_bytes(original.read_bytes());original_sha=sha(original)', 'w.save(original);w.close();original_sha=sha(original)')
a=s.index('  save(manifest,');z=s.index('  cmd=',a);s=s[:a]+'''  normalize_cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_excel.py'),'--source',str(original),'--config',str(ROOT/'src/cli/config/school-normalization.headers.json'),'--out',str(a.output/(label+'-normalized'))];normalized_proc=subprocess.run(normalize_cmd,capture_output=True,text=True);save(a.output/(label+'.normalize-process.json'),dict(argv=normalize_cmd,exit=normalized_proc.returncode));(a.output/(label+'.normalize.log')).write_text(normalized_proc.stdout+normalized_proc.stderr);assert normalized_proc.returncode==0
  manifest=next((a.output/(label+'-normalized')).glob('*.manifest.json'));meta=json.loads(manifest.read_text());normalized=Path(meta['outputPath']);assert meta['sourceSha256']==original_sha and meta['sourceRowCount']==len(rows)
'''+s[z:]
s=s.replace('assert sha(original)==original_sha==sha(normalized)','assert sha(original)==original_sha and sha(normalized)==meta["outputSha256"]')
s=s.replace("base+'/missing',base+'/forbidden',''","'',base+'/missing',base+'/forbidden'").replace("base+'/slow','badurl',base+'/ok2'","base+'/ok2',base+'/slow','badurl'").replace("base+'/race',base+'/ok',base+'/ok2',''","base+'/race','',base+'/ok',base+'/ok2'")
s=s.replace("expected=['Success','HttpError','HttpError','OptionalBlank','Success','Timeout','InvalidUrl','Success']","expected=['Success','OptionalBlank','HttpError','HttpError','Success','Success','Timeout','InvalidUrl']").replace("details[2][9]== '404' and details[3][9]=='403'","details[3][9]== '404' and details[4][9]=='403'").replace("details[3][10]","details[4][10]")
s=s.replace("  return outcome,report,artifact",'''  original_rows=[]
  source_book=load_workbook(original);sheet=source_book.active
  for row in sheet.iter_rows(min_row=2):original_rows.append([str(c.value)if c.value is not None else ''for c in row])
  source_book.close();assert original_rows==rows
  artifact_data=json.loads(artifact.read_text());actual=artifact_data['writePlan']['rows'];expected=[];categories={'課程資訊公開網址':'COURSE','採購案件公告網址':'PURCHASE','學校資訊公開網址':'IR','採購案件公告網址2':'PURCHASE2'}
  for raw in original_rows:
   for field,value in zip(HEADERS,raw):
    if field in categories:expected.append((int(raw[0]),categories[field],value.strip()if value.strip() or categories[field]=='PURCHASE2'else'-'))
  assert [(x['year'],x['category'],x['webAddress'])for x in actual]==expected
  return outcome,report,artifact''')
s=s.replace("sourceHashesUnchanged=True,baseUrl=base)","sourceHashesUnchanged=True,originalSourceRowsAndPlanOrder=True,baseUrl=base)")
(d/'run_http_probe.py').write_text(s)
