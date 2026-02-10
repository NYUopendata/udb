"""
主程式
"""

from core.UdbCrawler import UdbCrawler
from core.Logger import Logger
from core.Validation import Validation
import core.ExcelExport as ExcelExport


def main():
    logger = Logger()
    
    print('='*60)
    print('   UDB 資訊公開表冊數據異動檢測工具 v2026.2.9')
    print('='*60)
    print()
    
    option = input('請輸入要執行的內容:\n1. 資訊公開各表冊數據異動檢測(全部)\n2. 資訊公開各表冊數據異動檢測(單表測試)\n3. 資訊公開各表冊數據異動比對\n9. 結束程式\n\n請選擇 (1/2/3/9): ')
    
    while option != '9':
        try:
            if option == '1':
                udbCrawler = UdbCrawler(logger)
                results, table_status = udbCrawler.run()
                
                print('\n[處理] 正在生成 Excel 報表...')
                ExcelExport.exportCrawerResult(results, table_status=table_status)
                print('[完成] 完成!')
            
            elif option == '2':
                udbCrawler = UdbCrawler(logger)
                results = udbCrawler.run_single_table()
                
                if results:
                    print('\n[處理] 正在儲存 CSV...')
                    udbCrawler.save_csv(results)
                    
                    print('\n[處理] 正在生成 Excel 報表...')
                    ExcelExport.exportCrawerResult(results)
                    print('[完成] 完成!')
            
            elif option == '3':
                validation = Validation(logger)
                result = validation.validate()
                
                print('\n[處理] 正在生成驗證報表...')
                ExcelExport.exportValidateResult(result)
                print('[完成] 完成!')
            
            else:
                print('[錯誤] 無效的選項，請重新輸入')
        
        except KeyboardInterrupt:
            print('\n\n[中斷] 使用者中斷程式')
            break
        except Exception as e:
            print(f'\n[失敗] 執行失敗: {str(e)}')
            logger.print(f'執行失敗: {str(e)}')
        
        # 單表測試完成後自動結束
        if option == '2':
            print('\n[完成] 單表測試完成!')
            break
        
        print()
        option = input('請輸入要執行的內容:\n1. 資訊公開各表冊數據異動檢測(全部)\n2. 資訊公開各表冊數據異動檢測(單表測試)\n3. 資訊公開各表冊數據異動比對\n9. 結束程式\n\n請選擇 (1/2/3/9): ')
    
    print('\n[結束] 程式結束，感謝使用!')
    logger.close()


if __name__ == '__main__':
    main()
