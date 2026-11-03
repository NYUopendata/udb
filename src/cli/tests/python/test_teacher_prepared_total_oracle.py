"""Teacher 1-3 derived report: pure business buckets, not import orchestration."""
from pathlib import Path
import sys
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools/acceptance"))
from report_oracles.teacher_integration import appointment_totals


FIELDS = ("TOTAL", "PROFESSOR", "ASSOCIATE_PROFESSOR", "ASSISTANT_PROFESSOR", "LECTURER",
          "PROJECT_PROFESSOR", "PROJECT_ASSOCIATE_PROFESSOR", "PROJECT_ASSISTANT_PROFESSOR", "PROJECT_LECTURER",
          "TECHNOLOGY_PROFESSOR", "TECHNOLOGY_ASSOCIATE_PROFESSOR", "TECHNOLOGY_ASSISTANT_PROFESSOR", "TECHNOLOGY_LECTURER", "OTHER")


def source(kind="一般教師", rank="教授", count="1", official="編制內", employment="專任", gender="M", school="0001", year="114"):
    return [year, "公立", "一般大學", school, "學校", "D", "系所", employment, "000", "國籍", official, "25歲至未滿30歲", "博士", kind, rank, gender, count]


def expected(**values):
    return dict.fromkeys(FIELDS, 0) | values


def test_normal_ranks_combine_genders_in_four_buckets():
    rows = [source(rank=rank, gender=gender) for rank in ("教授", "副教授", "助理教授", "講師") for gender in ("M", "F")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=8, PROFESSOR=2, ASSOCIATE_PROFESSOR=2, ASSISTANT_PROFESSOR=2, LECTURER=2)}


def test_project_ranks_use_project_columns_only():
    rows = [source(kind="專案教學人員", rank=rank) for rank in ("教授", "副教授", "助理教授", "講師")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=4, PROJECT_PROFESSOR=1, PROJECT_ASSOCIATE_PROFESSOR=1, PROJECT_ASSISTANT_PROFESSOR=1, PROJECT_LECTURER=1)}


def test_both_technical_kinds_share_the_same_rank_bucket():
    rows = [source(kind="專業技術人員", rank="副教授", count="2"), source(kind="專業技術教師", rank="副教授", count="3")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=5, TECHNOLOGY_ASSOCIATE_PROFESSOR=5)}


def test_other_ranks_do_not_depend_on_teacher_kind():
    rows = [source(kind="無對應種類", rank=rank) for rank in ("教官", "護理教師", "護理臨床指導教師", "運動教練", "助教")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=5, OTHER=5)}


def test_part_time_rows_do_not_create_groups():
    rows = [source(), source(employment="兼任", count="99"), source(employment="兼任", school="0002", count="99")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=1, PROFESSOR=1)}


def test_inside_and_outside_are_distinct_groups():
    rows = [source(), source(official="編制外", count="2")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=1, PROFESSOR=1), ("114", "0001", "Out"): expected(TOTAL=2, PROFESSOR=2)}


def test_unknown_and_old_assistant_ranks_preserve_zero_group():
    rows = [source(rank="unknown"), source(rank="86年03月21日前之助教")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected()}


def test_total_counts_only_the_thirteen_report_buckets():
    rows = [source(kind=kind, rank=rank) for kind in ("一般教師", "專案教學人員", "專業技術人員") for rank in ("教授", "副教授", "助理教授", "講師")]
    rows += [source(rank="教官"), source(rank="unknown", count="99")]
    wanted = dict.fromkeys(FIELDS, 1) | {"TOTAL": 13}
    assert appointment_totals(rows) == {("114", "0001", "In"): wanted}


def test_year_and_padded_school_identity_do_not_mix():
    rows = [source(school="1"), source(school="0002", count="2"), source(year="115", count="3")]
    assert appointment_totals(rows) == {("114", "0001", "In"): expected(TOTAL=1, PROFESSOR=1), ("114", "0002", "In"): expected(TOTAL=2, PROFESSOR=2), ("115", "0001", "In"): expected(TOTAL=3, PROFESSOR=3)}


def test_signed_school_code_is_literal_left_padding_not_numeric_zfill():
    assert appointment_totals([source(school="-1")]) == {("114", "00-1", "In"): expected(TOTAL=1, PROFESSOR=1)}


@pytest.mark.parametrize("row", [source()[:-1], source() + ["extra"]])
def test_non17_width_is_outside_the_locked_oracle_source_domain(row):
    with pytest.raises(ValueError, match="exact 17-column"):
        appointment_totals([row])


def test_unknown_full_appointment_is_outside_the_locked_oracle_source_domain():
    with pytest.raises(ValueError, match="explicit appointment"):
        appointment_totals([source(official="未分類")])
