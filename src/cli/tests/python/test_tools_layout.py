"""Tool responsibility boundary and standalone entrypoint contract."""
import ast
import os
from pathlib import Path
import subprocess
import sys

TOOLS = Path(__file__).resolve().parents[2] / "tools"
REQUIRED_VERIFIERS = {
    f"verify_{name}_mssql_acceptance.py" for name in (
        "balance_of_payments", "balance_sheet", "cash_flows", "financial_situation",
        "institutional_evaluation", "private_all_incomes", "private_capital_expenditure",
        "private_current_expenditure", "related_ratio", "sird_assistances_for_student",
        "stat_accommodation", "stat_foreign_student_statistics", "studb_dropout",
        "studb_student", "studb_suspension", "teacher_teaching_ratio", "tuitions_fees_income",
        "web_address", "school_fees")
}
REQUIRED_ACCEPTANCE = REQUIRED_VERIFIERS | {"bootstrap_acceptance_db.py", "snapshot_student_references.py"}


def test_tool_responsibilities_are_separated():
    assert REQUIRED_VERIFIERS <= {p.name for p in (TOOLS / "acceptance").glob("verify_*_mssql_acceptance.py")}
    assert (TOOLS / "acceptance/bootstrap_acceptance_db.py").is_file()
    assert (TOOLS / "acceptance/snapshot_student_references.py").is_file()
    assert {p.name for p in (TOOLS / "excel").glob("*.py")} == {"normalize_excel.py", "normalize_moe_tuition_fee_standard.py", "normalize_compulsory_course_credits.py", "normalize_graduate_credit_structure.py", "normalize_moe_lecture_info.py", "normalize_stat_university_libeary.py", "normalize_stat_university_libeary_avg_fee.py", "normalize_stat_university_area_of_land.py", "normalize_sird_assistances_for_student.py", "normalize_tuition_and_miscellaneous_fees_exemption.py", "normalize_sird_director_and_supervisor_list.py", "normalize_sird_opendata_website_list.py", "normalize_foreign_language_teacher_and_student.py", "normalize_member_of_the_board_relatives_by_blood.py", "normalize_teacher_teaching_ratio.py"}
    assert {p.name for p in TOOLS.glob("*.py")} == {"render_report_migration.py"}


def test_tool_groups_do_not_import_each_others_implementation():
    for group, forbidden in (
        ("excel", ("acceptance", "acceptance_db", "verify_", "bootstrap_acceptance_db", "snapshot_student_references")),
        ("acceptance", ("excel", "workbook_normalization", "accounting_normalization", "student_normalization", "normalize_")),
    ):
        paths = list((TOOLS / group).rglob("*.py"))
        assert paths
        for path in paths:
            for node in ast.walk(ast.parse(path.read_text())):
                names = [a.name for a in node.names] if isinstance(node, ast.Import) else (
                    [node.module or ""] if isinstance(node, ast.ImportFrom) else [])
                assert not any(name.startswith(forbidden) for name in names), str(path)


def test_shared_engine_has_domain_neutral_name():
    excel = TOOLS / "excel"
    assert (excel / "workbook_normalization/__init__.py").is_file()
    for old in ("accounting_normalization", "student_normalization"):
        assert not list((excel / old).glob("*.py"))
    result = subprocess.run(
        [sys.executable, "-c",
         "import workbook_normalization as engine; "
         "assert engine.__all__ == ['main'] and callable(engine.main)"],
        cwd=excel, capture_output=True, text=True, timeout=30)
    assert result.returncode == 0, result.stderr


def test_entrypoints_run_from_unrelated_working_directory(tmp_path):
    entries = [*sorted((TOOLS / "acceptance").glob("*.py")),
               *sorted((TOOLS / "excel").glob("*.py"))]
    assert REQUIRED_ACCEPTANCE <= {p.name for p in entries if p.parent.name == "acceptance"}
    assert {"normalize_excel.py", "normalize_moe_tuition_fee_standard.py", "normalize_compulsory_course_credits.py", "normalize_graduate_credit_structure.py", "normalize_moe_lecture_info.py", "normalize_stat_university_libeary.py", "normalize_stat_university_libeary_avg_fee.py", "normalize_stat_university_area_of_land.py", "normalize_sird_assistances_for_student.py", "normalize_tuition_and_miscellaneous_fees_exemption.py", "normalize_sird_director_and_supervisor_list.py", "normalize_sird_opendata_website_list.py", "normalize_foreign_language_teacher_and_student.py", "normalize_member_of_the_board_relatives_by_blood.py", "normalize_teacher_teaching_ratio.py"} <= {p.name for p in entries if p.parent.name == "excel"}
    env = dict(os.environ)
    # Third-party dependency locations may remain; no tool directories are injected.
    for path in entries:
        result = subprocess.run([sys.executable, str(path), "--help"], cwd=tmp_path,
                                env=env, capture_output=True, text=True, timeout=30)
        assert result.returncode == 0, f"{path}: {result.stderr} {result.stdout}"
