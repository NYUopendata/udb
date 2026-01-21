from UdbCrawler import UdbCrawler
from Logger import Logger
from Validation import Validation
import ExcelExport

logger:Logger = Logger()


option = input('請輸入要執行的內容:\n1.資訊公開各表冊數據異動檢測\n2.資訊公開各表冊數據異動比對\n9.結束程式\n')
while(option != '9'):
    if(option == '1'):
        udbCrawler = UdbCrawler(logger)
        ExcelExport.exportCrawerResult(udbCrawler.run())

    elif(option == '2'):
        validation = Validation(logger)
        ExcelExport.exportValidateResult(validation.validate())
    option = input('\n\n請輸入要執行的內容:\n1.資訊公開各表冊數據異動檢測\n2.資訊公開各表冊數據異動比對\n9.結束程式\n')