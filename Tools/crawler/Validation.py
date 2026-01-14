from entities.ValidateResult import ValidateError, ValidateResult
from Logger import Logger
from os import listdir
from os.path import isfile, join
import io
import FileReader
from entities.Result import Result
from datetime import datetime

class Validation:
    def __init__(self, logger:Logger, preName:str=None, newName:str=None) -> None:
        self.inputPath = '.\\crawler_result_csv'
        self.outputPath = '.\\validation_result'
        allFiles = [f  for f in listdir(self.inputPath) if isfile(join(self.inputPath, f))]
        allFiles.sort()
        if len(allFiles) < 2:
            raise Exception('目的地的紀錄檔案小於兩筆')
        self.newFile = open(join(self.inputPath, newName if newName else allFiles[-1]), 'r', io.DEFAULT_BUFFER_SIZE, 'utf-8')
        self.preFile = open(join(self.inputPath, preName if preName else allFiles[-2]), 'r', io.DEFAULT_BUFFER_SIZE, 'utf-8')
        self.logger  = logger

    def validate(self) -> ValidateResult:
        self.logger.clearScreen()
        self.logger.print('比對兩次表冊數據紀錄是否相同(預設為最新一次及其前一次的表冊數據紀錄)')
        self.logger.print('紀錄一路徑及檔案名稱: {name}'.format(name=self.newFile.name))
        self.logger.print('紀錄二路徑及檔案名稱: {name}'.format(name=self.preFile.name))
        newList = _FileToClass(self.newFile)
        preList = _FileToClass(self.preFile)
        errorTableNameList:list[str] = []
        for element in preList if len(preList) > len(newList) else newList:
            detailResult: bool = len(list(filter(lambda target:target == element, newList if len(preList) > len(newList) else preList))) == 1
            if not detailResult:
                errorTableNameList.append(element.tableName)
        errorTableCount = len(errorTableNameList)
        validateResult:ValidateResult = ValidateResult(validateResult=errorTableCount== 0, validateFilePath1=self.newFile.name, validateFilePath2=self.preFile.name, errorTableCount=errorTableCount)
        if errorTableCount == 0:
            self.logger.print('檢核結果: 前後資料一致')
        else:
            self.logger.print('檢核結果: 共有 {len} 張表冊有差異'.format(len=errorTableCount))
            for errorTableName in errorTableNameList:
                self.logger.print('表冊: {name}'.format(name=errorTableName))
                newTableList = list(filter(lambda p:p.tableName == errorTableName, newList))
                preTableList = list(filter(lambda p:p.tableName == errorTableName, preList))
                if len(newTableList) == 0:
                    errMsg = '紀錄一查無此表冊'
                    self.logger.print('差異說明: {errMsg}'.format(errMsg=errMsg))
                    validateResult.addErrorDetail(ValidateError(errorTableName, errMsg))
                elif len(preTableList) == 0:
                    errMsg = '紀錄二查無此表冊'
                    self.logger.print('差異說明: {errMsg}'.format(errMsg=errMsg))
                    validateResult.addErrorDetail(ValidateError(errorTableName, errMsg))
                else:
                    preTable = preTableList[0]
                    newTable = newTableList[0]
                    for preDetail in preTable.details:
                        newDeatilList = list(filter(lambda e:e.filterName == preDetail.filterName and e.filterValue == preDetail.filterValue, newTable.details))
                        if len(newDeatilList) == 0:
                            errMsg = '紀錄一無對應篩選條件'
                            self.logger.print('差異說明: {errMsg}: {filterName} = {filterValue}'.format(errMsg=errMsg, filterName=preDetail.filterName, filterValue=preDetail.filterValue))
                            validateResult.addErrorDetail(ValidateError(errorTableName, errMsg, preDetail = preDetail, newDetail = None))
                        else:
                            newDetail = newDeatilList[0]
                            if preDetail.dataCount != newDetail.dataCount:
                                errMsg = '篩選條件下資料筆數並不相同'
                                self.logger.print('差異說明: {errMsg}'.format(errMsg=errMsg))
                                self.logger.print('{filterName} = {filterValue}'.format(filterName = preDetail.filterName, filterValue = preDetail.filterValue))
                                self.logger.print('紀錄一: {count1}, 紀錄二: {count2}'.format(count1 = newDetail.dataCount, count2=preDetail.dataCount))
                                validateResult.addErrorDetail(ValidateError(errorTableName, errMsg, preDetail = preDetail, newDetail = newDetail))
                            
                    for newDetail in newTable.details:
                        preDeatilList = list(filter(lambda e:e.filterName == newDetail.filterName and e.filterValue == newDetail.filterValue, preTable.details))
                        if len(preDeatilList) == 0:
                            errMsg = '紀錄二無對應篩選條件'
                            self.logger.print('差異說明: {errMsg}: {filterName} = {filterValue}'.format(errMsg=errMsg, filterName=preDetail.filterName, filterValue=preDetail.filterValue))
                            validateResult.addErrorDetail(ValidateError(errorTableName, errMsg, preDetail = None, newDetail = newDetail))
        return validateResult

def _FileToClass(file:io.TextIOWrapper, skipFirstLine:bool = True) -> list[Result]:
    rtnList:list[Result] = []
    for line in (file.readlines()[1:] if skipFirstLine else file.readlines()):
        datas = line.strip().split(',')
        filterList = list(filter(lambda rtn:rtn.tableName == datas[0], rtnList))
        result:Result = Result(datas[0]) if len(filterList) == 0 else filterList[0]
        if len(filterList) == 0:
            rtnList.append(result)
        result.addDetail(filterName=datas[1], filterValue=datas[2], dataCount=datas[3])
    return rtnList