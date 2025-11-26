"""
報表清單管理工具
用於管理報表 ID、類別、資料庫視圖、ViewModel 的對應關係
"""

import json
import os
from typing import Dict, List
from dataclasses import dataclass, asdict


@dataclass
class ReportMapping:
    """報表對應資料"""
    report_id: str          # 報表 ID (如: StatStudent)
    category: str           # 報表類別 (如: 學生類)
    db_view: str           # 資料庫視圖名稱
    view_model: str        # ViewModel 類別名稱
    view_model_path: str   # ViewModel 檔案路徑
    description: str       # 報表說明
    
    def to_dict(self):
        """轉換為字典"""
        return asdict(self)


class ReportRegistry:
    """報表清單註冊表"""
    
    def __init__(self, json_path: str = "報表清單.json"):
        self.json_path = json_path
        self.reports: Dict[str, ReportMapping] = {}
        self.load()
    
    def load(self):
        """載入報表清單"""
        if os.path.exists(self.json_path):
            with open(self.json_path, 'r', encoding='utf-8') as f:
                data = json.load(f)
                for item in data:
                    mapping = ReportMapping(**item)
                    self.reports[mapping.report_id] = mapping
            print(f"✅ 已載入 {len(self.reports)} 個報表定義")
        else:
            print(f"⚠️  報表清單檔案不存在，將建立新檔案: {self.json_path}")
    
    def save(self):
        """儲存報表清單"""
        data = [report.to_dict() for report in self.reports.values()]
        
        with open(self.json_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=2)
        
        print(f"✅ 已儲存 {len(self.reports)} 個報表定義到 {self.json_path}")
    
    def add(self, mapping: ReportMapping):
        """新增報表對應"""
        self.reports[mapping.report_id] = mapping
        print(f"✅ 已新增報表: {mapping.report_id}")
    
    def get(self, report_id: str) -> ReportMapping:
        """取得報表對應"""
        return self.reports.get(report_id)
    
    def list_all(self):
        """列出所有報表"""
        if not self.reports:
            print("目前沒有任何報表定義")
            return
        
        print(f"\n{'='*80}")
        print(f"報表清單 (共 {len(self.reports)} 個)")
        print(f"{'='*80}\n")
        
        for report_id, mapping in sorted(self.reports.items()):
            print(f"📋 {mapping.report_id}")
            print(f"   類別: {mapping.category}")
            print(f"   視圖: {mapping.db_view}")
            print(f"   ViewModel: {mapping.view_model}")
            print(f"   說明: {mapping.description}")
            print()
    
    def list_by_category(self, category: str):
        """依類別列出報表"""
        filtered = {k: v for k, v in self.reports.items() if v.category == category}
        
        if not filtered:
            print(f"⚠️  找不到類別為 '{category}' 的報表")
            return
        
        print(f"\n{'='*80}")
        print(f"報表清單 - {category} (共 {len(filtered)} 個)")
        print(f"{'='*80}\n")
        
        for report_id, mapping in sorted(filtered.items()):
            print(f"📋 {mapping.report_id}")
            print(f"   視圖: {mapping.db_view}")
            print(f"   ViewModel: {mapping.view_model}")
            print(f"   說明: {mapping.description}")
            print()


def initialize_default_mappings():
    """初始化預設報表對應"""
    registry = ReportRegistry()
    
    # 學生類報表
    student_reports = [
        ReportMapping(
            report_id="StatStudent",
            category="學生類",
            db_view="OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW",
            view_model="StatStudentViewModel",
            view_model_path="IP_Web.Domain.Student/ServiceLayer/ViewModel/StatStudentViewModel.cs",
            description="學1-1.正式學籍在學學生人數-以「系(所)」統計"
        ),
        ReportMapping(
            report_id="StatGraduateStudent",
            category="學生類",
            db_view="OPENDATA_STAT_GRADUATE_STUDENT_REPORT_VIEW",
            view_model="StatGraduateStudentViewModel",
            view_model_path="IP_Web.Domain.Student/ServiceLayer/ViewModel/StatGraduateStudentViewModel.cs",
            description="學2-1.應屆畢業生人數-以「系(所)」統計"
        ),
        ReportMapping(
            report_id="StatUniversityStudent",
            category="學生類",
            db_view="OPENDATA_STAT_UNIVERSITY_STUDENT_REPORT_VIEW",
            view_model="StatUniversityStudentViewModel",
            view_model_path="IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversityStudentViewModel.cs",
            description="學3-1.正式學籍在學學生人數-以「校」統計"
        ),
    ]
    
    # 教職類報表
    teacher_reports = [
        ReportMapping(
            report_id="StatTeacher",
            category="教職類",
            db_view="OPENDATA_STAT_TEACHER_REPORT_VIEW",
            view_model="StatTeacherViewModel",
            view_model_path="IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatTeacherViewModel.cs",
            description="教1-1.專任教師人數-以「系(所)」統計"
        ),
    ]
    
    # 校務類報表
    school_reports = [
        ReportMapping(
            report_id="StatLibary",
            category="校務類",
            db_view="OPENDATA_STAT_LIBARY_REPORT_VIEW",
            view_model="StatLibaryViewModel",
            view_model_path="IP_Web.Domain.School/ServiceLayer/ViewModel/StatLibaryViewModel.cs",
            description="校1-1.圖書館藏書統計"
        ),
    ]
    
    # 新增所有報表
    all_reports = student_reports + teacher_reports + school_reports
    
    for mapping in all_reports:
        registry.add(mapping)
    
    registry.save()
    registry.list_all()
    
    return registry


def interactive_add():
    """互動式新增報表"""
    registry = ReportRegistry()
    
    print("\n" + "="*80)
    print("新增報表對應")
    print("="*80 + "\n")
    
    report_id = input("報表 ID (如: StatStudent): ").strip()
    if not report_id:
        print("❌ 報表 ID 不能為空")
        return
    
    if registry.get(report_id):
        print(f"⚠️  報表 {report_id} 已存在，是否要覆蓋？(y/n): ", end="")
        if input().strip().lower() != 'y':
            print("已取消")
            return
    
    category = input("報表類別 (如: 學生類): ").strip()
    db_view = input("資料庫視圖名稱: ").strip()
    view_model = input("ViewModel 類別名稱: ").strip()
    view_model_path = input("ViewModel 檔案路徑: ").strip()
    description = input("報表說明: ").strip()
    
    mapping = ReportMapping(
        report_id=report_id,
        category=category,
        db_view=db_view,
        view_model=view_model,
        view_model_path=view_model_path,
        description=description
    )
    
    registry.add(mapping)
    registry.save()
    
    print(f"\n✅ 報表 {report_id} 已成功新增！")


def main():
    """主程式"""
    import sys
    
    if len(sys.argv) < 2:
        print("使用方式:")
        print("  python 報表清單.py init          # 初始化預設報表清單")
        print("  python 報表清單.py list          # 列出所有報表")
        print("  python 報表清單.py list [類別]   # 列出指定類別報表")
        print("  python 報表清單.py add           # 互動式新增報表")
        print("  python 報表清單.py get [報表ID]  # 查詢報表資訊")
        return
    
    command = sys.argv[1]
    
    if command == "init":
        initialize_default_mappings()
    
    elif command == "list":
        registry = ReportRegistry()
        if len(sys.argv) > 2:
            category = sys.argv[2]
            registry.list_by_category(category)
        else:
            registry.list_all()
    
    elif command == "add":
        interactive_add()
    
    elif command == "get":
        if len(sys.argv) < 3:
            print("❌ 請指定報表 ID")
            return
        
        report_id = sys.argv[2]
        registry = ReportRegistry()
        mapping = registry.get(report_id)
        
        if not mapping:
            print(f"❌ 找不到報表: {report_id}")
            return
        
        print(f"\n📋 報表資訊: {mapping.report_id}")
        print(f"{'='*80}")
        print(f"類別: {mapping.category}")
        print(f"視圖: {mapping.db_view}")
        print(f"ViewModel: {mapping.view_model}")
        print(f"路徑: {mapping.view_model_path}")
        print(f"說明: {mapping.description}")
        print()
    
    else:
        print(f"❌ 未知命令: {command}")


if __name__ == "__main__":
    main()
