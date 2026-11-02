"""Capture teacher20 Unicode change build/discovery/tests without altering expected behavior."""
import hashlib,json,subprocess,sys
from pathlib import Path
from xml.etree import ElementTree as ET
ROOT=Path(__file__).resolve().parents[7]
DOC=Path(__file__).resolve().parents[1]
UNIT=ROOT/'src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj'
FILES=[ROOT/'src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherActualMoreThanBasicHoursWriteStages.cs',ROOT/'src/cli/tests/IPWeb.AccountingImport.UnitTests/TeacherActualMoreThanBasicHoursUnicodeTests.cs']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main(phase):
    assert phase in ('red','green')
    out=DOC/'evidence'/('unicode-'+phase+'-20261102')
    out.mkdir(parents=True,exist_ok=False)
    snapshot={str(p.relative_to(ROOT)):sha(p) for p in FILES}
    for p in FILES:(out/p.name).write_bytes(p.read_bytes())
    def run(name,args):
        (out/(name+'.command.json')).write_text(json.dumps(args,ensure_ascii=False,indent=2)+'\n')
        with (out/(name+'.stdout.log')).open('w') as stdout,(out/(name+'.stderr.log')).open('w') as stderr:
            r=subprocess.run(args,cwd=ROOT,stdout=stdout,stderr=stderr)
        (out/(name+'.exit')).write_text(str(r.returncode)+'\n')
        print(name,r.returncode,flush=True)
        return r.returncode
    build=run('build',['dotnet','build',str(UNIT),'--no-restore','-v:q'])
    if build:raise SystemExit('Build failed; no RED claim')
    discovery=run('discovery',['dotnet','test',str(UNIT),'--no-build','--list-tests','--filter','FullyQualifiedName~TeacherActualMoreThanBasicHoursUnicodeTests','-v:q'])
    if discovery:raise SystemExit('Discovery failed; no RED claim')
    code=run('tests',['dotnet','test',str(UNIT),'--no-build','--filter','FullyQualifiedName~TeacherActualMoreThanBasicHoursUnicodeTests','--logger','trx;LogFileName=unicode.trx','--results-directory',str(out),'-v:q'])
    trx=ET.parse(out/'unicode.trx').getroot()
    tests=[]
    for x in trx.findall('.//{*}UnitTestResult'):
        tests.append({'name':x.attrib['testName'],'outcome':x.attrib['outcome'],'message':x.findtext('.//{*}Message')})
    after={str(p.relative_to(ROOT)):sha(p) for p in FILES}
    assert snapshot==after
    summary={'phase':phase,'sourceSha256':snapshot,'sourceUnchanged':True,'buildExit':build,'discoveryExit':discovery,'testExit':code,'counters':trx.find('.//{*}Counters').attrib,'tests':tests,'trxSha256':sha(out/'unicode.trx')}
    (out/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'counters':summary['counters'],'sourceUnchanged':True}),flush=True)
if __name__=='__main__':main(sys.argv[1])
