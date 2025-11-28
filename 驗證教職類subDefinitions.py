import json
from pathlib import Path

# 定義需要驗證的檔案清單
files_to_check = [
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

base_dir = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類")

def check_subdefinitions(data, filename):
    """檢查 JSON 資料中的 subDefinitions 結構是否正確"""
    issues = []
    total_subdefs = 0
    
    if "definitions" in data:
        for def_idx, definition in enumerate(data["definitions"]):
            if "subDefinitions" in definition and definition["subDefinitions"]:
                for sub_idx, sub_def in enumerate(definition["subDefinitions"]):
                    total_subdefs += 1
                    # 檢查是否有錯誤結構：title 有內容且 content 為空
                    if sub_def.get("title", "") and not sub_def.get("content", ""):
                        issues.append({
                            "file": filename,
                            "definition_seq": definition.get("seq", def_idx),
                            "subdefinition_seq": sub_def.get("seq", sub_idx),
                            "problem": "title 有內容但 content 為空"
                        })
    
    return total_subdefs, issues

def main():
    print("開始驗證教職類 JSON 檔案的 subDefinitions 結構...\n")
    
    total_files = 0
    total_subdefs = 0
    all_issues = []
    missing_files = []
    
    for filename in files_to_check:
        file_path = base_dir / filename
        
        if not file_path.exists():
            missing_files.append(filename)
            continue
        
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                data = json.load(f)
            
            subdefs_count, issues = check_subdefinitions(data, filename)
            total_subdefs += subdefs_count
            
            if issues:
                all_issues.extend(issues)
                print(f"❌ {filename}: 發現 {len(issues)} 個問題")
            else:
                if subdefs_count > 0:
                    print(f"✅ {filename}: {subdefs_count} 個 subDefinitions 結構正確")
                else:
                    print(f"⏭️  {filename}: 無 subDefinitions")
            
            total_files += 1
            
        except json.JSONDecodeError as e:
            print(f"❌ {filename}: JSON 解析錯誤 - {str(e)}")
        except Exception as e:
            print(f"❌ {filename}: 錯誤 - {str(e)}")
    
    # 輸出總結
    print("\n" + "="*60)
    print("驗證完成！")
    print(f"總共驗證: {total_files} 個檔案")
    print(f"總共檢查: {total_subdefs} 個 subDefinitions")
    
    if missing_files:
        print(f"\n⚠️  找不到的檔案 ({len(missing_files)}):")
        for f in missing_files:
            print(f"  - {f}")
    
    if all_issues:
        print(f"\n❌ 發現問題 ({len(all_issues)}):")
        for issue in all_issues:
            print(f"  - {issue['file']}: definition seq={issue['definition_seq']}, "
                  f"subdefinition seq={issue['subdefinition_seq']}: {issue['problem']}")
    else:
        print("\n✅ 所有檔案的 subDefinitions 結構都正確！")
    
    print("="*60)

if __name__ == "__main__":
    main()
