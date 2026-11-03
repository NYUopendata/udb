import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools/acceptance"))
from report_oracles.teacher_integration import detail_buckets, part1_matrix, view_projection


def row(kind="一般教師", rank="副教授", gender="M", count="3", employment="專任", official="編制內"):
    return ["114", "公立", "一般大學", "1R02", "School", "D", "Department", employment, "TW", "臺灣", official, "25歲至未滿30歲", "博士", kind, rank, gender, count]


def headers():
    return [["id"] * 5 + ["編制內 A", "編制外 B", "編制內 A"],
            ["id"] * 5 + ["一般教師", "一般教師", "專業技術人員及教師"],
            ["id"] * 5 + ["副教授", "講師", "副教授"],
            ["id"] * 5 + ["男", "女", "男"]]


def test_buckets_keep_appointment_gender_and_merge_only_technical_categories():
    actual = detail_buckets([row(), row("專業技術人員"), row("專業技術教師", count="2"), row(count="99", employment="兼任")])
    assert actual[("114", "1R02", "編制內", "一般教師", "副教授", "男")] == 3
    assert actual[("114", "1R02", "編制內", "專業技術人員及教師", "副教授", "男")] == 5
    assert sum(actual.values()) == 8


def test_each_numeric_column_matches_exact_header_tuple_and_preserves_negative_counts():
    actual = part1_matrix([row(), row(rank="講師", gender="F", count="-1", official="編制外"), row("專業技術教師", count="2")], headers())
    assert actual == {("114", "1R02"): [3, -1, 2]}


def test_view_aggregates_across_appointment_and_kind_with_all_19_fields():
    actual = view_projection({("114", "1R02"): [3, 2, 5]}, headers())
    row = actual[("114", "1R02")]
    assert row == {"D_5_COUNT": 10, "D_6_COUNT": 8, "D_7_COUNT": 2,
        "D_8_COUNT": 0, "D_9_COUNT": 0, "D_10_COUNT": 8, "D_11_COUNT": 0,
        "D_12_COUNT": 0, "D_13_COUNT": 0, "D_14_COUNT": 0, "D_15_COUNT": 2,
        "D_16_COUNT": 0, "D_17_COUNT": 0, "D_18_COUNT": 8, "D_19_COUNT": 8,
        "D_20_COUNT": 0, "D_21_COUNT": 10, "D_22_COUNT": 8, "D_23_COUNT": 2}
