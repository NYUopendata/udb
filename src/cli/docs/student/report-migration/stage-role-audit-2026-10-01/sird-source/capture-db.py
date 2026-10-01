"""Read-only complete SIRD target/schema/SEQ export; no importer or mutation capability."""
import argparse,json,os,re,subprocess
from pathlib import Path

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--database',required=True)
    parser.add_argument('--table',choices=['SIRD_PARTICIPATION_STATISTICS','SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION','SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO'],required=True)
    parser.add_argument('--output',type=Path,required=True)
    parser.add_argument('--phase',required=True)
    args=parser.parse_args()
    assert re.fullmatch(r'[A-Za-z0-9_]+',args.database)
    assert re.fullmatch(r'[a-z0-9-]+',args.phase)
    assert os.environ.get('SQLCMDPASSWORD')
    args.output.mkdir(parents=True,exist_ok=True)
    def capture(sql,name):
        result=subprocess.run(['sqlcmd','-S','127.0.0.1,14336','-U','sa','-C','-b','-d',args.database,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],capture_output=True,text=True)
        assert result.returncode==0,result.stderr
        text=''.join(result.stdout.splitlines()).strip()
        json.loads(text)
        (args.output/(args.phase+'-'+name+'.json')).write_text(text+'\n')
    capture(f'SELECT * FROM {args.table} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES','db')
    capture(f"SELECT (SELECT COUNT_BIG(*) FROM {args.table}) AS rows,(SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT') AS sequence FOR JSON PATH,WITHOUT_ARRAY_WRAPPER",'metadata')
    capture(f"SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('{args.table}') ORDER BY c.column_id FOR JSON PATH",'db-schema')
    print(args.database,args.phase,'readonly export PASS')

if __name__=='__main__':
    main()
