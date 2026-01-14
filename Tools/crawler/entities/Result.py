from entities.ResultDetail import ResultDetail

class Result:
    def __init__(self, tableName:str) -> None:
        self.tableName = tableName
        self.shortTableName = tableName.split('.')[0]
        for category in ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑']:
            if category.find(tableName[0:1]) != -1:
                self.category = category
        self.shortCategory = self.shortTableName if self.shortTableName.find('-') == -1 else self.shortTableName.split('-')[0]
        self.details:list[ResultDetail] = []

    def addDetail(self, filterName:str, filterValue:str, dataCount:int) -> None:
        self.details.append(ResultDetail(filterName=filterName, filterValue=filterValue, dataCount=dataCount))

    def __eq__(self, o: object) -> bool:
        if type(o) != Result:
            return False
        target:Result = o
        result:bool = True
        result = result and self.tableName == target.tableName
        result = result and len(self.details) == len(target.details)
        for detail in self.details:
            result = result and len(list(filter(lambda tatgetDetail:tatgetDetail == detail, target.details))) == 1
        return result