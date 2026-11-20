"""Controlled localhost HTTP -> real CLI -> JSON and XLSX, without target-table writes."""
import argparse,hashlib,json,os,subprocess,threading,time,sys
from pathlib import Path
from http.server import BaseHTTPRequestHandler,ThreadingHTTPServer
from openpyxl import Workbook,load_workbook
ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())
HEADERS=['學年度','學校代碼','學校名稱','課程資訊公開網址','採購案件公告網址2','採購案件公告網址','學校資訊公開網址']
def save(p,x):p.write_text(json.dumps(x,ensure_ascii=False,indent=2)+'\n')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main(a):
 a.output.mkdir(parents=True,exist_ok=False)
 settings=json.loads(a.settings.read_text());connection=settings['ConnectionStrings']['HEIP_Conn_Test'];parts=dict(p.split('=',1)for p in connection.split(';')if p);assert parts['Server']=='127.0.0.1,14383' and parts['Database']=='IPWEB_SCHOOL14_HTTP_20261006'
 request_log=[];race_path=a.output/'race.report.xlsx'
 class Handler(BaseHTTPRequestHandler):
  def do_GET(self):
   request_log.append(dict(path=self.path,time=time.time()))
   if self.path=='/race':race_path.write_text('KEEP')
   if self.path=='/slow':time.sleep(3.5)
   code=302 if self.path=='/redirect' else 404 if self.path=='/missing' else 403 if self.path=='/forbidden' else 200
   try:
    self.send_response(code)
    if code==302:self.send_header('Location','/final')
    self.send_header('Content-Length','0');self.end_headers()
   except (BrokenPipeError,ConnectionResetError):pass
  def log_message(self,*args):pass
 server=ThreadingHTTPServer(('127.0.0.1',0),Handler);thread=threading.Thread(target=server.serve_forever,daemon=True);thread.start();base=f'http://127.0.0.1:{server.server_port}'
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(label,rows):
  original=a.output/(label+'-高教-校14-seven-column-controlled.xlsx');artifact=a.output/(label+'.artifact.json');report=a.output/(label+'.report.xlsx')
  w=Workbook();sheet=w.active;sheet.title='工作表1';sheet.append(HEADERS)
  for row in rows:sheet.append(row)
  w.save(original);w.close();original_sha=sha(original)
  normalize_cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_excel.py'),'--source',str(original),'--config',str(ROOT/'src/cli/config/school-normalization.headers.json'),'--out',str(a.output/(label+'-normalized'))];normalized_proc=subprocess.run(normalize_cmd,capture_output=True,text=True);save(a.output/(label+'.normalize-process.json'),dict(argv=normalize_cmd,exit=normalized_proc.returncode));(a.output/(label+'.normalize.log')).write_text(normalized_proc.stdout+normalized_proc.stderr);assert normalized_proc.returncode==0
  manifest=next((a.output/(label+'-normalized')).glob('*.manifest.json'));meta=json.loads(manifest.read_text());normalized=Path(meta['outputPath']);assert meta['sourceSha256']==original_sha and meta['sourceRowCount']==len(rows)
  cmd=['dotnet',str(a.cli.resolve()),'sird-opendata-website-list','import','--file',str(normalized),'--manifest',str(manifest),'--target','json','--output',str(artifact),'--report-output',str(report)]
  started=time.time();p=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=30);ended=time.time()
  save(a.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=started,end=ended,endpoint=parts['Server'],database=parts['Database']))
  (a.output/(label+'.stdout.log')).write_text(p.stdout.replace(parts['Password'],'[REDACTED]'));(a.output/(label+'.stderr.log')).write_text(p.stderr.replace(parts['Password'],'[REDACTED]'))
  outcome=json.loads(p.stdout);assert p.returncode==0 and outcome['success'];assert outcome['persistence']['hasDatabaseSideEffects'] is False and artifact.is_file();assert sha(original)==original_sha and sha(normalized)==meta["outputSha256"]
  original_rows=[]
  source_book=load_workbook(original);sheet=source_book.active
  for row in sheet.iter_rows(min_row=2):original_rows.append([str(c.value)if c.value is not None else ''for c in row])
  source_book.close();assert original_rows==rows
  artifact_data=json.loads(artifact.read_text());actual=artifact_data['writePlan']['rows'];expected=[];categories={'課程資訊公開網址':'COURSE','採購案件公告網址':'PURCHASE','學校資訊公開網址':'IR','採購案件公告網址2':'PURCHASE2'}
  for raw in original_rows:
   for field,value in zip(HEADERS,raw):
    if field in categories:expected.append((int(raw[0]),categories[field],value.strip()if value.strip() or categories[field]=='PURCHASE2'else'-'))
  assert [(x['year'],x['category'],x['webAddress'])for x in actual]==expected
  return outcome,report,artifact
 try:
  rows=[['114',a.school_id,' =保留原值 ',f' {base}/ok ','',base+'/missing',base+'/forbidden'],['114',a.school_id,'二校',base+'/redirect',base+'/ok2',base+'/slow','badurl']]
  result,report,artifact=invoke('normal',rows);assert result['report']['success'] and result['report']['problemRowCount']==2 and result['report']['urlCount']==8
  w=load_workbook(report);assert w.sheetnames==['問題資料','網址檢查明細'];problems=list(w.worksheets[0].values);details=list(w.worksheets[1].values);assert len(problems)==3 and len(details)==9;assert [list(x[:7])for x in problems[1:]]==rows
  expected=['Success','OptionalBlank','HttpError','HttpError','Success','Success','Timeout','InvalidUrl'];assert [r[8]for r in details[1:]]==expected;assert details[3][9]== '404' and details[4][9]=='403';assert details[5][11]==base+'/final';assert '拒' in details[4][10];assert all(c.data_type!='f'for sheet in w for row in sheet for c in row);w.close()
  race,report,artifact=invoke('race',[['114',a.school_id,'race',base+'/race','',base+'/ok',base+'/ok2']]);assert not race['report']['success'] and report.read_text()=='KEEP';assert '請勿重跑' in race['report']['error'];assert any(x['code']=='ReportExportFailed'for x in race['diagnostics'])
  save(a.output/'receipt.json',dict(success=True,normalUrls=8,normalProblemRows=2,expectedResults=expected,reportFailureAfterJsonCommit=True,existingReportPreserved=True,databaseWrites=False,sourceHashesUnchanged=True,originalSourceRowsAndPlanOrder=True,baseUrl=base))
 finally:
  server.shutdown();server.server_close();thread.join();save(a.output/'http-requests.json',request_log)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);p.add_argument('--cli',required=True,type=Path);p.add_argument('--school-id',required=True);main(p.parse_args())
