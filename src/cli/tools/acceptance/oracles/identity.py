"""Explicit expected identity projection; never derives expectations from actual DB rows."""
from dataclasses import replace
from decimal import Decimal


def validate_identity(first, increment, count=0):
    if type(first) is not int or type(increment) is not int or increment <= 0:
        raise ValueError('Identity requires an integer first value and a positive integer increment')
    if not -2147483648 <= first <= 2147483647 or not -2147483648 <= first + max(0, count - 1) * increment <= 2147483647:
        raise ValueError('Expected identity exceeds Int32 range')


def project_identity(rows, first=None, increment=None):
    """With no options retain source/write-plan ordinal; with both, return new SQL rows."""
    if first is None and increment is None:
        return rows
    validate_identity(first, increment, len(rows))
    return [replace(row, values=dict(row.values, RPT_SEQ=Decimal(first + i * increment)))
            for i, row in enumerate(rows)]


def add_identity_arguments(parser):
    parser.add_argument('--expected-first-rpt-seq', type=int, required=True,
                        help='First expected database identity in this source scope; independent of SYS_SEQ.')
    parser.add_argument('--expected-rpt-seq-increment', type=int, required=True,
                        help='Expected positive database identity increment; not inferred from imported rows.')
