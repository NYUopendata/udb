"""
驗證結果實體類別
"""

from entities.ResultDetail import ResultDetail


class ValidateError:
    """驗證錯誤明細"""
    def __init__(self, tableName: str, errorMessage: str, preDetail: ResultDetail = None, newDetail: ResultDetail = None):
        self.tableName = tableName
        self.errorMessage = errorMessage
        self.preDetail = preDetail
        self.newDetail = newDetail
    
    def __repr__(self) -> str:
        return f"ValidateError(table='{self.tableName}', error='{self.errorMessage}')"


class ValidateResult:
    """驗證結果"""
    def __init__(self, validateResult: bool, validateFilePath1: str, validateFilePath2: str, errorTableCount: int):
        self.validateResult = validateResult
        self.validateFilePath1 = validateFilePath1
        self.validateFilePath2 = validateFilePath2
        self.errorTableCount = errorTableCount
        self.errorDetails: list[ValidateError] = []
    
    def addErrorDetail(self, error: ValidateError) -> None:
        """新增錯誤明細"""
        self.errorDetails.append(error)
    
    def __repr__(self) -> str:
        return f"ValidateResult(success={self.validateResult}, errors={self.errorTableCount})"
