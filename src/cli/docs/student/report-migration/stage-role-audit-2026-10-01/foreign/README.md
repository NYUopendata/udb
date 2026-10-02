# STAT境外生角色審查

沿用原泛型Seed七階段。三profiles可透過原ReadAll在同一個request形成單plan與transaction。

```mermaid
flowchart LR
 R[Read Effect：在學／畢業國別／年級國別] --> V[Validate Pure：headers／資料結構]
 V --> A[Apply Effect：private原source parse／業務subtotal／readonly lookup]
 A --> S[Shape Pure：15／8／10展開／G與DataType／round2／容量]
 S --> P[Prepare Pure：技術keys／audit] --> C[Commit Effect：wide checked key−1／原transaction] --> O[Project Pure]
 A -.-> Q[既有readonly DTO／QueryService]
 classDef fixed fill:#d1fae5,stroke:#059669
 class V,A,S,P,C,Q fixed
```

Public ValueParser只一個business使用者，收回Apply private；原HeaderMapBuilder因Reader與Validate共享aliasgrammar保留internal immutable descriptor，沒有新增public helper、編排入口或Seed能力。六common位置在Validate；原Reader補齊寬度保持，實檔缺值仍Rules檢查。Rules只存來源grade／parsed percent及counts；Shape才映射G／DataType、原15/8/10及optional省列、Round2AwayFromZero／signeddecimal10,2與真實12/50/100/grade3字串容量，Prepare不round。Legacy接受有號counts／percent，移除migration未授權非負限制，保原Year signed、science percent、comma/%及integral decimalcount；越界structuredInvalidCount，subtotalInt64避免wrap，有total才比較，total缺省不新增sum限制。沒有NFKC／truncate或0..100cap。

Master原TOP1 ACTIVEyearsem無排序，移除新增ORDER，原readonlyDTO/resolver及error mapping不變；恢復first-row政策不宣稱多activekey順序穩定。adapter private技術hexkey以wide−1checkedInt32／nonnegative，原DataTable全materialize先於Bulk，合法keys1..2147483648，沒有MAXrepair。Roslyn Apply.queryCalls空因原method-group→Func delegate，人工核Resolver dispatch仍Effect，不能把空列表解讀為無lookup。

學3-1~4 9642、學3-5 6612、學3-7 29124來源，全45378 lexical保持；歷史raw與現raw整本SHA不同，三來源矩陣直接逐格EXACT，兩版本hash獨立保留。三normalized sheets的合併只為明示驗收fixture，cells/header/pins精確；原ReadAll即可承接，沒有改runtime preprocessor。Production三個分開request各自transaction，不把combined fixture宣稱三命令原子性。

64compiled＝46Assertred＋18controls→fill→必要build／freshRoslyn3compile0err、學生26/182／會計11/77、wrapper4原合法identity→獨立architecture/toolPASS→CLI1447／Python162／fullbuild0w0e→完整same-source驗收。Unit86與integration16包含lateShape兩案例／lateemptyprofile零lookup，皆無Prepare／Commit。

Before及after各wholeJSON488766（144630／52896／291240），各兩實際DB輪977532，全25schema/model/DataTable/probe／DBfields／113COUNT+PERCENT分組／key與SEQ977532 PASS。JSON前後完整target/schema/SYS_SEQ unchanged。8實际negative以原三profile各一列衍生檔驗證：真BulkCHECK、missingSchool／Master、unavailableMaster、真lateallocatoroverflow、invalidYear、lateShape容量、lateemptyprofile；完整三hash保持，臨時SEQ2147483647比較同fixture後還原977532，完整school150/master1恢復且CHECK0。

[QA](contract-qa.md)、[sourcepins](source-manifests.json)、[versionparity](source-version-parity.json)、[bundle](bundle-provenance.json)、[red](compiled-red.json)、[acceptance](acceptance-facts.json)、[schema](schema-facts.json)、[validation](validation-facts.json)。[verify-acceptance.py](verify-acceptance.py)涵完整來源／JSON／兩輪DB與25欄；[capture-db.py](capture-db.py)唯讀streaming JSONL重查。Oracle限pin來源token grammar，不稱通用parser／culture；5反例通過。正式reference NOT_RUN，Linux完整legacy沿既有COE未跑，STUDB三pipeline本輪待審。
