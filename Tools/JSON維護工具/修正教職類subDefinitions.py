import json
import os
from pathlib import Path

# 定義需要修正的檔案清單
files_to_fix = [
    "StatRegularTeacher.json",
    "StatUniversityRegularTeacher.json",
    "StatUniversityRegularTeacherPreparedByAge.json",
    "StatUniversityRegularTeacherPreparedByDegree.json",
    "StatUniversityRegularTeacherPreparedByTotal.json",
    "StatUniversityRegularTeacherYearRatio.json",
    "StatUniversityPartTimeTeacher.json",
    "StatUniversityPartTimeTeacherHourlyFee.json",
    "StatForeignTeacher.json",
    "StatForeignTeacherUniversity.json",
    "StatUniversityTeacherStudentRatio.json",
    "SirdUniversityRegularTeacherClassHour.json",
    "SirdActualTeachingMoreThanBasicTeachHours.json",
    "SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
    "SirdReduceTeachingHours.json",
    "SirdUniversityReduceTeachingHours.json",
    "SirdUniversityBasicTeachHours.json",
    "SirdUniversityAdjunctTeacherAppointedReasons.json",
    "SirdUniversityPartTimeTeacherEmploymentSituation.json",
    "SirdUniversityPartTimeTeacherNotRehireReasons.json",
    "SirdUniversityFullTeacherLvUpAndRate.json",
    "SirdPrivateUniversityBackPay.json",
    "SirdUniversityPaymentOfAcademic.json",
    "SirdUniversityRetirePrivateSchool.json",
    "MoePrivateUniversityInsideRegularTeacherPayAndRate.json",
    "MoeUniversityOutsideRegularTeacherPayAndRate.json",
    "SirdUniversityOutsideTeacherAndRate.json",
    "SirdUniversityOutsideTeacherAndRate_New.json",
    "SirdUniversityUnqualifiedAcadDirector.json",
    "SirdEmplotmentCounselor.json"
]

# 基礎目錄
base_dir = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類")

def fix_subdefinitions(data):
    """修正 JSON 資料中的 subDefinitions 結構"""
    fixed_count = 0
    
    if "definitions" in data:
        for definition in data["definitions"]:
            if "subDefinitions" in definition and definition["subDefinitions"]:
                for sub_def in definition["subDefinitions"]:
                    # 檢查是否需要修正：title 有內容且 content 為空
                    if sub_def.get("title", "") and not sub_def.get("content", ""):
                        # 將 title 內容移到 content
                        sub_def["content"] = sub_def["title"]
                        sub_def["title"] = ""
                        fixed_count += 1
    
    return fixed_count

def main():
    total_files = 0
    total_fixes = 0
    errors = []
    skipped = []
    
    print("開始修正教職類 JSON 檔案的 subDefinitions 結構...\n")
    
    for filename in files_to_fix:
        file_path = base_dir / filename
        
        # 檢查檔案是否存在
        if not file_path.exists():
            skipped.append(filename)
            print(f"⚠️  跳過: {filename} (檔案不存在)")
            continue
        
        try:
            # 讀取 JSON 檔案
            with open(file_path, 'r', encoding='utf-8') as f:
                data = json.load(f)
            
            # 修正 subDefinitions
            fixes = fix_subdefinitions(data)
            
            # 如果有修正，寫回檔案
            if fixes > 0:
                with open(file_path, 'w', encoding='utf-8') as f:
                    json.dump(data, f, ensure_ascii=False, indent=4)
                print(f"✅ {filename}: 修正了 {fixes} 個 subDefinitions")
                total_fixes += fixes
            else:
                print(f"⏭️  {filename}: 無需修正")
            
            total_files += 1
            
        except json.JSONDecodeError as e:
            errors.append(f"{filename}: JSON 解析錯誤 - {str(e)}")
            print(f"❌ {filename}: JSON 解析錯誤 - {str(e)}")
        except Exception as e:
            errors.append(f"{filename}: {str(e)}")
            print(f"❌ {filename}: 錯誤 - {str(e)}")
    
    # 輸出總結
    print("\n" + "="*60)
    print("修正完成！")
    print(f"總共處理: {total_files} 個檔案")
    print(f"總共修正: {total_fixes} 個 subDefinitions")
    
    if skipped:
        print(f"\n⚠️  跳過的檔案 ({len(skipped)}):")
        for f in skipped:
            print(f"  - {f}")
    
    if errors:
        print(f"\n❌ 發生錯誤的檔案 ({len(errors)}):")
        for error in errors:
            print(f"  - {error}")
    else:
        print("\n✅ 所有檔案處理成功，無錯誤！")
    
    print("="*60)

if __name__ == "__main__":
    main()
