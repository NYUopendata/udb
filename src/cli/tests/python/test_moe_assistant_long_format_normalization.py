import contextlib
import io
import json
import sys
from pathlib import Path

EXCEL = Path(__file__).resolve().parents[2] / "tools" / "excel"
sys.path.insert(0, str(EXCEL))

from workbook_normalization import main
from workbook_normalization._openxml import read_sheet_matrix, read_workbook
from workbook_normalization._openxml import write_single_sheet_xlsx


ROOT = Path(__file__).resolve().parents[2]
CONFIG = ROOT / "config" / "moe-part-time-student-assistant-implementation-long.headers.json"
CANONICAL_HEADERS = [
    "學年度",
    "學校代碼",
    "助學金類別",
    "助學方式",
    "參與人數",
    "領取金額",
    "服務(工作)時數",
]
SOURCE_HEADERS = [
    "學年度",
    "學校代碼",
    "學校名稱",
    "助學金類別",
    "助學方式",
    "參與人數",
    "每位學生月平均-領取金額",
    "每位學生月平均-服務(工作)時數",
]


def test_long_mapping_requires_nonempty_canonical_fields_and_preserves_rows(tmp_path):
    config = json.loads(CONFIG.read_text(encoding="utf-8"))
    assert len(config["mappings"]) == 2
    required = config["mappings"][0]["targetRequirements"]["requiredNonEmptyFields"]
    assert required == CANONICAL_HEADERS
    assert all(mapping["targetRequirements"]["requiredNonEmptyFields"] == CANONICAL_HEADERS
               for mapping in config["mappings"])

    source = tmp_path / "input.xlsx"
    output_dir = tmp_path / "output"
    sheet = "(X)學18"
    write_single_sheet_xlsx(
        source,
        sheet,
        [
            SOURCE_HEADERS,
            ["114", "0001", "學校甲", "工讀助學金", "勞僱型", "4", "5000", "8.50"],
            ["114", "0002", "學校乙", "生活助學金", "純助學型", "2", "0", "0"],
        ],
    )
    stdout, stderr = io.StringIO(), io.StringIO()
    with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
        exit_code = main([
            "--source", str(source),
            "--config", str(CONFIG),
            "--out", str(output_dir),
            "--mapping-id", "student-moe-part-time-student-assistant-implementation-long-v1-parenthesized-sheet",
            "--require-input-contract",
        ])

    batch = json.loads(stdout.getvalue())
    assert exit_code == 0, stderr.getvalue() or batch
    assert batch["success"] is True
    item = batch["succeeded"][0]
    assert item["inputContractStatus"] == "passed"
    manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
    assert manifest["dataRowCount"] == 2
    assert len(manifest["configSha256"]) == 64
    assert manifest["sourceRowMapping"] == {
        "kind": "contiguous",
        "outputStartRow": 2,
        "sourceStartRow": 2,
        "count": 2,
    }
    assert manifest["sourceSheet"] == manifest["outputSheet"] == sheet
    assert manifest["targetTable"] == "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION"
    assert manifest["inputContract"]["requiredNonEmptyFields"] == CANONICAL_HEADERS

    output_path = Path(item["outputPath"])
    workbook = read_workbook(output_path)
    matrix = read_sheet_matrix(output_path, workbook[sheet])
    assert matrix[0] == CANONICAL_HEADERS
    assert matrix[1:] == [
        ["114", "0001", "工讀助學金", "勞僱型", "4", "5000", "8.50"],
        ["114", "0002", "生活助學金", "純助學型", "2", "0", "0"],
    ]

    from jsonschema import Draft202012Validator
    schema_path = ROOT / "docs" / "contracts" / "schemas" / "student-normalized-sheet-manifest.schema.json"
    schema = json.loads(schema_path.read_text(encoding="utf-8"))
    Draft202012Validator.check_schema(schema)
    Draft202012Validator(schema).validate(manifest)
