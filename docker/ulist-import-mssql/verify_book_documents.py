"""Independently compare complete DOCX contents with the SQL-verified BookModel. No visual-rendering claim."""
import hashlib
from pathlib import Path
import xml.etree.ElementTree as ET
import zipfile

W='{http://schemas.openxmlformats.org/wordprocessingml/2006/main}'


def verify_documents(plan,directory):
    files=plan['Files'] if isinstance(plan,dict) else plan
    assert {p.name for p in directory.glob('*.docx')}=={f['FileName'] for f in files},'BookDocumentSetMismatch'
    counts=dict(files=len(files),schools=0,tables=0,cells=0,text_characters=0)
    documents=[]
    def canon(text):return text.replace('\r\n','\n').replace('\r','\n')
    def lexical(text):return text.replace('\r','').replace('\n','').replace('\t','')
    def ordinal(n):
        # Independent ordinal expectation for the verified input's fewer-than-100 colleges per school.
        assert 1<=n<100,'BookOracleCollegeRangeExceeded'
        digits='零一二三四五六七八九'
        return digits[n] if n<10 else ('' if n//10==1 else digits[n//10])+'十'+('' if n%10==0 else digits[n%10])
    def cell_text(cell):
        return ''.join((e.text or '') if e.tag==W+'t' else '\n' if e.tag==W+'br' else '\t' if e.tag==W+'tab' else '' for e in cell.iter())
    for file in files:
        expected_text=[];expected_tables=[];expected_alignments=[]
        def table(value):
            rows=[value['Headers']]+[[c['Text'] for c in row] for row in value['Rows']]
            expected_tables.append([[canon(c) for c in row] for row in rows])
            expected_alignments.append([['center']*len(value['Headers'])]+[[('left' if c['Alignment']=='Left' else 'center') for c in row] for row in value['Rows']])
            for row in rows:expected_text.extend(row)
        for school in file['Schools']:
            expected_text.extend([str(school['RowId'])+'.'+school['Name'],'網址: ',school['Website'],'創校/改制年月：',school['HistoryDates']])
            for campus in school['Campuses']:expected_text.extend(['校區: ',campus['Name'],'地址:',campus['Address'],'電話:',campus['Phone'],'傳真:',campus['Fax']])
            expected_text.extend(['學校簡史:',school['Comment'],'一、校長及一級行政單位主管']);table(school['Administrators'])
            expected_text.append('二、學術單位及主管')
            for i,college in enumerate(school['Colleges']):expected_text.append('('+ordinal(i+1)+')'+college['Name']);table(college['Managers'])
            if school['OtherUnits']['Rows']:expected_text.append('三、其他學術單位及各類中心');table(school['OtherUnits'])
        path=directory/file['FileName']
        with zipfile.ZipFile(path) as archive:
            xml=ET.fromstring(archive.read('word/document.xml'));body=xml.find(W+'body')
            actual_text=''.join(t.text or '' for t in body.iter(W+'t'))
            assert lexical(actual_text)==lexical(''.join(expected_text)),'BookDocumentTextMismatch:'+file['FileName']
            actual_tables=[[[canon(cell_text(cell)) for cell in row.findall(W+'tc')] for row in table.findall(W+'tr')] for table in body.findall(W+'tbl')]
            assert actual_tables==expected_tables,'BookDocumentTableMismatch:'+file['FileName']
            alignments=[[[cell.find(W+'p/'+W+'pPr/'+W+'jc').get(W+'val') for cell in row.findall(W+'tc')] for row in table.findall(W+'tr')] for table in body.findall(W+'tbl')]
            assert alignments==expected_alignments,'BookDocumentAlignmentMismatch'
            assert len(list(body.iter(W+'sectPr')))==len(file['Schools']),'BookSchoolSectionsMismatch'
            assert len([b for b in body.iter(W+'br') if b.get(W+'type')=='page'])==len(file['Schools']),'BookSchoolBreaksMismatch'
            assert len(list(body.iter(W+'tblHeader')))==len(expected_tables),'BookRepeatingHeadersMismatch'
            assert len(list(body.iter(W+'cantSplit')))==sum(len(t) for t in expected_tables),'BookRowSplitSettingsMismatch'
            assert all(p.get(W+'w')=='11907' and p.get(W+'h')=='16839' for p in body.iter(W+'pgSz')),'BookPaperMismatch'
            styles=ET.fromstring(archive.read('word/styles.xml'))
            font=styles.find(W+'docDefaults/'+W+'rPrDefault/'+W+'rPr/'+W+'rFonts')
            assert all(font.get(W+name)=='PMingLiU' for name in ('ascii','eastAsia','hAnsi')),'BookFontDeclarationMismatch'
        cells=sum(len(row) for table in expected_tables for row in table)
        counts['schools']+=len(file['Schools']);counts['tables']+=len(expected_tables);counts['cells']+=cells;counts['text_characters']+=len(lexical(actual_text))
        documents.append(dict(file=file['FileName'],sha256=hashlib.sha256(path.read_bytes()).hexdigest(),tables=len(expected_tables),cells=cells))
    return dict(status='DocxContentVerified',**counts,ordered_text_and_cells_equal=True,alignment_and_section_settings_verified=True,
                font_declared='PMingLiU',font_rendering_verified=False,documents=documents)
