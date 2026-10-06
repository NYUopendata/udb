from pathlib import Path
import shutil,subprocess,json,hashlib
r=Path.cwd();b=r/'src/cli/.local/school13-normalization';d=b/'harness-correction';d.mkdir();runtime=Path('src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs');test=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdDirectorAndSupervisorListNormalizedTests.cs');sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();s=test.read_text();needle='q.GetUniversityKey("1195").Returns("U");';assert s.count(needle)==1;shutil.copy2(runtime,d/'final-Stages.cs');shutil.copy2(test,d/'corrected-tests.cs');runtime.write_bytes((b/'red/source-snapshot'/runtime).read_bytes())
commands=[]
try:
 for label,args in [('build',['dotnet','build','src/cli/tests/IPWeb.AccountingImport.FunctionalTests','--no-restore']),('discovery',['dotnet','test','src/cli/tests/IPWeb.AccountingImport.FunctionalTests','--no-build','--list-tests','--filter','FullyQualifiedName~Filtered_source_still_requires_current_university_before_dates_and_year']),('red',['dotnet','test','src/cli/tests/IPWeb.AccountingImport.FunctionalTests','--no-build','--filter','FullyQualifiedName~Filtered_source_still_requires_current_university_before_dates_and_year','--logger','trx;LogFileName=corrected-red.trx','--results-directory',str(d)])]:
  with (d/(label+'.log')).open('w') as log:p=subprocess.run(args,cwd=r,stdout=log,stderr=subprocess.STDOUT)
  commands.append({'argv':args,'cwd':str(r),'exit':p.returncode})
finally:runtime.write_bytes((d/'final-Stages.cs').read_bytes())
assert [x['exit'] for x in commands]==[0,0,1]
j={'classification':'harness_correction_replaces_NSubstitute_default_empty_string_with_explicit_null_preserving_legacy_business','commands':commands,'restoredRuntimeSha256':sha(runtime),'sourceSnapshot':str((b/'red/source-snapshot'/runtime).relative_to(r)),'files':{str(p.relative_to(r)):sha(p) for p in d.iterdir() if p.is_file()}};(d/'receipt.json').write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n')
