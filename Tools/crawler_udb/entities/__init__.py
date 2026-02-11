"""
實體類別模組
"""

from .Result import Result
from .ResultDetail import ResultDetail
from .TableData import TableData
from .SelectFilter import SelectFilter
from .ValidateResult import ValidateResult, ValidateError

__all__ = [
    'Result',
    'ResultDetail',
    'TableData',
    'SelectFilter',
    'ValidateResult',
    'ValidateError'
]
