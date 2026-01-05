# Developer Quick Start Guide

## Getting Started in 5 Minutes

This guide helps you quickly understand and work with the ReportProcessor and FormConfigurator architectures.

**Prerequisites:** Basic understanding of C#, Strategy Pattern, and Windows Forms

---

## Quick Reference

### I need to...

**Add a new simple report (no dependencies)**
1. Create `MyReportProcessor.cs` in `Processors/` folder
2. Copy simple processor template (see below)
3. Fill in ReportType, FormName, and ProcessInternal
4. Build - it's automatically registered!

**Add a complex report (with dependencies)**
1. Create `MyReportProcessor.cs` in `Processors/` folder
2. Copy complex processor template (see below)
3. Add dependencies to constructor
4. Add registration in `ReportProcessorConfiguration.cs`
5. Build and test

**Add a simple form configuration (title only)**
1. Create `MyConfigurator.cs` in `Configurators/` folder
2. Copy simple configurator template (see below)
3. Fill in ReportType and FormTitle
4. Add registration in `FormConfiguratorConfiguration.cs`
5. Build

**Add a complex form configuration (with ComboBoxes)**
1. Create `MyConfigurator.cs` in `Configurators/` folder
2. Copy complex configurator template (see below)
3. Override `ConfigureControls(container, context)`
4. Add ComboBox setup code
5. Add registration in `FormConfiguratorConfiguration.cs`
6. Build and test

---

## Templates

### Simple Processor Template

```csharp
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MyReportProcessor : ReportProcessorBase
    {
        public override string ReportType => "MY_REPORT_TYPE";
        public override string FormName => "我的報表名稱";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMyReport
            {
                DynamicArgList = dynamicArgList
            };
            form.ProcessSummary();
        }
    }
}
```

**That's it! No registration needed - it's automatic.**

---

### Complex Processor Template

```csharp
using ImportExcel.Interface;
using ImportExcel.ReportProcessing;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MyComplexReportProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly Agent_Conn _agentConnection;

        public MyComplexReportProcessor(
            IUniversityQueryService university,
            Agent_Conn agentConnection)
        {
            _university = university;
            _agentConnection = agentConnection;
        }

        public override string ReportType => "MY_COMPLEX_REPORT";
        public override string FormName => "我的複雜報表";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMyComplexReport(_university, _agentConnection);
            form.ProcessSummary();
        }
    }
}
```

**Registration required** - Add to `ReportProcessorConfiguration.RegisterAllProcessors()`:

```csharp
factory.Register("MY_COMPLEX_REPORT", () =>
    new MyComplexReportProcessor(university, agentConnection));
```

---

### Simple Configurator Template

```csharp
using ImportExcel.ReportProcessing;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class MyConfigurator : FormConfiguratorBase
    {
        public override string ReportType => "MY_REPORT_TYPE";
        public override string FormTitle => "我的報表標題";
    }
}
```

**Registration required** - Add to `FormConfiguratorConfiguration.RegisterAllConfigurators()`:

```csharp
factory.Register<MyConfigurator>("MY_REPORT_TYPE");
```

---

### Complex Configurator Template

```csharp
using ImportExcel.ReportProcessing;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class MyComplexConfigurator : FormConfiguratorBase
    {
        public override string ReportType => "MY_COMPLEX_REPORT";
        public override string FormTitle => "我的複雜報表";

        public override void ConfigureControls(
            GroupBox container,
            FormConfigurationContext context)
        {
            // Validate context
            if (context?.AgentConnection == null ||
                context.SelectionChangedHandler == null)
                return;

            // Create ComboBox
            ComboBox myCombo = new ComboBox();

            // Query database
            string sql = @"SELECT * FROM SSYS_COMBOBOX_LIST
                          WHERE DATA_TYPE='MY_TYPE' AND ACTIVE='Y'";
            DataTable dt = context.AgentConnection.GetDataReader(sql, "");

            // Configure ComboBox
            myCombo.DataSource = dt;
            myCombo.DisplayMember = "DATA_NAME";
            myCombo.ValueMember = "DATA_ID";
            myCombo.SelectedIndex = -1;
            myCombo.Location = new System.Drawing.Point(10, 30);
            myCombo.SelectedIndexChanged += context.SelectionChangedHandler;

            // Add to container
            container.Controls.Add(myCombo);
        }
    }
}
```

**Registration required** - Add to `FormConfiguratorConfiguration.RegisterAllConfigurators()`:

```csharp
factory.Register<MyComplexConfigurator>("MY_COMPLEX_REPORT");
```

---

## Common Patterns

### Adding Validation

Override `ValidateArguments()` in your processor:

```csharp
protected override Result ValidateArguments(Dictionary<string, string> dynamicArgList)
{
    // Call base validation first
    var baseResult = base.ValidateArguments(dynamicArgList);
    if (!baseResult.Success)
        return baseResult;

    // Custom validation
    if (!dynamicArgList.ContainsKey("Year"))
        return Result.Fail("必須選擇年度");

    return Result.Ok();
}
```

### Adding Multiple ComboBoxes

Just repeat the ComboBox pattern with different Y positions:

```csharp
// First ComboBox at Y=30
ComboBox combo1 = new ComboBox();
// ... configure ...
combo1.Location = new System.Drawing.Point(10, 30);
container.Controls.Add(combo1);

// Second ComboBox at Y=60
ComboBox combo2 = new ComboBox();
// ... configure ...
combo2.Location = new System.Drawing.Point(10, 60);
container.Controls.Add(combo2);
```

### Using Different Data Sources

For gender ComboBox:

```csharp
ComboBox genderCombo = new ComboBox();
GenderCombo genderData = new GenderCombo();
genderData.Binding("", genderCombo, "IDNAME", "VALUE", -1, "請選擇");
genderCombo.Location = new System.Drawing.Point(10, 60);
genderCombo.SelectedIndexChanged += context.SelectionChangedHandler;
container.Controls.Add(genderCombo);
```

---

## Checklist

### Before You Start
- [ ] Identified report type identifier (e.g., "HRS14", "SIRD_STUDY_SITUATION")
- [ ] Know if processor needs dependencies (check form constructor)
- [ ] Know if configurator needs ComboBoxes (check old ShowFormName switch)
- [ ] Have localized Chinese names ready

### After Creating Processor
- [ ] Processor inherits from `ReportProcessorBase`
- [ ] Implemented three abstract members
- [ ] If complex: Dependencies in constructor
- [ ] If complex: Added registration
- [ ] Builds without errors
- [ ] Tested with actual report

### After Creating Configurator
- [ ] Configurator inherits from `FormConfiguratorBase`
- [ ] Implemented ReportType and FormTitle
- [ ] If complex: Overrode ConfigureControls with context
- [ ] If complex: Validated context properties
- [ ] Added registration
- [ ] Builds without errors
- [ ] Form displays correctly

---

## Finding Examples

### Simple Processor Examples
Look at: `ImportExcel/ReportProcessing/Processors/`
- `AccountingBalanceSheetProcessor.cs`
- `MoeTuitionRemissionProcessor.cs`
- `StatStudentRetentionRateProcessor.cs`

### Complex Processor Examples
Look at:
- `SirdJointDualDegreeStudentsStatisticsProcessor.cs` (4 dependencies)
- `MoeTuitionFeeStandardProcessor.cs` (1 dependency)
- `StudbStudentStatisticsProcessor.cs` (2 dependencies)

### Simple Configurator Examples
Look at: `ImportExcel/ReportProcessing/Configurators/`
- `HrsSv1Configurator.cs`
- `Hrs1Configurator.cs`
- `Hrf1Configurator.cs`

### Complex Configurator Examples
Look at:
- `Hrs14Configurator.cs` (2 ComboBoxes)
- `Hrs2Configurator.cs` (1 ComboBox)
- `Hrr8Configurator.cs` (1 ComboBox)

---

## Troubleshooting

### Processor Not Found
**Problem:** "未註冊處理器: MY_REPORT"

**Solutions:**
1. Check ReportType matches exactly (case-sensitive)
2. For simple processors: Rebuild solution (auto-discovery runs at startup)
3. For complex processors: Check registration in ReportProcessorConfiguration
4. Verify processor is in correct namespace: `ImportExcel.ReportProcessing.Processors`

### Configurator Not Found
**Problem:** Form shows "整合平台匯入作業" instead of custom title

**Solutions:**
1. Check ReportType matches processor ReportType exactly
2. Check registration in FormConfiguratorConfiguration
3. Verify configurator is in correct namespace: `ImportExcel.ReportProcessing.Configurators`

### ComboBox Not Showing
**Problem:** Complex configurator doesn't display controls

**Solutions:**
1. Check context validation - must not return early
2. Verify context.AgentConnection is not null
3. Check SQL query returns data
4. Verify ComboBox added to container
5. Check Y position doesn't go off screen

### Compilation Errors
**Problem:** Build fails after adding processor/configurator

**Solutions:**
1. Check using statements (namespace imports)
2. Verify inheritance from correct base class
3. Check all abstract members implemented
4. For complex processors: Verify dependency types match

---

## Getting Help

**Documentation:**
- Architecture: `Architecture-Overview.md`
- Requirements: `ReportProcessor-Requirements.md`, `FormConfigurator-Requirements.md`
- YAML Specs: `Domain/Services/*.yaml` (for AI code generation)

**Examples:**
- 114 working processor examples in `Processors/` folder
- 26 working configurator examples in `Configurators/` folder

**Phase Documentation:**
- `ImportExcel/ReportProcessing/PHASE2_PROCESSORS_COMPLETE.md`
- `ImportExcel/ReportProcessing/PHASE3_CONFIGURATORS_COMPLETE.md`
- `ImportExcel/ReportProcessing/PHASE5_CLEANUP_COMPLETE.md`

---

**You're ready to go! Start with a simple processor to get familiar with the pattern, then move to complex cases.**
