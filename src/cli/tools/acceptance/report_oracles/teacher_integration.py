"""Independent, IO-free teacher PART1 and existing-view report oracle."""
from collections import Counter


def appointment_degree_totals(rows):
    """Project legacy education codes; summary aliases are deliberately absent."""
    degrees = {"博士": "D", "碩士": "M", "學士": "B", "副學士": "B1", "其他": "O"}
    grouped = {}
    for row in rows:
        if len(row) != 17:
            raise ValueError("Expected exact 17-column raw detail")
        grouped.setdefault(degrees.get(row[12], ""), []).append(row)
    return {(*identity, degree): values
            for degree, group in grouped.items()
            for identity, values in appointment_totals(group).items()}


def stat_degree_comparison_label(label, *, source_sha256, sheet_name):
    """Verification-only projection for the approved STAT 1-5 source profile."""
    if source_sha256 != "9884ff07191c83ed02b20d53ca552d669baac455bb81f0edccecdf66cd1f0507" or sheet_name != "1-5":
        raise ValueError("STAT 1-5 source profile is required")
    return "副學士" if label == "專科" else label


def appointment_age_totals(rows):
    """Project teacher 1-4 by legacy integer age; reuse the 1-3 rank buckets."""
    ages = {"未滿25歲": 2500, "25歲至未滿30歲": 2530, "30歲至未滿35歲": 3035,
            "35歲至未滿40歲": 3540, "40歲至未滿45歲": 4045, "45歲至未滿50歲": 4550,
            "50歲至未滿55歲": 5055, "55歲至未滿60歲": 5560, "60歲至未滿65歲": 6065, "65歲以上": 6500}
    grouped = {}
    for row in rows:
        if len(row) != 17:
            raise ValueError("Expected exact 17-column raw detail")
        grouped.setdefault(ages.get(row[11], 0), []).append(row)
    return {(*identity, age): values
            for age, group in grouped.items()
            for identity, values in appointment_totals(group).items()}


def appointment_totals(rows):
    """Project locked raw detail to teacher 1-3 numeric fields; no SQL joins."""
    ranks = {"教授": "PROFESSOR", "副教授": "ASSOCIATE_PROFESSOR",
             "助理教授": "ASSISTANT_PROFESSOR", "講師": "LECTURER"}
    kinds = {"一般教師": "", "專案教學人員": "PROJECT_",
             "專業技術人員": "TECHNOLOGY_", "專業技術教師": "TECHNOLOGY_"}
    other = {"教官", "護理教師", "護理臨床指導教師", "運動教練", "助教"}
    fields = [prefix + rank for prefix in ("", "PROJECT_", "TECHNOLOGY_") for rank in ranks.values()]
    result = {}
    for row in rows:
        if len(row) != 17:
            raise ValueError("Expected exact 17-column raw detail")
        if row[7] != "專任":
            continue
        if row[10] not in ("編制內", "編制外"):
            raise ValueError("Locked source oracle requires an explicit appointment")
        key = (row[0], row[3].rjust(4, "0"), "In" if row[10] == "編制內" else "Out")
        output = result.setdefault(key, dict.fromkeys(["TOTAL", *fields, "OTHER"], 0))
        count = int(row[16])
        if row[14] in other:
            output["OTHER"] += count
        elif row[13] in kinds and row[14] in ranks:
            output[kinds[row[13]] + ranks[row[14]]] += count
    for output in result.values():
        output["TOTAL"] = sum(output[field] for field in [*fields, "OTHER"])
    return result


def detail_buckets(rows):
    result = Counter()
    for row in rows:
        if len(row) != 17:
            raise ValueError("Expected exact 17-column raw detail")
        if row[7] != "專任":
            continue
        kind = "專業技術人員及教師" if row[13] in ("專業技術人員", "專業技術教師") else row[13]
        gender = {"M": "男", "F": "女"}.get(row[15], row[15])
        result[(row[0], row[3].zfill(4), row[10], kind, row[14], gender)] += int(row[16])
    return result


def part1_matrix(rows, header_rows):
    buckets = detail_buckets(rows)
    if len(header_rows) != 4 or len({len(r) for r in header_rows}) != 1:
        raise ValueError("Expected four equal-width PART1 dimension header rows")
    columns = []
    for col in range(5, len(header_rows[0])):
        official = header_rows[0][col]
        if not official.startswith(("編制內", "編制外")):
            raise ValueError("Unknown appointment dimension")
        columns.append(("編制內" if official.startswith("編制內") else "編制外", *[r[col] for r in header_rows[1:]]))
    result = {}
    covered = set()
    for school in sorted({key[:2] for key in buckets}):
        result[school] = []
        for dimensions in columns:
            key = (*school, *dimensions)
            covered.add(key)
            result[school].append(buckets[key])
    if set(buckets) - covered:
        raise ValueError("PART1 header mapping leaves raw buckets uncovered")
    return result


def view_projection(part1_rows, header_rows):
    result = {}
    ranks = {"教授": 0, "副教授": 1, "助理教授": 2, "講師": 3,
             "教官": 4, "護理教師": 4, "護理臨床指導教師": 4, "運動教練": 4, "助教": 4}
    for school, counts in part1_rows.items():
        if len(counts) != len(header_rows[0]) - 5:
            raise ValueError("PART1 numeric width mismatch")
        buckets = [[0, 0] for _ in range(5)]
        for col, count in enumerate(counts, 5):
            rank = ranks[header_rows[2][col]]
            gender = {"男": 0, "女": 1}[header_rows[3][col]]
            buckets[rank][gender] += count
        row = {}
        for rank, (male, female) in enumerate(buckets):
            row[f"D_{8 + rank * 2}_COUNT"] = male
            row[f"D_{9 + rank * 2}_COUNT"] = female
        for start, selected in ((5, buckets), (18, buckets[:3]), (21, buckets[:4])):
            row[f"D_{start}_COUNT"] = sum(sum(pair) for pair in selected)
            row[f"D_{start + 1}_COUNT"] = sum(pair[0] for pair in selected)
            row[f"D_{start + 2}_COUNT"] = sum(pair[1] for pair in selected)
        result[school] = row
    return result
