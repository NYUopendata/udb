class ResultDetail:
    def __init__(self, filterName:str, filterValue:str, dataCount:int) -> None:
        self.filterName = filterName
        self.filterValue = filterValue
        self.dataCount = int(dataCount)

    def __eq__(self, o: object) -> bool:
        return type(o) == ResultDetail and self.filterValue == o.filterValue and self.filterName == o.filterName and self.dataCount == o.dataCount