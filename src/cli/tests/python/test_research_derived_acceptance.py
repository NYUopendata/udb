"""Synthetic legacy-view semantic cases; never substitutes for real-source parity."""
from copy import deepcopy
from decimal import Decimal
from pathlib import Path
import sys

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
import research_derived_acceptance as subject

RAW = 'SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT'
UNIVERSITY = 'SYS_B_UNIVERSITY'
COMBO = 'SSYS_COMBOBOX_LIST'
PERIOD = 'SYS_RPT_MST'
TEACHER1 = 'STAT_UNIVERSITY_TEACHER_STATISTICS'
TEACHER2 = 'STAT_TEACHER_STATISTICS'
TEACHER3 = 'STAT_TEACHER_INTEGATION_STATISTICS'
MTL = 'OPENDATA_B_SBRD_UNIVERSITY_MTL'


def snapshot():
    return {
        RAW: [dict(YEAR=112, UNIVERSITY_KEY='U1', FUND_CATEGORY='G', PROJECT_CATEGORY='A', NT=100, ACTIVE='Y', REPRESENTATIVE_UNIT='單位一', DATA_SOURCE='TVEDB')],
        UNIVERSITY: [dict(UNIVERSITY_KEY='U1', UNIVERSITY_ID='0001', UNIVERSITY_KIND='Public', UNIVERSITY_TYPE='Technical', UNIVERSITY_NAME='測試校')],
        COMBO: [dict(DATA_TYPE='BUILD_TYPE', DATA_ID='PUBLIC', DATA_NAME='公立'), dict(DATA_TYPE='UNIVERSITY_TYPE', DATA_ID='Technical', DATA_NAME='技專校院')],
        PERIOD: [dict(RPT_MST_KEY='P1', YEAR=112, SEMESTER=1)],
        TEACHER1: [], TEACHER2: [],
        TEACHER3: [dict(RPT_MST_KEY='P1', UNIVERSITY_KEY='U1', REGULAR='Full', COUNT=8, ACTIVE='N')],
        MTL: [dict(STAT_UNIVERSITY_ID='0001', UNIVERSITY_STATE='Current', UNIVERSITY_KEY='K1', UNIVERSITY_GROUP_KEY='GROUP1')],
    }


def expected(**changes):
    result = dict(YEAR=112, UNIVERSITY_ID='0001', BUILD_TYPE_ID='Public', UNIVERSITY_TYPE_ID='Technical', BUILD_TYPE_NAME='公立', UNIVERSITY_TYPE_NAME='技專校院', UNIVERSITY_NAME='測試校', D_5_COUNT=8, D_6_COUNT=Decimal(100), D_7_COUNT=Decimal(100), D_8_COUNT=Decimal(0), D_9_COUNT=Decimal(0), D_10_COUNT=Decimal('12.50'), ACTIVE='Y', UNIVERSITY_KEY='K1')
    result.update(changes)
    return result


def test_r01_only_three_a_buckets_across_units_and_sources():
    data = snapshot()
    for fund, project, value in [('G','A',10), ('E','A',20), ('O','A',30), ('T','N',9000), ('G','B',9000), ('G','C',9000), ('G','D',9000), ('G','E1',9000), ('E','B',9000), ('E','D',9000), ('O','B',9000), ('O','D',9000)]:
        data[RAW].append(dict(data[RAW][0], FUND_CATEGORY=fund, PROJECT_CATEGORY=project, NT=value, REPRESENTATIVE_UNIT='單位二', DATA_SOURCE='HEDB'))
    before = deepcopy(data)
    assert subject.characterize(data) == [expected(D_7_COUNT=Decimal(110), D_8_COUNT=Decimal(20), D_9_COUNT=Decimal(30), D_6_COUNT=Decimal(160), D_10_COUNT=Decimal('20.00'))]
    assert data == before


@pytest.mark.parametrize('excluded', ['air', 'missing_teacher', 'part_teacher', 'missing_combo', 'zero_subtotal', 'negative_subtotal'])
def test_r02_r05_filters_keep_valid_control(excluded):
    data = snapshot()
    data[UNIVERSITY].append(dict(data[UNIVERSITY][0], UNIVERSITY_KEY='U2', UNIVERSITY_ID='0002'))
    data[RAW].append(dict(data[RAW][0], UNIVERSITY_KEY='U2'))
    data[TEACHER3].append(dict(data[TEACHER3][0], UNIVERSITY_KEY='U2'))
    if excluded == 'air':
        data[UNIVERSITY][-1]['UNIVERSITY_TYPE'] = 'Air'
    elif excluded == 'missing_teacher':
        data[TEACHER3].pop()
    elif excluded == 'part_teacher':
        data[TEACHER3][-1]['REGULAR'] = 'Part'
    elif excluded == 'missing_combo':
        data[UNIVERSITY][-1]['UNIVERSITY_TYPE'] = 'NotListed'
    else:
        data[RAW][-1]['NT'] = 0 if excluded == 'zero_subtotal' else -100
    assert subject.characterize(data) == [expected()]


def test_r03_r04_union_all_no_year_ranges_active_or_semester_equality():
    data = snapshot()
    data[TEACHER1] = [dict(data[TEACHER3][0], COUNT=2)]
    data[TEACHER2] = [dict(data[TEACHER3][0], COUNT=4)]
    data[PERIOD].append(dict(RPT_MST_KEY='P2', YEAR=112, SEMESTER=2))
    data[TEACHER3].extend([dict(data[TEACHER3][0], RPT_MST_KEY='P2', COUNT=5), dict(data[TEACHER3][0], COUNT=10, ACTIVE='Y')])
    result = subject.characterize(data)
    assert sorted((x['D_5_COUNT'], x['D_10_COUNT'], x['ACTIVE']) for x in result) == [(2,Decimal('50.00'),'Y'), (4,Decimal('25.00'),'Y'), (5,Decimal('20.00'),'Y'), (8,Decimal('12.50'),'Y'), (10,Decimal('10.00'),'Y')]


def test_r03_period_distinct_applies_only_to_integrated_source():
    data = snapshot()
    data[PERIOD].append(dict(data[PERIOD][0]))
    data[TEACHER1] = [dict(data[TEACHER3][0], COUNT=2)]
    assert sorted(x['D_5_COUNT'] for x in subject.characterize(data)) == [4, 8]


def test_r04_raw_active_remains_separate_groups():
    data = snapshot()
    data[RAW].append(dict(data[RAW][0], ACTIVE='N', NT=200))
    assert sorted((x['ACTIVE'], x['D_6_COUNT'], x['D_10_COUNT']) for x in subject.characterize(data)) == [('N',Decimal(200),Decimal('25.00')), ('Y',Decimal(100),Decimal('12.50'))]


@pytest.mark.parametrize('numerator,denominator,mean', [(1,8,'0.13'), (1,6,'0.17'), (1,-8,'-0.13'), (999999999999,7,'142857142857.00')])
def test_r06_sql_decimal_rounding(numerator, denominator, mean):
    data = snapshot()
    data[RAW][0]['NT'] = numerator
    data[TEACHER3][0]['COUNT'] = denominator
    assert subject.characterize(data) == [expected(D_5_COUNT=denominator,D_6_COUNT=Decimal(numerator),D_7_COUNT=Decimal(numerator),D_10_COUNT=Decimal(mean))]


def test_r05_positive_subtotal_zero_denominator_is_error():
    data = snapshot()
    data[TEACHER3][0]['COUNT'] = 0
    with pytest.raises(ZeroDivisionError):
        subject.characterize(data)


@pytest.mark.parametrize('state,key', [('Current','K1'), ('Merged','GROUP1'), (None,'K1'), ('missing',None)])
def test_r07_mtl_key_projection(state, key):
    data = snapshot()
    if state == 'missing':
        data[MTL] = []
    else:
        data[MTL][0]['UNIVERSITY_STATE'] = state
    assert subject.characterize(data) == [expected(UNIVERSITY_KEY=key)]


def test_r07_mtl_duplicate_rows_preserve_multiplicity():
    data = snapshot()
    data[MTL].append(dict(data[MTL][0]))
    assert subject.characterize(data) == [expected(), expected()]


def test_r08_full_column_comparison_detects_metadata_difference():
    assert subject.compare_rows([expected()], [expected(UNIVERSITY_NAME='不同校')]) == {'matches':False, 'missing':[expected()], 'unexpected':[expected(UNIVERSITY_NAME='不同校')]}


def test_r08_comparison_detects_duplicate_loss():
    assert subject.compare_rows([expected(), expected()], [expected()]) == {'matches':False, 'missing':[expected()], 'unexpected':[]}


def test_r08_comparison_ignores_order_not_values():
    other = expected(UNIVERSITY_KEY=None)
    assert subject.compare_rows([expected(),other], [other,expected()]) == {'matches':True, 'missing':[], 'unexpected':[]}


@pytest.mark.parametrize('variant', ['current_lower', 'full_lower', 'raw_key_padding', 'teacher_key_case_padding', 'period_key_case_padding', 'mtl_id_padding'])
def test_r09_ascii_ci_and_sql_space_padding(variant):
    data = snapshot()
    if variant == 'current_lower':
        data[MTL][0]['UNIVERSITY_STATE'] = 'current'
    elif variant == 'full_lower':
        data[TEACHER3][0]['REGULAR'] = 'full'
    elif variant == 'raw_key_padding':
        data[RAW][0]['UNIVERSITY_KEY'] = 'U1  '
    elif variant == 'teacher_key_case_padding':
        data[TEACHER3][0]['UNIVERSITY_KEY'] = 'u1 '
    elif variant == 'period_key_case_padding':
        data[TEACHER3][0]['RPT_MST_KEY'] = 'p1 '
    else:
        data[MTL][0]['STAT_UNIVERSITY_ID'] = '0001 '
    assert subject.characterize(data) == [expected()]


def test_r10_sum_int_teacher_overflow():
    data = snapshot()
    data[TEACHER3][0]['COUNT'] = 2147483647
    data[TEACHER3].append(dict(data[TEACHER3][0], COUNT=1))
    with pytest.raises(OverflowError):
        subject.characterize(data)


@pytest.mark.parametrize('subtotal,teacher', [(Decimal('100000000000000000'),1), (Decimal(1),Decimal('100000000000000000'))])
def test_r10_decimal_operand_cast_overflow(subtotal, teacher):
    with pytest.raises(OverflowError):
        subject.sql_mean(subtotal, teacher)


def test_r10_decimal_result_overflow():
    with pytest.raises(OverflowError):
        subject.sql_mean(Decimal('99999999999999999'), Decimal('0.001'))
