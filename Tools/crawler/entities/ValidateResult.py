from entities.ResultDetail import ResultDetail

class ValidateError:
    def __init__(self, tableName:str, msg:str, preDetail:ResultDetail = None, newDetail:ResultDetail = None) -> None:
        self.tableName:str = tableName
        self.msg:str = msg
        self.preDetail:ResultDetail = preDetail
        self.newDetail:ResultDetail = newDetail
        pass

class ValidateResult:
    def __init__(self, validateResult:bool, validateFilePath1:str, validateFilePath2:str, errorTableCount:int) -> None:
        self.validateResult:bool = validateResult
        self.validateFilePath1:str = validateFilePath1
        self.validateFilePath2:str = validateFilePath2
        self.errorList:list[ValidateError] = []
        self.errorTableCount = errorTableCount
        pass

    def addErrorDetail(self, target:ValidateError):
        isAreadySave:bool = len(list(filter(lambda e:e.tableName == target.tableName and e.preDetail == target.preDetail and e.newDetail == target.newDetail, self.errorList))) == 1
        if isAreadySave:
            pass
        else:
            self.errorList.append(target)