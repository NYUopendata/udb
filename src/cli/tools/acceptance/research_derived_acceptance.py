"""Independent, read-only characterization of research derived report snapshots."""
from decimal import Decimal, ROUND_HALF_UP, localcontext
from pathlib import Path
import re

from openpyxl import load_workbook
from research_industry_acceptance import IsolatedSql, sha256, expand_rows


RAW = 'SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT'
UNIVERSITY = 'SYS_B_UNIVERSITY'
COMBO = 'SSYS_COMBOBOX_LIST'
PERIOD = 'SYS_RPT_MST'
TEACHERS = ('STAT_UNIVERSITY_TEACHER_STATISTICS', 'STAT_TEACHER_STATISTICS',
            'STAT_TEACHER_INTEGATION_STATISTICS')
MTL = 'OPENDATA_B_SBRD_UNIVERSITY_MTL'


def _token(value):
    """Offline ASCII CI token subset, not a general SQL collation emulator."""
    if not isinstance(value, str):
        return value
    return value.rstrip(' ').translate(str.maketrans('abcdefghijklmnopqrstuvwxyz',
                                                    'ABCDEFGHIJKLMNOPQRSTUVWXYZ'))


def _equals(left, right):
    return left is not None and right is not None and _token(left) == _token(right)


def _group(values):
    return tuple(_token(value) for value in values)


def _university_metadata(row):
    return (row['UNIVERSITY_ID'], row['UNIVERSITY_KIND'],
            row['UNIVERSITY_TYPE'], row['UNIVERSITY_NAME'])


def _eligible_universities(snapshot, school_key):
    return [row for row in snapshot[UNIVERSITY]
            if _equals(row['UNIVERSITY_KEY'], school_key)
            and row['UNIVERSITY_TYPE'] is not None
            and not _equals(row['UNIVERSITY_TYPE'], 'Air')]


def _cooperative_groups(snapshot):
    groups = {}
    for raw in snapshot[RAW]:
        for university in _eligible_universities(snapshot, raw['UNIVERSITY_KEY']):
            kinds = [row for row in snapshot[COMBO]
                     if _equals(row['DATA_TYPE'], 'BUILD_TYPE')
                     and _equals(row['DATA_ID'], university['UNIVERSITY_KIND'])]
            types = [row for row in snapshot[COMBO]
                     if _equals(row['DATA_TYPE'], 'UNIVERSITY_TYPE')
                     and _equals(row['DATA_ID'], university['UNIVERSITY_TYPE'])]
            for kind in kinds:
                for university_type in types:
                    metadata = (raw['YEAR'], *_university_metadata(university),
                                kind['DATA_NAME'], university_type['DATA_NAME'], raw['ACTIVE'])
                    group = groups.setdefault(_group(metadata),
                                              {'metadata': metadata, 'funds': [Decimal(0)] * 3})
                    if _equals(raw['PROJECT_CATEGORY'], 'A'):
                        for index, fund in enumerate(('G', 'E', 'O')):
                            if _equals(raw['FUND_CATEGORY'], fund):
                                group['funds'][index] += Decimal(raw['NT'] or 0)
    return list(groups.values())


def _sum_int(values):
    present = [value for value in values if value is not None]
    if not present:
        return None
    total = sum(present)
    if total < -2147483648 or total > 2147483647:
        raise OverflowError('SQL SUM(int) overflow')
    return total


def _teacher_groups(snapshot):
    result = []
    for source_index, source in enumerate(TEACHERS):
        periods = snapshot[PERIOD]
        if source_index == 2:
            distinct = {}
            for period in periods:
                key = _group((period['RPT_MST_KEY'], period['YEAR'], period['SEMESTER']))
                distinct.setdefault(key, period)
            periods = list(distinct.values())
        groups = {}
        for teacher in snapshot[source]:
            if not _equals(teacher['REGULAR'], 'Full'):
                continue
            for university in _eligible_universities(snapshot, teacher['UNIVERSITY_KEY']):
                for period in periods:
                    if not _equals(period['RPT_MST_KEY'], teacher['RPT_MST_KEY']):
                        continue
                    metadata = (period['YEAR'], *_university_metadata(university), teacher['ACTIVE'])
                    key = _group(metadata + ((period['SEMESTER'],) if source_index == 2 else ()))
                    group = groups.setdefault(key, {'metadata': metadata, 'counts': []})
                    group['counts'].append(teacher['COUNT'])
        for group in groups.values():
            count = _sum_int(group['counts'])
            # The first two SQL branches wrap their inner SUM with ISNULL(..., 0).
            if source_index < 2 and count is None:
                count = 0
            result.append((group['metadata'][0], group['metadata'][1], count))
    return result


def characterize(snapshot: dict[str, list[dict]]) -> list[dict]:
    """Project the approved legacy view semantics from immutable row snapshots."""
    result = []
    with localcontext() as context:
        context.prec = 80
        teachers = _teacher_groups(snapshot)
        for raw in _cooperative_groups(snapshot):
            year, school_id, kind, school_type, name, kind_name, type_name, active = raw['metadata']
            government, enterprise, other = raw['funds']
            subtotal = government + enterprise + other
            if subtotal <= 0:
                continue
            for teacher_year, teacher_id, count in teachers:
                if not _equals(year, teacher_year) or not _equals(school_id, teacher_id):
                    continue
                mean = sql_mean(subtotal, count)
                mappings = [row for row in snapshot[MTL]
                            if _equals(row['STAT_UNIVERSITY_ID'], school_id)]
                for mapping in mappings or [None]:
                    key = None
                    if mapping is not None:
                        state = mapping['UNIVERSITY_STATE']
                        key = (mapping['UNIVERSITY_GROUP_KEY']
                               if state is not None and not _equals(state, 'Current')
                               else mapping['UNIVERSITY_KEY'])
                    result.append(dict(YEAR=year, UNIVERSITY_ID=school_id,
                                       BUILD_TYPE_ID=kind, UNIVERSITY_TYPE_ID=school_type,
                                       BUILD_TYPE_NAME=kind_name, UNIVERSITY_TYPE_NAME=type_name,
                                       UNIVERSITY_NAME=name, D_5_COUNT=count, D_6_COUNT=subtotal,
                                       D_7_COUNT=government, D_8_COUNT=enterprise, D_9_COUNT=other,
                                       D_10_COUNT=mean, ACTIVE=active, UNIVERSITY_KEY=key))
    return result


def compare_rows(expected: list[dict], actual: list[dict]) -> dict:
    """Compare full projected rows as multisets, retaining duplicate counts."""
    # Full dictionaries intentionally preserve missing/extra columns and SQL null.
    # Removing one occurrence at a time retains UNION/left-join multiplicity.
    unexpected = list(actual)
    missing = []
    for row in expected:
        try:
            index = unexpected.index(row)
        except ValueError:
            missing.append(row)
        else:
            unexpected.pop(index)
    return {'matches': not missing and not unexpected,
            'missing': missing, 'unexpected': unexpected}


def sql_mean(subtotal, teachers):
    """Evaluate the view's decimal cast/divide/round expression."""
    if subtotal is None or teachers is None:
        return None
    with localcontext() as context:
        context.prec = 80
        numerator = Decimal(subtotal).quantize(Decimal('.001'), rounding=ROUND_HALF_UP)
        denominator = Decimal(teachers).quantize(Decimal('.001'), rounding=ROUND_HALF_UP)
        if abs(numerator) >= Decimal(10) ** 17 or abs(denominator) >= Decimal(10) ** 17:
            raise OverflowError('SQL decimal(20,3) operand overflow')
        if denominator == 0:
            raise ZeroDivisionError('Legacy positive-subtotal division by zero')
        # decimal(20,3)/decimal(20,3): initial p44/s24, reduced to p38/s18.
        quotient = (numerator / denominator).quantize(Decimal('1e-18'), rounding=ROUND_HALF_UP)
        if abs(quotient) >= Decimal(10) ** 20:
            raise OverflowError('SQL decimal(38,18) division overflow')
        rounded = quotient.quantize(Decimal('.01'), rounding=ROUND_HALF_UP)
        if abs(rounded) >= Decimal(10) ** 18:
            raise OverflowError('SQL decimal(20,2) result overflow')
        return rounded


class DerivedReader:
    """Fixed-query read adapter, separated from bootstrap and staging writes."""

    def __init__(self, container, settings, endpoint, database):
        self.database = database
        self._sql = IsolatedSql(container, settings, endpoint, database)
        facts = self._sql.execute('SELECT DB_NAME() [database] FOR JSON PATH', True)
        if facts != [{'database': database}]:
            raise ValueError('Actual database differs from explicit isolated database')

    def _read(self, projection, table):
        # Fixed caller-owned projections/objects only. Scalar wrapper gives []
        # even when sqlcmd emits no direct FOR JSON rows for an empty relation.
        query = f"SELECT COALESCE((SELECT {projection} FROM dbo.[{table}] FOR JSON PATH,INCLUDE_NULL_VALUES),N'[]')"
        return self._sql.execute(query, True)

    def snapshot(self):
        projections = {
            RAW: 'YEAR,UNIVERSITY_KEY,FUND_CATEGORY,PROJECT_CATEGORY,CONVERT(varchar(80),NT) NT,ACTIVE,REPRESENTATIVE_UNIT,DATA_SOURCE',
            UNIVERSITY: 'UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME',
            COMBO: 'DATA_TYPE,DATA_ID,DATA_NAME',
            PERIOD: 'RPT_MST_KEY,YEAR,SEMESTER',
            **{table:'RPT_MST_KEY,UNIVERSITY_KEY,REGULAR,COUNT,ACTIVE' for table in TEACHERS},
            MTL: 'STAT_UNIVERSITY_ID,UNIVERSITY_STATE,UNIVERSITY_KEY,UNIVERSITY_GROUP_KEY',
        }
        result = {table:self._read(projection,table) for table,projection in projections.items()}
        for row in result[RAW]:
            row['NT'] = _decimal_text(row['NT'])
        return result

    def view_rows(self):
        decimal_columns = [f'D_{index}_COUNT' for index in range(6,11)]
        projection = 'YEAR,UNIVERSITY_ID,BUILD_TYPE_ID,UNIVERSITY_TYPE_ID,BUILD_TYPE_NAME,UNIVERSITY_TYPE_NAME,UNIVERSITY_NAME,D_5_COUNT,'
        projection += ','.join(f'CONVERT(varchar(80),{column}) {column}' for column in decimal_columns)
        projection += ',ACTIVE,UNIVERSITY_KEY'
        rows = self._read(projection, 'OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW')
        for row in rows:
            for column in decimal_columns:
                row[column] = _decimal_text(row[column])
        return rows


def _decimal_text(value):
    if value is None:
        return None
    if not isinstance(value,str):
        raise ValueError('SQL decimal projection must be exact text, never float')
    result = Decimal(value)
    if not result.is_finite():
        raise ValueError('Non-finite SQL decimal')
    return result


def checked_rows(path, sheet, expected_sha, headers):
    """Read a hash-bound selected corpus with fail-closed cell semantics."""
    path = Path(path)
    if sha256(path) != expected_sha:
        raise ValueError('Source hash mismatch')
    workbook = load_workbook(path, read_only=True, data_only=False)
    try:
        cells = list(workbook[sheet].iter_rows())
        def text(row):
            return ['' if cell.value is None else str(cell.value).strip() for cell in row]
        if not cells or text(cells[0]) != headers:
            raise ValueError('Source header or width differs')
        result, ended = [], False
        for row in cells[1:]:
            if all(cell.value is None and cell.data_type == 'n' for cell in row):
                ended = True
                continue
            if ended:
                raise ValueError('Nonblank data after physical blank')
            if any(cell.data_type == 'f' for cell in row):
                raise ValueError('Formula is outside selected corpus')
            values = text(row)
            if not any(values):
                raise ValueError('Ambiguous text blank is not physical blank')
            if len(values) != len(headers):
                raise ValueError('Source row width differs')
            result.append(values)
        if not result:
            raise ValueError('Source contains no data')
        if sha256(path) != expected_sha:
            raise ValueError('Source hash changed during read')
        return result
    finally:
        workbook.close()


def teacher_totals(rows, year, school_codes):
    """Project real teacher counts for an independently selected raw cohort."""
    totals = {}
    for row in rows:
        if len(row) != 17:
            raise ValueError('Teacher source requires seventeen columns')
        if int(row[0]) != year or row[3].zfill(4) not in school_codes:
            continue
        regular = {'專任':'Full','兼任':'Part','Full':'Full','Part':'Part'}.get(row[7])
        if regular is None or not re.fullmatch(r'[0-9]+',row[16]):
            raise ValueError('Unknown regular or invalid nonnegative teacher count')
        count = int(row[16])
        key = (row[3].zfill(4),regular)
        total = totals.get(key,0) + count
        if count > 2147483647 or total > 2147483647:
            raise ValueError('Teacher count/group exceeds SQL int32')
        totals[key] = total
    return [dict(YEAR=year,UNIVERSITY_ID=code,REGULAR=regular,COUNT=count)
            for (code,regular),count in sorted(totals.items())]


def raw_expected(rows, original_path, school_keys):
    """Preserve legacy missing-school fallback without altering research1 oracle."""
    projected_keys = dict(school_keys)
    for row in rows:
        projected_keys.setdefault(row[1].strip().zfill(4),'-')
    return expand_rows(rows,original_path,projected_keys)
