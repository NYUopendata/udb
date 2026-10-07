"""Teacher 1-5 legacy degree rules, independent from summary-profile aliases."""
from copy import deepcopy
from pathlib import Path
import sys
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools/acceptance"))
from report_oracles.teacher_integration import appointment_degree_totals, stat_degree_comparison_label

STAT_SHA256 = "9884ff07191c83ed02b20d53ca552d669baac455bb81f0edccecdf66cd1f0507"

FIELDS = ("TOTAL", "PROFESSOR", "ASSOCIATE_PROFESSOR", "ASSISTANT_PROFESSOR", "LECTURER",
          "PROJECT_PROFESSOR", "PROJECT_ASSOCIATE_PROFESSOR", "PROJECT_ASSISTANT_PROFESSOR", "PROJECT_LECTURER",
          "TECHNOLOGY_PROFESSOR", "TECHNOLOGY_ASSOCIATE_PROFESSOR", "TECHNOLOGY_ASSISTANT_PROFESSOR", "TECHNOLOGY_LECTURER", "OTHER")


def source(degree="博士", kind="一般教師", rank="教授", count="1", official="編制內", employment="專任", school="0001", year="114"):
    return [year, "公立", "一般大學", school, "學校", "D", "系所", employment, "000", "國籍", official, "25歲至未滿30歲", degree, kind, rank, "M", count]


def expected(**values):
    return dict.fromkeys(FIELDS, 0) | values


@pytest.mark.parametrize("label,code", [("博士", "D"), ("碩士", "M"), ("學士", "B"), ("副學士", "B1"), ("其他", "O")])
def test_five_known_degree_labels_have_exact_code(label, code):
    assert appointment_degree_totals([source(degree=label, count="3")]) == {("114", "0001", "In", code): expected(TOTAL=3, PROFESSOR=3)}


def test_different_degrees_do_not_mix_same_school_counts():
    assert appointment_degree_totals([source(), source(degree="碩士", count="2")]) == {
        ("114", "0001", "In", "D"): expected(TOTAL=1, PROFESSOR=1),
        ("114", "0001", "In", "M"): expected(TOTAL=2, PROFESSOR=2)}


def test_raw_junior_college_unknown_and_empty_labels_merge_into_empty_code():
    rows = [source(degree="專科"), source(degree="unknown", count="2"), source(degree="", count="3")]
    assert appointment_degree_totals(rows) == {("114", "0001", "In", ""): expected(TOTAL=6, PROFESSOR=6)}


def test_explicit_other_and_unknown_remain_distinct_despite_same_display_name():
    assert appointment_degree_totals([source(degree="其他"), source(degree="unknown", count="2")]) == {
        ("114", "0001", "In", "O"): expected(TOTAL=1, PROFESSOR=1),
        ("114", "0001", "In", ""): expected(TOTAL=2, PROFESSOR=2)}


def test_all_thirteen_rank_buckets_are_preserved_with_degree_identity():
    rows = [source(kind=kind, rank=rank) for kind in ("一般教師", "專案教學人員", "專業技術人員") for rank in ("教授", "副教授", "助理教授", "講師")]
    rows += [source(rank="教官"), source(rank="unknown", count="99")]
    assert appointment_degree_totals(rows) == {("114", "0001", "In", "D"): dict.fromkeys(FIELDS, 1) | {"TOTAL": 13}}


def test_full_control_excludes_same_and_other_degree_part_rows():
    rows = [source(), source(employment="兼任", count="99"), source(degree="碩士", employment="兼任", count="99")]
    assert appointment_degree_totals(rows) == {("114", "0001", "In", "D"): expected(TOTAL=1, PROFESSOR=1)}


def test_appointment_year_and_literal_school_padding_stay_separate():
    rows = [source(school="-1"), source(school="-1", official="編制外", count="2"), source(school="-1", year="115", count="3")]
    assert appointment_degree_totals(rows) == {
        ("114", "00-1", "In", "D"): expected(TOTAL=1, PROFESSOR=1),
        ("114", "00-1", "Out", "D"): expected(TOTAL=2, PROFESSOR=2),
        ("115", "00-1", "In", "D"): expected(TOTAL=3, PROFESSOR=3)}


def test_unknown_rank_preserves_zero_degree_group():
    assert appointment_degree_totals([source(rank="unknown")]) == {("114", "0001", "In", "D"): expected()}


@pytest.mark.parametrize("row", [source()[:2], source()[:-1], source() + ["extra"]])
def test_non17_width_fails_before_degree_index_access(row):
    with pytest.raises(ValueError, match="exact 17-column"):
        appointment_degree_totals([row])


def test_unknown_full_appointment_keeps_existing_source_domain_guard():
    with pytest.raises(ValueError, match="explicit appointment"):
        appointment_degree_totals([source(official="unknown")])


def test_input_rows_are_immutable_with_positive_result_control():
    rows = [source(degree="副學士", count="2")]
    before = deepcopy(rows)
    assert appointment_degree_totals(rows) == {("114", "0001", "In", "B1"): expected(TOTAL=2, PROFESSOR=2)}
    assert rows == before


def test_exact_stat_1_5_profile_projects_specialty_to_raw_associate_degree_only_for_comparison():
    assert stat_degree_comparison_label("專科", source_sha256=STAT_SHA256, sheet_name="1-5") == "副學士"
    assert stat_degree_comparison_label("博士", source_sha256=STAT_SHA256, sheet_name="1-5") == "博士"
    assert appointment_degree_totals([source(degree="專科")]) == {
        ("114", "0001", "In", ""): expected(TOTAL=1, PROFESSOR=1)}


@pytest.mark.parametrize("sha,sheet", [("0" * 64, "1-5"), (STAT_SHA256, "1-4")])
def test_stat_comparison_projection_rejects_other_profiles(sha, sheet):
    with pytest.raises(ValueError, match="STAT 1-5"):
        stat_degree_comparison_label("專科", source_sha256=sha, sheet_name=sheet)
