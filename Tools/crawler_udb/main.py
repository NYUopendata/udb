"""
主程式
"""

from core.UdbCrawler import UdbCrawler
from core.Logger import Logger
from core.Validation import Validation
import core.ExcelExport as ExcelExport
from datetime import datetime
import os


def _build_output_paths(crawler: UdbCrawler, suffix: str):
    """建立帶有時間戳的輸出檔名，避免不同功能互相覆蓋。"""
    ts = datetime.now().strftime('%Y%m%d_%H%M%S')
    csv_file = os.path.join(crawler.output_csv_path, f'{ts}_資訊公開各表冊數據異動檢測結果_{suffix}.csv')
    excel_file = os.path.join(crawler.output_excel_path, f'{ts}_資訊公開各表冊數據異動檢測結果_{suffix}.xlsx')
    return csv_file, excel_file


def _run_single_table_flow(crawler: UdbCrawler, csv_message: str, excel_message: str):
    """執行單表測試並輸出結果。"""
    results = crawler.run_single_table()
    table_status = None

    if not results:
        return False

    csv_file, excel_file = _build_output_paths(crawler, '單表')
    print(f'\n{csv_message}')
    crawler.save_csv(results, filename=csv_file)

    print(f'\n{excel_message}')
    ExcelExport.exportCrawerResult(results, fileName=excel_file, table_status=table_status)
    print('[完成] 完成!')
    return True


def _run_compare_flow(logger: Logger):
    """執行比對並輸出驗證報表。"""
    validation = Validation(logger)
    result = validation.validate()

    print('\n[處理] 正在生成驗證報表...')
    ExcelExport.exportValidateResult(result)
    print('[完成] 完成!')
    return True


def main():
    logger = Logger()
    
    print('='*60)
    print('   UDB 資訊公開表冊數據異動檢測工具 v2026.2.9')
    print('='*60)
    print()
    
    option = input('請輸入要執行的內容:\n1. 資訊公開各表冊數據異動檢測(全部)\n2. 資訊公開各表冊數據異動比對\n3. 完整一輪(先跑檢測再跑比對)\n4. 資訊公開各表冊數據異動檢測(單表測試)\n9. 結束程式\n\n請選擇 (1/2/3/4/9): ')
    
    while option != '9':
        try:
            if option == '1':
                udbCrawler = UdbCrawler(logger)
                results, table_status = udbCrawler.run()
                _, excel_file = _build_output_paths(udbCrawler, '全部')
                
                print('\n[處理] 正在生成 Excel 報表...')
                ExcelExport.exportCrawerResult(results, fileName=excel_file, table_status=table_status)
                print('[完成] 完成!')
            
            elif option == '2':
                _run_compare_flow(logger)

            elif option == '3':
                print('\n[流程] 開始執行完整一輪：先跑檢測，再跑比對')

                # 步驟 1：全部檢測
                print('[流程] 步驟 1/2：執行全部檢測')
                crawler_all = UdbCrawler(logger)
                all_results, all_table_status = crawler_all.run()
                _, all_excel_file = _build_output_paths(crawler_all, '全部')
                print('[處理] 正在生成步驟 1 Excel 報表...')
                ExcelExport.exportCrawerResult(all_results, fileName=all_excel_file, table_status=all_table_status)
                print('[完成] 步驟 1 完成!')

                # 步驟 2：比對
                print('[流程] 步驟 2/2：執行比對')
                if _run_compare_flow(logger):
                    print('[完成] 步驟 2 完成!')

                print('[完成] 完整一輪完成!')
            
            elif option == '4':
                udbCrawler = UdbCrawler(logger)
                _run_single_table_flow(
                    udbCrawler,
                    '[處理] 正在儲存 CSV...',
                    '[處理] 正在生成 Excel 報表...'
                )
            
            else:
                print('[錯誤] 無效的選項，請重新輸入')
        
        except KeyboardInterrupt:
            print('\n\n[中斷] 使用者中斷程式')
            break
        except Exception as e:
            print(f'\n[失敗] 執行失敗: {str(e)}')
            logger.print(f'執行失敗: {str(e)}')
        
        # 完整一輪與單表測試完成後自動結束
        if option in ['3', '4']:
            if option == '4':
                print('\n[完成] 單表測試完成!')
            else:
                print('\n[完成] 完整一輪完成，自動結束!')
            break
        
        print()
        option = input('請輸入要執行的內容:\n1. 資訊公開各表冊數據異動檢測(全部)\n2. 資訊公開各表冊數據異動比對\n3. 完整一輪(先跑檢測再跑比對)\n4. 資訊公開各表冊數據異動檢測(單表測試)\n9. 結束程式\n\n請選擇 (1/2/3/4/9): ')
    
    print('\n[結束] 程式結束，感謝使用!')
    logger.close()


if __name__ == '__main__':
    main()
