import importlib.util,json,subprocess,sys,tempfile,unittest
from pathlib import Path
TOOL=Path(__file__).resolve().parents[2]/'tools/excel/normalize_stat_university_libeary_avg_fee.py'
spec=importlib.util.spec_from_file_location('school6_normalize',TOOL);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class NormalizerTests(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory();self.path=Path(self.tmp.name)
        self.source=self.path/'source.xlsx';self.source.write_bytes(b'physical-cell-preserved')
        self.out=self.path/'out.xlsx';self.manifest=self.path/'manifest.json'
    def tearDown(self):self.tmp.cleanup()
    def test_byte_copy_and_manifest(self):
        m.normalize(self.source,self.out,self.manifest)
        self.assertTrue(self.out.exists())
        self.assertEqual(self.out.read_bytes(),self.source.read_bytes())
        data=json.loads(self.manifest.read_text());self.assertEqual(data['sourcePath'],str(self.source))
        self.assertEqual(data['sourceSha256'],data['outputSha256'])
    def refusal(self):
        with self.assertRaises((FileExistsError,ValueError)):m.normalize(self.source,self.out,self.manifest)
        self.assertEqual(self.source.read_bytes(),b'physical-cell-preserved')
    def test_existing_output(self):self.out.write_bytes(b'keep');self.refusal()
    def test_existing_manifest(self):self.manifest.write_bytes(b'keep');self.refusal()
    def test_output_symlink(self):self.out.symlink_to(self.source);self.refusal()
    def test_parent_symlink(self):
        link=self.path/'link';link.symlink_to(self.path,target_is_directory=True)
        with self.assertRaises(ValueError):m.normalize(link/'source.xlsx',self.out,self.manifest)
    def test_cli(self):
        r=subprocess.run([sys.executable,str(TOOL),str(self.source),str(self.out),str(self.manifest)],capture_output=True)
        self.assertEqual(r.returncode,0)
        self.assertTrue(self.out.exists() and self.manifest.exists())
if __name__=='__main__':unittest.main()
