import contextlib
import io
import json
import sys
import tempfile
import unittest
from pathlib import Path


TOOLS_PATH = Path(__file__).resolve().parents[2] / "tools"
if str(TOOLS_PATH) not in sys.path:
    sys.path.insert(0, str(TOOLS_PATH))

from student_normalization import main as normalization_main
from accounting_normalization import _openxml as normalization_openxml
from accounting_normalization import _text as normalization_text


class NormalizeStudentExcelTests(unittest.TestCase):
    def test_gwt_stat_student_sheet_is_flattened_from_raw_multirow_header_block(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學1-1", self.stat_student_rows())
            self.write_config(config, [self.stat_student_mapping()])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertEqual("ipweb.student.normalization-batch-result.v1", batch["schema"])
            self.assertTrue(batch["success"])
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學1-1")

            self.assertEqual("student-stat-student-statistics", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertEqual("ipweb.student.normalized-sheet.v1", manifest["schema"])
            self.assertEqual("ipweb.student.normalization-validation.v1", report["schema"])
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.stat_student_headers(), manifest["headers"])
            self.assertIn("計", manifest["headers"])
            self.assertEqual(self.stat_student_headers(), matrix[0])
            self.assertEqual(["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"], matrix[1])
            self.assertEqual(["114", "公立", "一般", "國立政治大學", "教育學系", "D", "D", "103", "47", "56", "0001", "01111001"], matrix[2])

    def test_gwt_student_internship_institution_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學20、學21.學生實習(高教)(1141215).xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學21", self.student_internship_institution_rows())
            self.write_config(config, [self.student_internship_institution_mapping()])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertEqual("ipweb.student.normalization-batch-result.v1", batch["schema"])
            self.assertTrue(batch["success"])
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學21")

            self.assertEqual("student-internship-institution-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.student_internship_institution_headers(), manifest["headers"])
            self.assertEqual(self.student_internship_institution_headers(), matrix[0])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "教育業", "4", "0", "4", "0", "0", "0", "0", "0", "4"], matrix[1])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "公共行政及國防、強制性社會安全", "3", "0", "9", "0", "0", "0", "0", "0", "9"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_hedb_sheet_is_flattened_from_title_header_block(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)【學17】兼任助理-4.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學17", self.moe_part_time_student_assistant_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學17")

            self.assertEqual("student-moe-part-time-student-assistant-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2], manifest["sourceHeaderRows"])
            self.assertEqual(3, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.moe_part_time_student_assistant_headers(), manifest["headers"])
            self.assertEqual(self.moe_part_time_student_assistant_headers(), matrix[0])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "15", "27"], matrix[1])
            self.assertEqual(["113", "公立", "一般大學", "0002", "國立清華大學", "30", "44"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_tvedb_sheet_stops_before_footer(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學17", self.moe_part_time_student_assistant_tvedb_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學17")

            self.assertEqual("student-moe-part-time-student-assistant-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2], manifest["sourceHeaderRows"])
            self.assertEqual(3, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.moe_part_time_student_assistant_headers(), matrix[0])
            self.assertEqual(["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "9", "12"], matrix[1])
            self.assertEqual(["113", "私立", "技專校院", "1058", "朝陽科技大學", "5", "8"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_implementation_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)【學18、學19】兼任助理-3.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學18", self.moe_part_time_student_assistant_implementation_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_implementation_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學18")

            self.assertEqual("student-moe-part-time-student-assistant-implementation-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4], manifest["sourceHeaderRows"])
            self.assertEqual(5, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.moe_part_time_student_assistant_implementation_headers(), manifest["headers"])
            self.assertEqual(self.moe_part_time_student_assistant_implementation_headers(), matrix[0])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "NULL", "NULL", "NULL", "4227", "9592", "42", "4272", "11673", "51", "NULL", "NULL", "NULL", "341", "7613", "18"], matrix[1])
            self.assertEqual(["", "公立", "一般大學", "0002", "國立清華大學", "NULL", "NULL", "NULL", "1327", "15483", "82", "NULL", "NULL", "NULL", "NULL", "NULL", "NULL", "26", "6000", "15"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_implementation_tvedb_sheet_stops_before_footer_and_keeps_total_row(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學18", self.moe_part_time_student_assistant_implementation_tvedb_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_implementation_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學18")

            self.assertEqual("student-moe-part-time-student-assistant-implementation-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4], manifest["sourceHeaderRows"])
            self.assertEqual(5, manifest["sourceDataStartRow"])
            self.assertEqual(3, manifest["dataRowCount"])
            self.assertEqual(self.moe_part_time_student_assistant_implementation_headers(), matrix[0])
            self.assertEqual(["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "", "", "", "", "", "", "", "", "", "63", "3000", "0"], matrix[1])
            self.assertEqual(["113", "公立", "技專校院", "0023", "國立雲林科技大學", "", "", "", "1260", "4401", "24", "", "", "", "99", "6000", "0", "20", "6000", "30"], matrix[2])
            self.assertEqual(["113"], matrix[3])

    def test_gwt_student_internship_situation_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學20、學21.學生實習(高教)(1141215).xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學20", self.student_internship_situation_rows())
            self.write_config(config, [self.student_internship_situation_mapping()])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertEqual("ipweb.student.normalization-batch-result.v1", batch["schema"])
            self.assertTrue(batch["success"])
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學20")

            self.assertEqual("student-internship-situation-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4], manifest["sourceHeaderRows"])
            self.assertEqual(5, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.student_internship_situation_headers(), manifest["headers"])
            self.assertEqual(self.student_internship_situation_headers(), matrix[0])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"], matrix[1])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "1", "0", "120", "0", "0", "0", "0", "0", "0", "2", "3", "456.5", "4", "5", "789"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_avg_salary_hedb_sheet_is_flattened_and_skips_blank_spacers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)【學18、學19】兼任助理-3.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學19", self.moe_part_time_student_assistant_avg_salary_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_avg_salary_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學19")

            self.assertEqual("student-moe-part-time-student-assistant-avg-salary-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(["skipBlankSpacerRows"], manifest["appliedDataRowTransforms"])
            self.assertEqual(self.moe_part_time_student_assistant_avg_salary_headers(), matrix[0])
            self.assertEqual(["113", "公立", "一般大學", "0001", "國立政治大學", "1個月", "906", "449", "109", "117", "101", "144", "417", "272", "122", "146", "127", "118"], matrix[1])
            self.assertEqual(["", "私立", "一般大學", "0002", "世新大學", "12個月", "NULL", "12", "15", "52", "5", "28", "2", "12", "17", "34", "12", "37"], matrix[2])

    def test_gwt_moe_part_time_student_assistant_avg_salary_tvedb_sheet_skips_blank_spacers_before_footer(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學19", self.moe_part_time_student_assistant_avg_salary_tvedb_rows())
            self.write_config(config, [self.moe_part_time_student_assistant_avg_salary_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學19")

            self.assertEqual("student-moe-part-time-student-assistant-avg-salary-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(["skipBlankSpacerRows"], manifest["appliedDataRowTransforms"])
            self.assertEqual(self.moe_part_time_student_assistant_avg_salary_headers(), matrix[0])
            self.assertEqual(["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "1 個月", "17", "104", "47", "75", "41", "6", "245", "88", "47", "24", "30", "4"], matrix[1])
            self.assertEqual(["113", "公立", "技專校院", "0023", "國立雲林科技大學", "12 個月", "16", "133", "70", "75", "23", "3", "10", "27", "76", "10", "15", "6"], matrix[2])

    def test_gwt_sird_participation_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學19", self.sird_participation_hedb_rows())
            self.write_config(config, [self.sird_participation_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學19")

            self.assertEqual("student-sird-participation-statistics-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_participation_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_participation_hedb_headers(), matrix[0])
            self.assertEqual(["113", "0001", "國立政治大學", "RD1", "博士班", "INSTUDY", "6", "80", "42", "0"], matrix[1])
            self.assertEqual(["113", "0001", "國立政治大學", "RM1", "碩士班", "GRADUATE", "54", "21", "16", "11"], matrix[2])

    def test_gwt_sird_participation_tvedb_sheet_canonicalizes_flat_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學15", self.sird_participation_tvedb_rows())
            self.write_config(config, [self.sird_participation_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學15")

            self.assertEqual("student-sird-participation-statistics-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_participation_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_participation_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "四技(日)", "在學學生", "71", "2", "3", "4"], matrix[1])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "博士班", "當學年度畢業生", "21", "46", "32", "34"], matrix[2])

    def test_gwt_sird_college_grand_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學20-2(含停辦)", self.sird_college_grand_hedb_rows())
            self.write_config(config, [self.sird_college_grand_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學20-2(含停辦)")

            self.assertEqual("student-sird-college-grand-people-statistics-and-degree-info-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4, 5], manifest["sourceHeaderRows"])
            self.assertEqual(6, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_college_grand_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_college_grand_hedb_headers(), matrix[0])
            self.assertEqual(["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "68", "20", "48", "", "一般系所"], matrix[1])
            self.assertEqual(["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RD1", "博士班", "", "文學博士", "Doctor of Philosophy", "Ph.D.", "5", "2", "3", "", "一般系所"], matrix[2])

    def test_gwt_sird_college_grand_tvedb_sheet_canonicalizes_flat_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學2-3(大漢也要匯)", self.sird_college_grand_tvedb_rows())
            self.write_config(config, [self.sird_college_grand_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學2-3(大漢也要匯)")

            self.assertEqual("student-sird-college-grand-people-statistics-and-degree-info-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_college_grand_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_college_grand_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "", "理學博士學位", "Doctor of Philosophy", "Ph. D.", "3", "2", "1"], matrix[1])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "碩士在職專班", "(空白)", "理學碩士學位", "Master of Science", "M. S.", "10", "3", "7"], matrix[2])

    def test_gwt_sird_graudated_thesis_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學20-3", self.sird_graudated_thesis_hedb_rows())
            self.write_config(config, [self.sird_graudated_thesis_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學20-3")

            self.assertEqual("student-sird-graudated-master-and-doctorate-thesis-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4], manifest["sourceHeaderRows"])
            self.assertEqual(5, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_graudated_thesis_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_graudated_thesis_hedb_headers(), matrix[0])
            self.assertEqual(["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RD1", "博士班", "", "9", "6", "0", "3", "", "9", "0", "0", "", "45", "0", "0", "", "一般系所"], matrix[1])
            self.assertEqual(["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "文化組", "16", "16", "0", "0", "1", "16", "0", "0", "0", "48", "0", "0", "0", "一般系所"], matrix[2])

    def test_gwt_sird_graudated_thesis_tvedb_sheet_canonicalizes_flat_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學2-4", self.sird_graudated_thesis_tvedb_rows())
            self.write_config(config, [self.sird_graudated_thesis_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學2-4")

            self.assertEqual("student-sird-graudated-master-and-doctorate-thesis-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_graudated_thesis_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_graudated_thesis_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "3", "3", "0", "0", "100%", "2", "1", "0", "33.33%", "15", "0", "0", "0%"], matrix[1])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "工程學院", "07111026", "化學工程系碩士班", "碩士班", "134", "120", "10", "4", "97.01%", "100", "20", "14", "25.37%", "409", "16", "3", "0.7%"], matrix[2])

    def test_gwt_sird_continuing_education_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學8(上下)", self.sird_continuing_education_hedb_rows())
            self.write_config(config, [self.sird_continuing_education_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學8(上下)")

            self.assertEqual("student-sird-continuing-education-and-exchange-students-statistics-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4], manifest["sourceHeaderRows"])
            self.assertEqual(5, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_continuing_education_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_continuing_education_hedb_headers(), matrix[0])
            self.assertEqual(["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "003", "1", "0", "一般系所"], matrix[1])
            self.assertEqual(["113", "2", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "392", "日本", "九州大學", "KYUSHU UNIVERSITY", "001", "0", "2", "研究學院"], matrix[2])

    def test_gwt_sird_continuing_education_tvedb_sheet_canonicalizes_alias_headers_and_synthetic_blanks(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學5", self.sird_continuing_education_tvedb_rows())
            self.write_config(config, [self.sird_continuing_education_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學5")

            self.assertEqual("student-sird-continuing-education-and-exchange-students-statistics-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_continuing_education_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_continuing_education_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "就讀一學期(含)以上未滿一學年(修讀學分者)", "0", "1"], matrix[1])
            self.assertEqual(["113", "下", "1058", "朝陽科技大學", "管理學院", "12111001", "企業管理系", "碩士班", "554", "紐西蘭", "奧克蘭大學", "University of Auckland", "個人身份選讀生", "3", "4"], matrix[2])

    def test_gwt_sird_joint_dual_hedb_sheet_flattens_three_row_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學6(上下)", self.sird_joint_dual_hedb_rows())
            self.write_config(config, [self.sird_joint_dual_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學6(上下)")

            self.assertEqual("student-sird-joint-dual-degree-students-statistics-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4, 5], manifest["sourceHeaderRows"])
            self.assertEqual(6, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_joint_dual_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_joint_dual_hedb_headers(), matrix[0])
            self.assertEqual(["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "1", "2", "3", "4", "5", "6", "7", "8", "一般系所"], matrix[1])
            self.assertEqual(["113", "2", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "392", "日本", "九州大學", "KYUSHU UNIVERSITY", "2", "0", "1", "2", "3", "4", "5", "6", "7", "研究學院"], matrix[2])

    def test_gwt_sird_joint_dual_tvedb_sheet_canonicalizes_alias_headers_and_trailing_blanks(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學9、10", self.sird_joint_dual_tvedb_rows())
            self.write_config(config, [self.sird_joint_dual_mapping("tvedb")])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學9、10")

            self.assertEqual("student-sird-joint-dual-degree-students-statistics-tvedb", item["id"])
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_joint_dual_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_joint_dual_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "日本", "013", "九州大學", "Kyushu University", "學士及碩士", "1", "2", "3", "4", "5", "6", "7", "8"], matrix[1])
            self.assertEqual(["113", "下", "1058", "朝陽科技大學", "管理學院", "12111001", "企業管理系", "碩士班", "紐西蘭", "554", "奧克蘭大學", "University of Auckland", "碩士", "9", "10", "11", "12", "13", "14", "15", "16"], matrix[2])

    def test_gwt_sird_international_university_cooperation_hedb_sheet_is_flattened_from_title_and_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "研8", self.sird_international_university_cooperation_hedb_rows())
            self.write_config(config, [self.sird_international_university_cooperation_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "研8")

            self.assertEqual("student-sird-international-university-cooperation-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_international_university_cooperation_headers(), manifest["headers"])
            self.assertEqual(self.sird_international_university_cooperation_headers(), matrix[0])
            self.assertEqual(["113", "0001", "國立政治大學", "101", "澳大利亞", "11", "2", "0", "0"], matrix[1])
            self.assertEqual(["113", "0001", "國立政治大學", "12", "以色列", "2", "0", "1", "80000"], matrix[2])

    def test_gwt_sird_international_university_cooperation_tvedb_sheet_canonicalizes_flat_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學11", self.sird_international_university_cooperation_tvedb_rows())
            self.write_config(config, [self.sird_international_university_cooperation_mapping("tvedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學11")

            self.assertEqual("student-sird-international-university-cooperation-tvedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_international_university_cooperation_headers(), manifest["headers"])
            self.assertEqual(self.sird_international_university_cooperation_headers(), matrix[0])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "008", "印度共和國", "2", "0", "2", "2940000.000"], matrix[1])
            self.assertEqual(["113", "0022", "國立臺灣科技大學", "009", "印度尼西亞共和國", "7", "6", "17", "12503226.000"], matrix[2])

    def test_gwt_sird_study_situation_hedb_sheet_is_flattened_from_title_header_block(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學9(上下)", self.sird_study_situation_hedb_rows())
            self.write_config(config, [self.sird_study_situation_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學9(上下)")

            self.assertEqual("student-sird-study-situation-statistics-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_study_situation_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_study_situation_hedb_headers(), matrix[0])
            self.assertEqual(["113", "1", "0001", "國立政治大學", "02322008", "中國文學系", "RB1", "學士班", "Male", "11", "2", "3", "4", "一般系所"], matrix[1])
            self.assertEqual(["113", "2", "0001", "國立政治大學", "", "教育學系", "RM1", "碩士班", "Female", "0", "1", "0", "2", "研究學院"], matrix[2])

    def test_gwt_sird_study_situation_tvedb_sheet_adds_synthetic_optional_columns(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學6、7、8", self.sird_study_situation_tvedb_rows())
            self.write_config(config, [self.sird_study_situation_mapping("tvedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學6、7、8")

            self.assertEqual("student-sird-study-situation-statistics-tvedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_study_situation_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_study_situation_tvedb_headers(), matrix[0])
            self.assertEqual(["113", "上", "0022", "國立臺灣科技大學", "02311003", "應用外語系", "四技(日)", "男", "1", "2", "3", "4"], matrix[1])
            self.assertEqual(["113", "下", "0022", "國立臺灣科技大學", "", "資訊工程系", "四技進修部", "女", "0", "0", "1"], matrix[2])

    def test_gwt_sird_delay_graduation_hedb_sheet_is_flattened_from_grouped_headers(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "114【校庫】學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學26", self.sird_delay_graduation_hedb_rows())
            self.write_config(config, [self.sird_delay_graduation_mapping("hedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學26")

            self.assertEqual("student-sird-delay-graduation-statistics-hedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("高教司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1, 2, 3, 4, 5], manifest["sourceHeaderRows"])
            self.assertEqual(6, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_delay_graduation_hedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_delay_graduation_hedb_headers(), matrix[0])
            self.assertEqual(["113", "上", "0001", "國立臺灣大學", "理學院", "02322008", "數學系", "RB1", "學士班", "男", "Y", "2", "3", "0", "1", "0", "0", "0", "0", "0", "0", "2", "0", "一般"], matrix[1])
            self.assertEqual(["113", "下", "0001", "國立臺灣大學", "", "外文系", "RM1", "碩士班", "女", "N", "4", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "一般"], matrix[2])

    def test_gwt_sird_delay_graduation_tvedb_sheet_canonicalizes_flat_headers_and_adds_synthetic_columns(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "學生類.xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學4", self.sird_delay_graduation_tvedb_rows())
            self.write_config(config, [self.sird_delay_graduation_mapping("tvedb")])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學4")

            self.assertEqual("student-sird-delay-graduation-statistics-tvedb", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertIn("技職司-學生類", Path(item["outputPath"]).name)
            self.assertEqual([1], manifest["sourceHeaderRows"])
            self.assertEqual(2, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.sird_delay_graduation_tvedb_headers(), manifest["headers"])
            self.assertEqual(self.sird_delay_graduation_tvedb_headers(), matrix[0])
            self.assertEqual(["114", "上", "0022", "國立臺灣科技大學", "人文社會學院", "", "應用外語系", "二技(日)", "女", "非原住民族學生", "1", "1", "1", "0", "0", "0", "0", "0", "0", "0", "0", "0"], matrix[1])
            self.assertEqual(["114", "下", "0022", "國立臺灣科技大學", "", "資訊工程系", "四技進修部", "男", "原住民族學生", "2", "1", "0", "0", "0", "0", "0", "0", "0", "0", "1"], matrix[2])

    def test_gwt_repo_config_tvedb_avg_salary_filename_matches_only_tvedb_mapping(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"
            out_dir = temp / "artifacts"
            repo_config = Path(__file__).resolve().parents[2] / "config" / "student-normalization.headers.json"
            config = temp / "student-headers.json"
            mappings = json.loads(repo_config.read_text(encoding="utf-8"))["mappings"]
            self.write_config(
                config,
                [
                    item
                    for item in mappings
                    if item["id"] in
                    {
                        "student-moe-part-time-student-assistant-avg-salary-hedb",
                        "student-moe-part-time-student-assistant-avg-salary-tvedb",
                    }
                ],
            )
            normalization_openxml.write_single_sheet_xlsx(source, "學19", self.moe_part_time_student_assistant_avg_salary_tvedb_rows())

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertTrue(batch["success"])
            self.assertEqual(["student-moe-part-time-student-assistant-avg-salary-tvedb"], [item["id"] for item in batch["succeeded"]])

    def run_main(self, *args):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            exit_code = normalization_main(list(args))
        return exit_code, stdout.getvalue().strip(), stderr.getvalue().strip()

    @staticmethod
    def read_output_matrix(path, sheet_name):
        output = Path(path)
        return normalization_openxml.read_sheet_matrix(output, normalization_openxml.read_workbook(output)[sheet_name])

    @staticmethod
    def write_config(path, mappings):
        path.write_text(
            json.dumps({"schema": "ipweb.student.normalization-config.v1", "mappings": mappings}, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )

    @staticmethod
    def stat_student_mapping():
        return {
            "id": "student-stat-student-statistics",
            "fileNamePattern": ".*TO平台PART3.*\\.xlsx$",
            "sheetName": "學1-1",
            "target": {
                "titleZh": "正式學籍在學學生人數-以「系(所)」統計",
                "legacyForm": "FrmStatStudentStatistics.cs",
                "table": "STAT_STUDENT_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "統計處-學生類",
                "reportName": "學1-1-正式學籍在學學生人數-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.stat_student_source_headers(),
            "headers": NormalizeStudentExcelTests.stat_student_headers(),
            "stopBefore": ["註", "備註", "資料來源"],
        }

    @staticmethod
    def stat_student_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日夜別",
            "等級別",
            "計",
            "男",
            "女",
            "學校代碼",
            "科系代碼",
        ]

    @staticmethod
    def stat_student_source_headers():
        title = "大專校院(含附設進修學校學制，不含附設空中進修學校)及宗教研修學院學生數"
        unit = "單位：人"
        return [
            [title] * 12,
            [unit] * 12,
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "計",
                "男",
                "女",
                "學校代號",
                "科系代號",
            ],
        ]

    @classmethod
    def stat_student_rows(cls):
        return [
            *cls.stat_student_source_headers(),
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "D", "103", "47", "56", "0001", "01111001"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def student_internship_institution_mapping():
        return {
            "id": "student-internship-institution-hedb",
            "fileNamePattern": ".*學生實習\\(高教\\).*\\.xlsx$",
            "sheetName": "學21",
            "target": {
                "titleZh": "學生實習機構及權益保障",
                "legacyForm": "FrmStudentInternshipInstitution.cs",
                "table": "SIRD_STUDENT_INTERNSHIP_INSTITUTION",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類",
                "reportName": "學21-學生實習機構及權益保障",
            },
            "sourceHeaders": NormalizeStudentExcelTests.student_internship_institution_source_headers(),
            "headers": NormalizeStudentExcelTests.student_internship_institution_headers(),
            "stopBefore": ["註", "備註", "資料來源"],
        }

    @staticmethod
    def moe_part_time_student_assistant_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-moe-part-time-student-assistant-{source}",
            "fileNamePattern": ".*【學17】兼任助理.*\\.xlsx$" if is_hedb else ".*學17、學18、學19\\.兼任助理.*\\.xlsx$",
            "sheetName": "學17",
            "target": {
                "titleZh": "獎助生及勞僱型學生兼任助理人數-以「校」統計",
                "legacyForm": "FrmMoePartTimeStudentAssistant.cs",
                "table": "MOE_PART_TIME_STUDENT_ASSISTANT",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學17-獎助生及勞僱型學生兼任助理人數-校統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.moe_part_time_student_assistant_source_headers(),
            "headers": NormalizeStudentExcelTests.moe_part_time_student_assistant_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def moe_part_time_student_assistant_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "獎助生人數",
            "勞僱型學生兼任助理人數",
        ]

    @staticmethod
    def moe_part_time_student_assistant_source_headers():
        return [
            ["學17.獎助生及勞僱型學生兼任助理人數-以「校」統計"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "獎助生人數(含研究獎助生、附服務負擔助學生)",
                "勞僱型學生兼任助理人數(含研究助理、教學助理、工讀生)",
            ],
        ]

    @classmethod
    def moe_part_time_student_assistant_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_source_headers(),
            ["113", "公立", "一般大學", "0001", "國立政治大學", "15", "27"],
            ["113", "公立", "一般大學", "0002", "國立清華大學", "30", "44"],
            [],
            ["統計說明", "測試說明"],
        ]

    @classmethod
    def moe_part_time_student_assistant_tvedb_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_source_headers(),
            ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "9", "12"],
            ["113", "私立", "技專校院", "1058", "朝陽科技大學", "5", "8"],
            [],
            ["統計說明", "測試說明"],
        ]

    @staticmethod
    def moe_part_time_student_assistant_implementation_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-moe-part-time-student-assistant-implementation-{source}",
            "fileNamePattern": ".*【學18、學19】兼任助理.*\\.xlsx$" if is_hedb else ".*學17、學18、學19\\.兼任助理.*\\.xlsx$",
            "sheetName": "學18",
            "target": {
                "titleZh": "學校執行工讀及生活助學金情形-以「校」統計",
                "legacyForm": "FrmMoePartTimeStudentAssistantImplementation.cs",
                "table": "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學18-學校執行工讀及生活助學金情形-校統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.moe_part_time_student_assistant_implementation_source_headers(),
            "headers": NormalizeStudentExcelTests.moe_part_time_student_assistant_implementation_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def moe_part_time_student_assistant_implementation_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "工讀助學金純助學型人數",
            "工讀助學金純助學型金額",
            "工讀助學金純助學型時數",
            "工讀助學金勞僱型人數",
            "工讀助學金勞僱型金額",
            "工讀助學金勞僱型時數",
            "工讀助學金附服務負擔型人數",
            "工讀助學金附服務負擔型金額",
            "工讀助學金附服務負擔型時數",
            "生活助學金純助學型人數",
            "生活助學金純助學型金額",
            "生活助學金純助學型時數",
            "生活助學金附服務負擔型人數",
            "生活助學金附服務負擔型金額",
            "生活助學金附服務負擔型時數",
        ]

    @staticmethod
    def moe_part_time_student_assistant_implementation_source_headers():
        return [
            ["學18.學校執行工讀及生活助學金情形-以「校」統計"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "工讀助學金",
                "生活助學金",
                "生活助學金",
                "生活助學金",
                "生活助學金",
                "生活助學金",
                "生活助學金",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "純助學型",
                "純助學型",
                "純助學型",
                "勞僱型",
                "勞僱型",
                "勞僱型",
                "附服務負擔型",
                "附服務負擔型",
                "附服務負擔型",
                "純助學型",
                "純助學型",
                "純助學型",
                "附服務負擔型",
                "附服務負擔型",
                "附服務負擔型",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "人數",
                "金額",
                "時數",
                "人數",
                "金額",
                "時數",
                "人數",
                "金額",
                "時數",
                "人數",
                "金額",
                "時數",
                "人數",
                "金額",
                "時數",
            ],
        ]

    @classmethod
    def moe_part_time_student_assistant_implementation_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_implementation_source_headers(),
            ["113", "公立", "一般大學", "0001", "國立政治大學", "NULL", "NULL", "NULL", "4227", "9592", "42", "4272", "11673", "51", "NULL", "NULL", "NULL", "341", "7613", "18"],
            ["", "公立", "一般大學", "0002", "國立清華大學", "NULL", "NULL", "NULL", "1327", "15483", "82", "NULL", "NULL", "NULL", "NULL", "NULL", "NULL", "26", "6000", "15"],
            [],
            ["統計說明", "測試說明"],
        ]

    @classmethod
    def moe_part_time_student_assistant_implementation_tvedb_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_implementation_source_headers(),
            ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "", "", "", "", "", "", "", "", "", "63", "3000", "0", "", "", ""],
            ["113", "公立", "技專校院", "0023", "國立雲林科技大學", "", "", "", "1260", "4401", "24", "", "", "", "99", "6000", "0", "20", "6000", "30"],
            ["113", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", ""],
            [],
            ["統計說明", "測試說明"],
        ]

    @staticmethod
    def moe_part_time_student_assistant_avg_salary_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-moe-part-time-student-assistant-avg-salary-{source}",
            "fileNamePattern": ".*【學18、學19】兼任助理.*\\.xlsx$" if is_hedb else ".*學17、學18、學19\\.兼任助理.*\\.xlsx$",
            "sheetName": "學19",
            "target": {
                "titleZh": "兼任助理平均每月支給金額人數統計表-以「校」統計",
                "legacyForm": "FrmMoePartTimeStudentAssistantAvgSalary.cs",
                "table": "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學19-兼任助理平均每月支給金額人數-校統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.moe_part_time_student_assistant_avg_salary_source_headers(),
            "headers": NormalizeStudentExcelTests.moe_part_time_student_assistant_avg_salary_headers(),
            "dataRowPolicy": {
                "allowedTransforms": ["skipBlankSpacerRows"],
            },
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def moe_part_time_student_assistant_avg_salary_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "工作月數",
            "獎助生月支領金額人數月領3,000元以下",
            "獎助生月支領金額人數月領3,001~6,000元以下",
            "獎助生月支領金額人數月領6,001~9,000元以下",
            "獎助生月支領金額人數月領9,001~基本工資一半以下",
            "獎助生月支領金額人數月領基本工資一半以上~未達基本工資以下",
            "獎助生月支領金額人數月領基本工資以上",
            "勞僱型學生兼任助理月支領金額人數月領3,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領3,001~6,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領6,001~9,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領9,001~基本工資一半以下",
            "勞僱型學生兼任助理月支領金額人數月領基本工資一半以上~未達基本工資以下",
            "勞僱型學生兼任助理月支領金額人數月領基本工資以上",
        ]

    @staticmethod
    def moe_part_time_student_assistant_avg_salary_source_headers():
        return [
            ["學19.兼任助理平均每月支給金額人數統計表-以「校」統計"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "工作月數",
                "獎助生月支領金額人數",
                "獎助生月支領金額人數",
                "獎助生月支領金額人數",
                "獎助生月支領金額人數",
                "獎助生月支領金額人數",
                "獎助生月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
                "勞僱型學生兼任助理月支領金額人數",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校統計處代碼",
                "學校名稱",
                "工作月數",
                "月領3,000元以下",
                "月領3,001~6,000元以下",
                "月領6,001~9,000元以下",
                "月領9,001~基本工資一半以下",
                "月領基本工資一半以上~未達基本工資以下",
                "月領基本工資以上",
                "月領3,000元以下",
                "月領3,001~6,000元以下",
                "月領6,001~9,000元以下",
                "月領9,001~基本工資一半以下",
                "月領基本工資一半以上~未達基本工資以下",
                "月領基本工資以上",
            ],
        ]

    @classmethod
    def moe_part_time_student_assistant_avg_salary_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_avg_salary_source_headers(),
            ["113", "公立", "一般大學", "0001", "國立政治大學", "1個月", "906", "449", "109", "117", "101", "144", "417", "272", "122", "146", "127", "118"],
            [],
            ["", "私立", "一般大學", "0002", "世新大學", "12個月", "NULL", "12", "15", "52", "5", "28", "2", "12", "17", "34", "12", "37"],
            ["統計說明", "測試說明"],
        ]

    @classmethod
    def moe_part_time_student_assistant_avg_salary_tvedb_rows(cls):
        return [
            *cls.moe_part_time_student_assistant_avg_salary_source_headers(),
            ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "1 個月", "17", "104", "47", "75", "41", "6", "245", "88", "47", "24", "30", "4"],
            [],
            ["113", "公立", "技專校院", "0023", "國立雲林科技大學", "12 個月", "16", "133", "70", "75", "23", "3", "10", "27", "76", "10", "15", "6"],
            ["統計說明", "測試說明"],
        ]

    @staticmethod
    def sird_participation_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-participation-statistics-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學19" if is_hedb else "學15",
            "target": {
                "titleZh": "在學學生參與競賽、論文出版等成效-以「校、學制」統計",
                "legacyForm": "FrmSirdParticipation.cs",
                "table": "SIRD_PARTICIPATION_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學15-在學學生參與競賽、論文出版等成效-校學制統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_participation_hedb_source_headers() if is_hedb else NormalizeStudentExcelTests.sird_participation_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_participation_hedb_headers() if is_hedb else NormalizeStudentExcelTests.sird_participation_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_participation_hedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學制代碼",
            "學制名稱",
            "學生在學情況",
            "參與競賽獲獎人次",
            "學生論文出版及展演活動-篇數(場數)",
            "學生論文出版及展演活動-人次",
            "在學學生出席國際會議人次",
        ]

    @staticmethod
    def sird_participation_hedb_source_headers():
        return [
            ["學15.在學學生參與競賽、論文出版等成效-以「校、學制」統計(10月)\n因避免資料遺漏，本表蒐集全部學生在學情況資料，但網站只呈現【在學學生】"] * 10,
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學制代碼",
                "學制班別",
                "學生在學情況",
                "參與競賽獲獎人次",
                "學生論文出版及展演活動",
                "學生論文出版及展演活動",
                "在學學生出席國際會議人次",
            ],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學制代碼",
                "學制班別",
                "學生在學情況",
                "參與競賽獲獎人次",
                "篇數\n(場數)",
                "人次",
                "在學學生出席國際會議人次",
            ],
        ]

    @classmethod
    def sird_participation_hedb_rows(cls):
        return [
            *cls.sird_participation_hedb_source_headers(),
            ["113", "0001", "國立政治大學", "RD1", "博士班", "INSTUDY", "6", "80", "42", "0"],
            ["113", "0001", "國立政治大學", "RM1", "碩士班", "GRADUATE", "54", "21", "16", "11"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_participation_tvedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學制名稱",
            "學生在學情況",
            "參與競賽獲獎人次",
            "學生論文出版及展演活動-篇數(場數)",
            "學生論文出版及展演活動-人次",
            "在學學生出席國際會議人次",
        ]

    @staticmethod
    def sird_participation_tvedb_source_headers():
        return [
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學制班別",
                "學生在學情況",
                "參與競賽獲獎人次",
                "學生論文出版及展演活動-篇數(場數)",
                "學生論文出版及展演活動-人次",
                "在學學生出席國際會議人次",
            ]
        ]

    @classmethod
    def sird_participation_tvedb_rows(cls):
        return [
            *cls.sird_participation_tvedb_source_headers(),
            ["113", "0022", "國立臺灣科技大學", "四技(日)", "在學學生", "71", "2", "3", "4"],
            ["113", "0022", "國立臺灣科技大學", "博士班", "當學年度畢業生", "21", "46", "32", "34"],
            [],
            ["統計說明", "測試說明"],
        ]

    @staticmethod
    def sird_college_grand_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-college-grand-people-statistics-and-degree-info-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學20-2(含停辦)" if is_hedb else "學2-3(大漢也要匯)",
            "target": {
                "titleZh": "畢業授予學位之中英文名稱及人數表-以「系(所)」統計",
                "legacyForm": "FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs",
                "table": "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學2-3-畢業授予學位之中英文名稱及人數-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_college_grand_hedb_source_headers() if is_hedb else NormalizeStudentExcelTests.sird_college_grand_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_college_grand_hedb_headers() if is_hedb else NormalizeStudentExcelTests.sird_college_grand_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_college_grand_hedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學院",
            "單位代碼",
            "單位名稱",
            "學制代碼",
            "學制名稱",
            "學籍分組",
            "畢業授予學位中文名稱",
            "畢業授予學位英文名稱全稱",
            "畢業授予學位英文名稱簡稱",
            "畢業總人數小計",
            "畢業總人數男",
            "畢業總人數女",
            "備註",
            "單位類別",
        ]

    @staticmethod
    def sird_college_grand_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            ["學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)"],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "學籍分組",
                "畢業授予學位",
                "畢業授予學位",
                "畢業授予學位",
                "畢業總人數",
                "畢業總人數",
                "畢業總人數",
                "備註",
                "單位類別",
            ],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "學籍分組",
                "中文名稱",
                "英文名稱",
                "英文名稱",
                "畢業總人數",
                "畢業總人數",
                "畢業總人數",
                "備註",
                "單位類別",
            ],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "學籍分組",
                "中文名稱",
                "全稱",
                "簡稱",
                "小計",
                "男",
                "女",
                "備註",
                "單位類別",
            ],
        ]

    @classmethod
    def sird_college_grand_hedb_rows(cls):
        return [
            *cls.sird_college_grand_hedb_source_headers(),
            ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "68", "20", "48", "", "一般系所"],
            ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RD1", "博士班", "", "文學博士", "Doctor of Philosophy", "Ph.D.", "5", "2", "3", "", "一般系所"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_college_grand_tvedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學院",
            "單位代碼",
            "單位名稱",
            "學制名稱",
            "學籍分組",
            "畢業授予學位中文名稱",
            "畢業授予學位英文名稱全稱",
            "畢業授予學位英文名稱簡稱",
            "畢業總人數小計",
            "畢業總人數男",
            "畢業總人數女",
        ]

    @staticmethod
    def sird_college_grand_tvedb_source_headers():
        return [
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制班別",
                "學籍分組",
                "畢業授予學位-中文名稱",
                "畢業授予學位-英文名稱-全稱",
                "畢業授予學位-英文名稱-簡稱",
                "畢業生數-小計",
                "畢業生數-男",
                "畢業生數-女",
                "備註",
            ]
        ]

    @classmethod
    def sird_college_grand_tvedb_rows(cls):
        return [
            *cls.sird_college_grand_tvedb_source_headers(),
            ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "", "理學博士學位", "Doctor of Philosophy", "Ph. D.", "3", "2", "1", ""],
            ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "碩士在職專班", "(空白)", "理學碩士學位", "Master of Science", "M. S.", "10", "3", "7", ""],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_graudated_thesis_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-graudated-master-and-doctorate-thesis-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學20-3" if is_hedb else "學2-4",
            "target": {
                "titleZh": "畢業碩、博士學位論文資料-以「系(所)」統計",
                "legacyForm": "FrmSirdGraudatedMasterAndDoctorateThesis.cs",
                "table": "GRAUDATEDMASTERANDDOCTORATETHESISMASTER",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學2-4-畢業碩博士學位論文資料-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_graudated_thesis_hedb_source_headers() if is_hedb else NormalizeStudentExcelTests.sird_graudated_thesis_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_graudated_thesis_hedb_headers() if is_hedb else NormalizeStudentExcelTests.sird_graudated_thesis_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_graudated_thesis_hedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制代碼",
            "學制名稱",
            "學籍分組",
            "畢業總人數(A)",
            "課程必修或畢業條件(A1)",
            "自主修讀(A2)",
            "無修讀(A3)",
            "修習比率(%)(B)",
            "公開件數(C1)",
            "延後公開件數(C2)",
            "不公開件數(C3)",
            "延後及不公開比率(%)(D)",
            "符合各學位考試委員職級之教師或院士(E)",
            "有博士學位且學術有成就(F)",
            "屬稀少或特殊性考試委員(G)",
            "遴聘稀少或特殊條件之考試委員人次比率(%)(H)",
            "單位類別",
        ]

    @staticmethod
    def sird_graudated_thesis_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            ["學2-4.畢業碩、博士學位論文資料-以「系(所)」統計(每年10月)"],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院名稱",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "學籍分組",
                "畢業總人數(A)",
                "畢業生修讀學術倫理教育課程人數及比率",
                "畢業生修讀學術倫理教育課程人數及比率",
                "畢業生修讀學術倫理教育課程人數及比率",
                "畢業生修讀學術倫理教育課程人數及比率",
                "學位論文",
                "學位論文",
                "學位論文",
                "學位論文",
                "學位論文考試委員人次",
                "學位論文考試委員人次",
                "學位論文考試委員人次",
                "學位論文考試委員人次",
                "單位類別",
            ],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院名稱",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "學籍分組",
                "畢業總人數(A)",
                "課程必修或畢業條件(A1)",
                "自主修讀(A2)",
                "無修讀(A3)",
                "修習比率(%)(B)=[(A1+A2)/A]*100%",
                "公開件數(C1)",
                "延後公開件數(C2)",
                "不公開件數(C3)",
                "延後及不公開比率(%)(D)=[(C2+C3)/A]*100%",
                "符合各學位考試委員職級之教師或院士(E)",
                "有博士學位且學術有成就(F)",
                "屬稀少或特殊性考試委員(G)",
                "遴聘稀少或特殊條件之考試委員人次比率(%)(H)=[G/(E+F+G)]*100%",
                "單位類別",
            ],
        ]

    @classmethod
    def sird_graudated_thesis_hedb_rows(cls):
        return [
            *cls.sird_graudated_thesis_hedb_source_headers(),
            ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RD1", "博士班", "", "9", "6", "0", "3", "", "9", "0", "0", "", "45", "0", "0", "", "一般系所"],
            ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "文化組", "16", "16", "0", "0", "1", "16", "0", "0", "0", "48", "0", "0", "0", "一般系所"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_graudated_thesis_tvedb_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制名稱",
            "畢業總人數(A)",
            "課程必修或畢業條件(A1)",
            "自主修讀(A2)",
            "無修讀(A3)",
            "修習比率(%)(B)",
            "公開件數(C1)",
            "延後公開件數(C2)",
            "不公開件數(C3)",
            "延後及不公開比率(%)(D)",
            "符合各學位考試委員職級之教師或院士(E)",
            "有博士學位且學術有成就(F)",
            "屬稀少或特殊性考試委員(G)",
            "遴聘稀少或特殊條件之考試委員人次比率(%)(H)",
            "學籍分組",
        ]

    @staticmethod
    def sird_graudated_thesis_tvedb_source_headers():
        return [
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院名稱",
                "單位代碼(統計處代碼)",
                "單位名稱",
                "學制班別",
                "畢業總人數(A)",
                "畢業生修讀學術倫理教育課程人數及比率-課程必修或畢業條件(A1)",
                "畢業生修讀學術倫理教育課程人數及比率-自主修讀(A2)",
                "畢業生修讀學術倫理教育課程人數及比率-無修讀(A3)",
                "畢業生修讀學術倫理教育課程人數及比率-修習比率(%)",
                "學位論文-公開件數(C1)",
                "學位論文-延後公開件數(C2)",
                "學位論文-不公開件數(C3)",
                "學位論文-延後及不公開比率(%)",
                "學位論文考試委員人次-符合各學位考試委員職級之教師或院士(E)",
                "學位論文考試委員人次-有博士學位且學術有成就(F)",
                "學位論文考試委員人次-屬稀少或特殊性考試委員(G)",
                "學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)",
            ]
        ]

    @classmethod
    def sird_graudated_thesis_tvedb_rows(cls):
        return [
            *cls.sird_graudated_thesis_tvedb_source_headers(),
            ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "3", "3", "0", "0", "100%", "2", "1", "0", "33.33%", "15", "0", "0", "0%"],
            ["113", "0022", "國立臺灣科技大學", "工程學院", "07111026", "化學工程系碩士班", "碩士班", "134", "120", "10", "4", "97.01%", "100", "20", "14", "25.37%", "409", "16", "3", "0.7%"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_continuing_education_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-continuing-education-and-exchange-students-statistics-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學8(上下)" if is_hedb else "學5",
            "target": {
                "titleZh": "本國學生出國進修、交流人數-以「系(所)」統計",
                "legacyForm": "FrmSirdContinuingEducationAndExchangeStudentStatistics.cs",
                "table": "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學5-本國學生出國進修交流人數-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_continuing_education_hedb_source_headers() if is_hedb else NormalizeStudentExcelTests.sird_continuing_education_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_continuing_education_hedb_headers() if is_hedb else NormalizeStudentExcelTests.sird_continuing_education_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_continuing_education_hedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制代碼",
            "學制名稱",
            "國別代碼",
            "國別名稱",
            "中文名稱",
            "英文名稱",
            "出國進修、交流期間",
            "男",
            "女",
            "單位類別",
        ]

    @staticmethod
    def sird_continuing_education_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            [
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
                "學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制",
            ],
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別(日間)",
                "對方學校(機構)國別(地區)代碼",
                "對方學校(機構)國別(地區)",
                "對方學校(機構)名稱",
                "對方學校(機構)名稱",
                "出國進修、交流期間",
                "本國學生出國\n進修、交流人數",
                "本國學生出國\n進修、交流人數",
                "單位類別",
            ],
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別(日間)",
                "對方學校(機構)國別(地區)代碼",
                "對方學校(機構)國別(地區)",
                "中文名稱",
                "英文名稱",
                "出國進修、交流期間",
                "男",
                "女",
                "單位類別",
            ],
        ]

    @classmethod
    def sird_continuing_education_hedb_rows(cls):
        return [
            *cls.sird_continuing_education_hedb_source_headers(),
            ["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "003", "1", "0", "一般系所"],
            ["113", "2", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "392", "日本", "九州大學", "KYUSHU UNIVERSITY", "001", "0", "2", "研究學院"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_continuing_education_tvedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制名稱",
            "國別代碼",
            "國別名稱",
            "中文名稱",
            "英文名稱",
            "出國進修、交流期間",
            "男",
            "女",
            "學制代碼",
            "單位類別",
        ]

    @staticmethod
    def sird_continuing_education_tvedb_source_headers():
        return [
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制班別",
                "對方學校(機構)國別(地區)代碼",
                "對方學校(機構)國別(地區)",
                "對方學校(機構)名稱-中文名稱",
                "對方學校(機構)名稱-英文名稱",
                "出國進修、交流期間",
                "本國學生-男",
                "本國學生-女",
            ]
        ]

    @classmethod
    def sird_continuing_education_tvedb_rows(cls):
        return [
            *cls.sird_continuing_education_tvedb_source_headers(),
            ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "就讀一學期(含)以上未滿一學年(修讀學分者)", "0", "1"],
            ["113", "下", "1058", "朝陽科技大學", "管理學院", "12111001", "企業管理系", "碩士班", "554", "紐西蘭", "奧克蘭大學", "University of Auckland", "個人身份選讀生", "3", "4"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_joint_dual_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-joint-dual-degree-students-statistics-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學6(上下)" if is_hedb else "學9、10",
            "target": {
                "titleZh": "日間學制修讀雙聯學制學生數、合作案件數統計",
                "legacyForm": "FrmSirdJointDualDegreeStudentsStatistics.cs",
                "table": "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學9-10-雙聯學制學生數及合作案件數-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_joint_dual_hedb_source_headers() if is_hedb else NormalizeStudentExcelTests.sird_joint_dual_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_joint_dual_hedb_headers() if is_hedb else NormalizeStudentExcelTests.sird_joint_dual_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_joint_dual_hedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制代碼",
            "學制名稱",
            "國別代碼",
            "國別名稱",
            "中文名稱",
            "英文名稱",
            "授予學位",
            "修讀本國男",
            "修讀本國女",
            "修讀對方男",
            "修讀對方女",
            "累計本國男",
            "累計本國女",
            "累計對方男",
            "累計對方女",
            "單位類別",
        ]

    @staticmethod
    def sird_joint_dual_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            [
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
                "學9、學10.雙聯學制學生人數、合作案件數統計",
            ],
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "合作學校國別代碼",
                "合作學校國別(地區)",
                "合作學校中文名稱",
                "合作學校英文名稱",
                "授予學位",
                "修讀學生數",
                "修讀學生數",
                "修讀學生數",
                "修讀學生數",
                "已取得學位之累計學生數",
                "已取得學位之累計學生數",
                "已取得學位之累計學生數",
                "已取得學位之累計學生數",
                "單位類別",
            ],
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "合作學校國別代碼",
                "合作學校國別(地區)",
                "合作學校中文名稱",
                "合作學校英文名稱",
                "授予學位",
                "本國學生",
                "本國學生",
                "對方學校學生",
                "對方學校學生",
                "本國學生",
                "本國學生",
                "對方學校學生",
                "對方學校學生",
                "單位類別",
            ],
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "合作學校國別代碼",
                "合作學校國別(地區)",
                "合作學校中文名稱",
                "合作學校英文名稱",
                "授予學位",
                "男",
                "女",
                "男",
                "女",
                "男",
                "女",
                "男",
                "女",
                "單位類別",
            ],
        ]

    @classmethod
    def sird_joint_dual_hedb_rows(cls):
        return [
            *cls.sird_joint_dual_hedb_source_headers(),
            ["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "1", "2", "3", "4", "5", "6", "7", "8", "一般系所"],
            ["113", "2", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RM1", "碩士班", "392", "日本", "九州大學", "KYUSHU UNIVERSITY", "2", "0", "1", "2", "3", "4", "5", "6", "7", "研究學院"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_joint_dual_tvedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "學院名稱",
            "單位代碼",
            "單位名稱",
            "學制名稱",
            "國別名稱",
            "國別代碼",
            "中文名稱",
            "英文名稱",
            "授予學位",
            "修讀本國男",
            "修讀本國女",
            "修讀對方男",
            "修讀對方女",
            "累計本國男",
            "累計本國女",
            "累計對方男",
            "累計對方女",
            "學制代碼",
            "單位類別",
        ]

    @staticmethod
    def sird_joint_dual_tvedb_source_headers():
        return [
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處代碼)",
                "單位名稱",
                "學制班別",
                "合作學校國別(地區)",
                "合作學校國別代碼",
                "合作學校中文名稱",
                "合作學校英文名稱",
                "授予學位",
                "修讀本國男",
                "修讀本國女",
                "修讀對方男",
                "修讀對方女",
                "累計本國男",
                "累計本國女",
                "累計對方男",
                "累計對方女",
            ]
        ]

    @classmethod
    def sird_joint_dual_tvedb_rows(cls):
        return [
            *cls.sird_joint_dual_tvedb_source_headers(),
            ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "日本", "013", "九州大學", "Kyushu University", "學士及碩士", "1", "2", "3", "4", "5", "6", "7", "8"],
            ["113", "下", "1058", "朝陽科技大學", "管理學院", "12111001", "企業管理系", "碩士班", "紐西蘭", "554", "奧克蘭大學", "University of Auckland", "碩士", "9", "10", "11", "12", "13", "14", "15", "16"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_international_university_cooperation_mapping(source):
        return {
            "id": f"student-sird-international-university-cooperation-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if source == "hedb" else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "研8" if source == "hedb" else "學11",
            "target": {
                "titleZh": "學校辦理國際合作與交流資料表-以「校」統計",
                "legacyForm": "FrmSirdInterNationalUniversityCooperation.cs",
                "table": "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if source == "hedb" else "技職司-學生類",
                "reportName": "學11-學校辦理國際合作與交流資料表-校統計",
            },
            "sourceHeaders": (
                NormalizeStudentExcelTests.sird_international_university_cooperation_hedb_source_headers()
                if source == "hedb"
                else NormalizeStudentExcelTests.sird_international_university_cooperation_tvedb_source_headers()
            ),
            "headers": NormalizeStudentExcelTests.sird_international_university_cooperation_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_international_university_cooperation_headers():
        return [
            "學年度",
            "學校代碼",
            "學校名稱",
            "國別代碼",
            "國別名稱",
            "姊妹校數",
            "雙聯學制學校數",
            "交流計畫件數",
            "交流計畫金額",
        ]

    @staticmethod
    def sird_international_university_cooperation_hedb_source_headers():
        return [
            ["學11.學校辦理國際合作與交流資料表-以「校」統計"],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "合作國別(地區)代碼",
                "合作國別(地區)",
                "與國外及兩岸大學建立姊妹校數",
                "建立跨國學位合作(雙聯學制)學校數",
                "與國外及兩岸學校進行學術合作交流計畫",
                "與國外及兩岸學校進行學術合作交流計畫",
            ],
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "合作國別(地區)代碼",
                "合作國別(地區)",
                "與國外及兩岸大學建立姊妹校數",
                "建立跨國學位合作(雙聯學制)學校數",
                "件數",
                "金額",
            ],
        ]

    @classmethod
    def sird_international_university_cooperation_hedb_rows(cls):
        return [
            *cls.sird_international_university_cooperation_hedb_source_headers(),
            ["113", "0001", "國立政治大學", "101", "澳大利亞", "11", "2", "0", "0"],
            ["113", "0001", "國立政治大學", "12", "以色列", "2", "0", "1", "80000"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_international_university_cooperation_tvedb_source_headers():
        return [
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "合作國別(地區)代碼",
                "合作國別(地區)",
                "與國外及兩岸大學建立姊妹校數",
                "建立跨國學位合作(雙聯學制)學校數",
                "交流計畫件數",
                "交流計畫金額",
            ]
        ]

    @classmethod
    def sird_international_university_cooperation_tvedb_rows(cls):
        return [
            *cls.sird_international_university_cooperation_tvedb_source_headers(),
            ["113", "0022", "國立臺灣科技大學", "008", "印度共和國", "2", "0", "2", "2940000.000"],
            ["113", "0022", "國立臺灣科技大學", "009", "印度尼西亞共和國", "7", "6", "17", "12503226.000"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_study_situation_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-study-situation-statistics-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學9(上下)" if is_hedb else "學6、7、8",
            "target": {
                "titleZh": "在學學生修讀校際選課、輔系、雙主修、學分學程人次統計",
                "legacyForm": "FrmSirdStudySituationStatistics.cs",
                "table": "SIRD_STUDY_SITUATION_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學9-在學學生修讀校際選課、輔系、雙主修、學分學程人次統計"
                if is_hedb
                else "學6-8-在學學生修讀校際選課、輔系、雙主修、學分學程人次統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_study_situation_hedb_source_headers()
            if is_hedb
            else NormalizeStudentExcelTests.sird_study_situation_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_study_situation_hedb_headers()
            if is_hedb
            else NormalizeStudentExcelTests.sird_study_situation_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_study_situation_hedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "單位代碼",
            "單位名稱",
            "學制代碼",
            "學制名稱",
            "性別",
            "校際選課人次",
            "輔系人次",
            "雙主修人次",
            "學分學程人次",
            "單位類別",
        ]

    @staticmethod
    def sird_study_situation_tvedb_headers():
        return [
            "學年度",
            "學期",
            "學校代碼",
            "學校名稱",
            "單位代碼",
            "單位名稱",
            "學制名稱",
            "性別",
            "校際選課人次",
            "輔系人次",
            "雙主修人次",
            "學分學程人次",
            "學制代碼",
            "單位類別",
        ]

    @staticmethod
    def sird_study_situation_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            ["學6、7 、8.校際選課、輔系、雙主修、學分學程人次"] * 13,
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "單位代碼(統計處)",
                "單位名稱",
                "學制代碼",
                "學制班別",
                "性別",
                "校際選課人次",
                "輔系人次",
                "雙主修人次",
                "學分學程人次\n(含教育學程及一般學程)",
                "單位類別",
            ],
        ]

    @classmethod
    def sird_study_situation_hedb_rows(cls):
        return [
            *cls.sird_study_situation_hedb_source_headers(),
            ["113", "1", "0001", "國立政治大學", "02322008", "中國文學系", "RB1", "學士班", "Male", "11", "2", "3", "4", "一般系所"],
            ["113", "2", "0001", "國立政治大學", "", "教育學系", "RM1", "碩士班", "Female", "0", "1", "0", "2", "研究學院"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_study_situation_tvedb_source_headers():
        return [
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "單位代碼(統計處代碼)",
                "單位名稱",
                "學制班別",
                "性別",
                "校際選課人次",
                "輔系人次",
                "雙主修人次",
                "學分學程人次",
            ]
        ]

    @classmethod
    def sird_study_situation_tvedb_rows(cls):
        return [
            *cls.sird_study_situation_tvedb_source_headers(),
            ["113", "上", "0022", "國立臺灣科技大學", "02311003", "應用外語系", "四技(日)", "男", "1", "2", "3", "4"],
            ["113", "下", "0022", "國立臺灣科技大學", "", "資訊工程系", "四技進修部", "女", "0", "0", "1", ""],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def student_internship_institution_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "學系代碼",
            "學系名稱",
            "學制名稱",
            "實習機構行業別",
            "實習機構數",
            "投保勞保",
            "投保校外實習保險",
            "投保兩者皆有",
            "投保兩者皆無",
            "待遇工資",
            "待遇獎學金",
            "待遇津貼",
            "待遇無",
        ]

    @staticmethod
    def student_internship_institution_source_headers():
        return [
            ["學21.學生實習機構及權益保障"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校代碼",
                "學校名稱",
                "系所代碼",
                "系所名稱",
                "學制班別",
                "實習機構行業別",
                "實習機構數",
                "投保情形(人次)",
                "投保情形(人次)",
                "投保情形(人次)",
                "投保情形(人次)",
                "實習待遇(人次)",
                "實習待遇(人次)",
                "實習待遇(人次)",
                "實習待遇(人次)",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校代碼",
                "學校名稱",
                "系所代碼",
                "系所名稱",
                "學制班別",
                "實習機構行業別",
                "實習機構數",
                "僅勞保",
                "僅校外實習保險",
                "兩者皆有",
                "兩者皆無",
                "工資",
                "獎學金",
                "津貼",
                "無",
            ],
        ]

    @classmethod
    def student_internship_institution_rows(cls):
        return [
            *cls.student_internship_institution_source_headers(),
            ["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "教育業", "4", "0", "4", "0", "0", "0", "0", "0", "4"],
            ["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "公共行政及國防、強制性社會安全", "3", "0", "9", "0", "0", "0", "0", "0", "9"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def student_internship_situation_mapping():
        return {
            "id": "student-internship-situation-hedb",
            "fileNamePattern": ".*學生實習\\(高教\\).*\\.xlsx$",
            "sheetName": "學20",
            "target": {
                "titleZh": "學生實習情形",
                "legacyForm": "FrmStudentInternshipSituation.cs",
                "table": "SIRD_STUDENT_INTERNSHIP_SITUATION",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類",
                "reportName": "學20-學生實習情形",
            },
            "sourceHeaders": NormalizeStudentExcelTests.student_internship_situation_source_headers(),
            "headers": NormalizeStudentExcelTests.student_internship_situation_headers(),
            "stopBefore": ["註", "備註", "資料來源"],
        }

    @staticmethod
    def student_internship_situation_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "學系代碼",
            "學系名稱",
            "學制名稱",
            "寒假實習人次男",
            "寒假實習人次女",
            "寒假實習總時數",
            "暑假實習人次男",
            "暑假實習人次女",
            "暑假實習總時數",
            "全學期/單一學期實習人次男",
            "全學期/單一學期實習人次女",
            "全學期/單一學期實習總時數",
            "學期期間實習人次男",
            "學期期間實習人次女",
            "學期期間實習總時數",
            "全學年實習人次男",
            "全學年實習人次女",
            "全學年實習總時數",
        ]

    @staticmethod
    def student_internship_situation_source_headers():
        return [
            ["學20.學生實習情形"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校代碼",
                "學校名稱",
                "系所代碼",
                "系所名稱",
                "學制班別",
                "寒假實習",
                "寒假實習",
                "寒假實習",
                "暑期實習",
                "暑期實習",
                "暑期實習",
                "全學期/單一學期",
                "全學期/單一學期",
                "全學期/單一學期",
                "學期期間實習",
                "學期期間實習",
                "學期期間實習",
                "全學年實習",
                "全學年實習",
                "全學年實習",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校代碼",
                "學校名稱",
                "系所代碼",
                "系所名稱",
                "學制班別",
                "人次",
                "人次",
                "總時數",
                "人次",
                "人次",
                "總時數",
                "人次",
                "人次",
                "總時數",
                "人次",
                "人次",
                "總時數",
                "人數",
                "人數",
                "總時數",
            ],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校代碼",
                "學校名稱",
                "系所代碼",
                "系所名稱",
                "學制班別",
                "男",
                "女",
                "總時數",
                "男",
                "女",
                "總時數",
                "男",
                "女",
                "總時數",
                "男",
                "女",
                "總時數",
                "男",
                "女",
                "總時數",
            ],
        ]

    @classmethod
    def student_internship_situation_rows(cls):
        return [
            *cls.student_internship_situation_source_headers(),
            ["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"],
            ["113", "公立", "一般大學", "0001", "國立政治大學", "02222031", "民族學系", "學士班", "1", "0", "120", "0", "0", "0", "0", "0", "0", "2", "3", "456.5", "4", "5", "789"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_delay_graduation_mapping(source):
        is_hedb = source == "hedb"
        return {
            "id": f"student-sird-delay-graduation-statistics-{source}",
            "fileNamePattern": ".*【校庫】學生類.*\\.xlsx$" if is_hedb else "^(?!.*【校庫】).*學生類\\.xlsx$",
            "sheetName": "學26" if is_hedb else "學4",
            "target": {
                "titleZh": "申請延長修業年限學生數",
                "legacyForm": "FrmSirdDelayGraduation.cs",
                "table": "SIRD_DELAY_GRADUATION_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "高教司-學生類" if is_hedb else "技職司-學生類",
                "reportName": "學26-申請延長修業年限學生數" if is_hedb else "學4-申請延長修業年限學生數",
            },
            "sourceHeaders": NormalizeStudentExcelTests.sird_delay_graduation_hedb_source_headers()
            if is_hedb
            else NormalizeStudentExcelTests.sird_delay_graduation_tvedb_source_headers(),
            "headers": NormalizeStudentExcelTests.sird_delay_graduation_hedb_headers()
            if is_hedb
            else NormalizeStudentExcelTests.sird_delay_graduation_tvedb_headers(),
            "stopBefore": ["統計說明", "註", "備註", "資料來源"],
        }

    @staticmethod
    def sird_delay_graduation_hedb_headers():
        return [
            "學年度", "學期", "學校代碼", "學校名稱", "學院",
            "單位代碼", "單位名稱", "學制代碼", "學制名稱", "性別", "身份類別",
            "延長修業學期數", "小計",
            "因畢業學分未修滿因素", "因未通過畢業門檻因素", "因修讀雙主修因素",
            "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
            "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素", "單位類別",
        ]

    @staticmethod
    def sird_delay_graduation_tvedb_headers():
        return [
            "學年度", "學期", "學校代碼", "學校名稱", "學院",
            "單位代碼", "單位名稱", "學制名稱", "性別", "身份類別",
            "延長修業學期數", "小計",
            "因畢業學分未修滿因素", "因未通過畢業門檻因素", "因修讀雙主修因素",
            "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
            "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
            "學制代碼", "單位類別",
        ]

    @staticmethod
    def sird_delay_graduation_hedb_source_headers():
        return [
            ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
            ["學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學士班以下資料"] * 23,
            ["", "", "", "", "", "", "單位名稱已加「班別名稱」"],
            [
                "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                "單位代碼(統計處代碼)", "單位名稱", "學制代碼", "學制班別", "性別", "身份類別",
                "延長修業學期數",
                "申請延長修業年限因素", "申請延長修業年限因素", "申請延長修業年限因素",
                "申請延長修業年限因素", "申請延長修業年限因素", "申請延長修業年限因素",
                "申請延長修業年限因素", "申請延長修業年限因素", "申請延長修業年限因素",
                "申請延長修業年限因素", "申請延長修業年限因素", "單位類別",
            ],
            [
                "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                "單位代碼(統計處代碼)", "單位名稱", "學制代碼", "學制班別", "性別", "身份類別",
                "延長修業學期數",
                "小計", "因畢業學分未修滿因素", "因未通過畢業門檻(條件)因素",
                "因修讀雙主修因素", "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
                "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素", "單位類別",
            ],
        ]

    @classmethod
    def sird_delay_graduation_hedb_rows(cls):
        return [
            *cls.sird_delay_graduation_hedb_source_headers(),
            ["113", "上", "0001", "國立臺灣大學", "理學院", "02322008", "數學系", "RB1", "學士班", "男", "Y", "2", "3", "0", "1", "0", "0", "0", "0", "0", "0", "2", "0", "一般"],
            ["113", "下", "0001", "國立臺灣大學", "", "外文系", "RM1", "碩士班", "女", "N", "4", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "一般"],
            [],
            ["註", "測試說明"],
        ]

    @staticmethod
    def sird_delay_graduation_tvedb_source_headers():
        return [
            [
                "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
                "延長修業學期數", "小計",
                "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
                "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
                "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
            ]
        ]

    @classmethod
    def sird_delay_graduation_tvedb_rows(cls):
        return [
            *cls.sird_delay_graduation_tvedb_source_headers(),
            ["114", "上", "0022", "國立臺灣科技大學", "人文社會學院", "", "應用外語系", "二技(日)", "女", "非原住民族學生", "1", "1", "1", "0", "0", "0", "0", "0", "0", "0", "0", "0"],
            ["114", "下", "0022", "國立臺灣科技大學", "", "資訊工程系", "四技進修部", "男", "原住民族學生", "2", "1", "0", "0", "0", "0", "0", "0", "0", "0", "1", ""],
            [],
            ["註", "測試說明"],
        ]


if __name__ == "__main__":
    unittest.main()
