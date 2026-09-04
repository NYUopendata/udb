"""
主程式
"""

from core.UdbCrawler import UdbCrawler
from core.Logger import Logger
from core.Validation import Validation
import core.ExcelExport as ExcelExport
from check_export_format import check_file
from datetime import datetime
import os


def _build_output_paths(crawler: UdbCrawler, suffix: str):
    """建立 yyyyMMddHHmm 輸出資料夾及帶秒數的檔名。"""
    folder_name = datetime.now().strftime('%Y%m%d%H%M')
    file_timestamp = datetime.now().strftime('%Y%m%d_%H%M%S')
    csv_folder = os.path.join(crawler.output_csv_path, folder_name)
    excel_folder = os.path.join(crawler.output_excel_path, folder_name)
    csv_file = os.path.join(csv_folder, f'{file_timestamp}_資訊公開各表冊數據異動檢測結果_{suffix}.csv')
    excel_file = os.path.join(excel_folder, f'{file_timestamp}_資訊公開各表冊數據異動檢測結果_{suffix}.xlsx')
    return csv_file, excel_file


def _run_single_table_flow(crawler: UdbCrawler, logger: Logger, csv_message: str, excel_message: str):
    """執行單表測試並輸出結果。"""
    results = crawler.run_single_table()

    if not results:
        print('[失敗] 單表未取得資料，未產生 CSV 或 Excel')
        return False

    table_status = {
        result.tableName: {
            'status': 'success',
            'details_count': len(result.details),
            'category': result.category,
        }
        for result in results
    }
    csv_file, excel_file = _build_output_paths(crawler, '單表')
    print(f'\n[輸出] CSV 目的地：{csv_file}')
    print(f'\n{csv_message}')
    crawler.save_csv(results, filename=csv_file)

    print(f'\n[輸出] Excel 目的地：{excel_file}')
    print(f'\n{excel_message}')
    ExcelExport.exportCrawerResult(results, fileName=excel_file, table_status=table_status)
    if _check_export_format(logger, csv_file, excel_file):
        print('[完成] 完成!')
        return True

    print('[失敗] 單表輸出未通過格式驗證')
    return False


def _check_export_format(logger: Logger, csv_file: str, excel_file: str) -> bool:
    """檢查本次 CSV 與 Excel 是否符合固定輸出契約。"""
    print('\n[驗證] 正在檢查輸出格式...')
    errors = check_file(csv_file) + check_file(excel_file)
    if errors:
        print(f'[驗證失敗] 發現 {len(errors)} 項格式問題')
        for error in errors:
            print(f'  - {error}')
            logger.print(f'[格式錯誤] {error}')
        return False

    print('[驗證成功] CSV 與 Excel 輸出格式合規')
    logger.print('[格式驗證] CSV 與 Excel 輸出格式合規')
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
                csv_file, excel_file = _build_output_paths(udbCrawler, '全部')
                results, table_status = udbCrawler.run(csv_filename=csv_file)
                
                print('\n[處理] 正在生成 Excel 報表...')
                ExcelExport.exportCrawerResult(results, fileName=excel_file, table_status=table_status)
                if _check_export_format(logger, csv_file, excel_file):
                    print('[完成] 完成!')
                else:
                    print('[失敗] 輸出未通過格式驗證')
            
            elif option == '2':
                _run_compare_flow(logger)

            elif option == '3':
                print('\n[流程] 開始執行完整一輪：先跑檢測，再跑比對')

                # 步驟 1：全部檢測
                print('[流程] 步驟 1/2：執行全部檢測')
                crawler_all = UdbCrawler(logger)
                all_csv_file, all_excel_file = _build_output_paths(crawler_all, '全部')
                all_results, all_table_status = crawler_all.run(csv_filename=all_csv_file)
                print('[處理] 正在生成步驟 1 Excel 報表...')
                ExcelExport.exportCrawerResult(all_results, fileName=all_excel_file, table_status=all_table_status)
                format_valid = _check_export_format(logger, all_csv_file, all_excel_file)
                if format_valid:
                    print('[完成] 步驟 1 完成!')
                else:
                    print('[失敗] 步驟 1 輸出未通過格式驗證，停止後續比對')
                    break

                # 步驟 2：比對
                print('[流程] 步驟 2/2：執行比對')
                if _run_compare_flow(logger):
                    print('[完成] 步驟 2 完成!')

                print('[完成] 完整一輪完成!')
            
            elif option == '4':
                udbCrawler = UdbCrawler(logger)
                single_success = _run_single_table_flow(
                    udbCrawler,
                    logger,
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
                if single_success:
                    print('\n[完成] 單表測試完成!')
                else:
                    print('\n[失敗] 單表測試未完成，沒有可驗證的輸出檔案')
                try:
                    input('請按 Enter 結束程式...')
                except EOFError:
                    pass
            else:
                print('\n[完成] 完整一輪完成，自動結束!')
            break
        
        print()
        option = input('請輸入要執行的內容:\n1. 資訊公開各表冊數據異動檢測(全部)\n2. 資訊公開各表冊數據異動比對\n3. 完整一輪(先跑檢測再跑比對)\n4. 資訊公開各表冊數據異動檢測(單表測試)\n9. 結束程式\n\n請選擇 (1/2/3/4/9): ')
    
    print('\n[結束] 程式結束，感謝使用!')
    logger.close()


if __name__ == '__main__':
    main()
