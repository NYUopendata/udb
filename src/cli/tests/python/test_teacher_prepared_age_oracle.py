"""Teacher 1-4 pure age projection; no task-specific source or SQL workflow."""
from copy import deepcopy
from pathlib import Path
import sys
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools/acceptance"))
from report_oracles.teacher_integration import appointment_age_totals


FIELDS = ("TOTAL", "PROFESSOR", "ASSOCIATE_PROFESSOR", "ASSISTANT_PROFESSOR", "LECTURER",
          "PROJECT_PROFESSOR", "PROJECT_ASSOCIATE_PROFESSOR", "PROJECT_ASSISTANT_PROFESSOR", "PROJECT_LECTURER",
          "TECHNOLOGY_PROFESSOR", "TECHNOLOGY_ASSOCIATE_PROFESSOR", "TECHNOLOGY_ASSISTANT_PROFESSOR", "TECHNOLOGY_LECTURER", "OTHER")


def source(age="25歲至未滿30歲", kind="一般教師", rank="教授", count="1", official="編制內", employment="專任", school="0001", year="114"):
    return [year, "公立", "一般大學", school, "學校", "D", "系所", employment, "000", "國籍", official, age, "博士", kind, rank, "M", count]


def expected(**values):
    return dict.fromkeys(FIELDS, 0) | values


@pytest.mark.parametrize("label,code", [
    ("未滿25歲", 2500), ("25歲至未滿30歲", 2530), ("30歲至未滿35歲", 3035),
    ("35歲至未滿40歲", 3540), ("40歲至未滿45歲", 4045), ("45歲至未滿50歲", 4550),
    ("50歲至未滿55歲", 5055), ("55歲至未滿60歲", 5560), ("60歲至未滿65歲", 6065), ("65歲以上", 6500),
])
def test_each_known_age_label_has_exact_integer_identity(label, code):
    assert appointment_age_totals([source(age=label, count="3")]) == {("114", "0001", "In", code): expected(TOTAL=3, PROFESSOR=3)}


def test_different_ages_do_not_mix_same_school_appointment_counts():
    assert appointment_age_totals([source(), source(age="65歲以上", count="2")]) == {
        ("114", "0001", "In", 2530): expected(TOTAL=1, PROFESSOR=1),
        ("114", "0001", "In", 6500): expected(TOTAL=2, PROFESSOR=2)}


def test_unknown_labels_merge_into_zero_age_without_skip_or_failure():
    assert appointment_age_totals([source(age="unknown"), source(age="", count="2")]) == {
        ("114", "0001", "In", 0): expected(TOTAL=3, PROFESSOR=3)}


def test_all_thirteen_rank_buckets_are_preserved_with_age_identity():
    rows = [source(kind=kind, rank=rank) for kind in ("一般教師", "專案教學人員", "專業技術人員") for rank in ("教授", "副教授", "助理教授", "講師")]
    rows += [source(rank="教官"), source(rank="unknown", count="99")]
    assert appointment_age_totals(rows) == {("114", "0001", "In", 2530): dict.fromkeys(FIELDS, 1) | {"TOTAL": 13}}


def test_full_positive_control_excludes_same_and_other_age_part_rows():
    rows = [source(), source(employment="兼任", count="99"), source(age="65歲以上", employment="兼任", count="99")]
    assert appointment_age_totals(rows) == {("114", "0001", "In", 2530): expected(TOTAL=1, PROFESSOR=1)}


def test_appointment_year_and_literal_school_padding_remain_separate():
    rows = [source(school="-1"), source(school="-1", official="編制外", count="2"), source(school="-1", year="115", count="3")]
    assert appointment_age_totals(rows) == {
        ("114", "00-1", "In", 2530): expected(TOTAL=1, PROFESSOR=1),
        ("114", "00-1", "Out", 2530): expected(TOTAL=2, PROFESSOR=2),
        ("115", "00-1", "In", 2530): expected(TOTAL=3, PROFESSOR=3)}


def test_unrecognized_rank_preserves_zero_numeric_age_group():
    assert appointment_age_totals([source(rank="unknown")]) == {("114", "0001", "In", 2530): expected()}


@pytest.mark.parametrize("row", [source()[:-1], source() + ["extra"]])
def test_width_guard_rejects_short_and_wide_rows_before_age_access(row):
    with pytest.raises(ValueError, match="exact 17-column"):
        appointment_age_totals([row])


def test_unknown_full_appointment_keeps_existing_source_domain_guard():
    with pytest.raises(ValueError, match="explicit appointment"):
        appointment_age_totals([source(official="unknown")])


def test_extremely_short_row_is_rejected_before_age_index_access():
    with pytest.raises(ValueError, match="exact 17-column"):
        appointment_age_totals([source()[:2]])


def test_projection_does_not_modify_input_rows_with_positive_output_control():
    rows = [source(age="65歲以上", count="2")]
    before = deepcopy(rows)
    actual = appointment_age_totals(rows)
    assert actual == {("114", "0001", "In", 6500): expected(TOTAL=2, PROFESSOR=2)}
    assert rows == before
