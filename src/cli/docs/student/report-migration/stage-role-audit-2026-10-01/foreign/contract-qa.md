# 境外生role／QA（填充前）

既有Seed支持單source或三profilecollection，Shape15/8/10、optional gender/total省列、單combined plan/Commit保持。Root cause→observable tests：

| Gap | Contract action | Formal red / controls |
|---|---|---|
| public ValueParser只1business使用者／Headerbuilder两source使用者 | private Apply grammar；internal既有headerutility with immutable descriptor | technical guard不暴露public business parser/source utility；原alias/unknown profile controls通过ValidateAPI |
| Required cell位置在Rules | 六common required位置Validate且保原MissingRequiredHeader／structural-first | 直接Stage六位置缺口；實檔late空profile Validate failed、零business lookup（Reader原有PadOrTrim保留，缺值仍Rules）；optional缺值仍Rules/Shape省列 |
| Rules percent先round、G/DataType先target映射／Prepare再round | 原parsed domain value；Shape owns 15/8/10、target grade/type、round2及容量；Preparetechnical | Rule1.235留原值、Shape1.24及负中点；RulegraduateGrade-／ShapeG；domain無targetDataType技術guard；Prepareinjecttypedpercent不改 |
| migration擅加非負／Count overflow exception／sum wrap | 原legacy有號数值、Int32上下限与structuredInvalidCount、数学Int64sum | ±Int32界、negativecount/percent、overflow逐row聚合、total-null巨大sum合法/有total錯回数学sum |
| Rules target stringmax20/100与DDL12/50/100不符 | Shape基於實際25schema欄max／no truncate | 12/50/100合法/多一拒絕、CLASS21/100可通过、lateShape零Prepare/Commit、rawgrade191、不NFKC |
| legacy unsorted first vs新增ORDER | 原TOP1 ACTIVEyearsem noORDER readonly QueryDTO | exact SQL/params guard、missing/unavailable原error與zero persistence；queryports无扩充 |
| uncheckedallocatedhex−1 | wide−1checkedInt/nonnegative原transaction全materialize | key0/2147483649/FFFFFFFF/lateoverflowred；key1/101/2147483648、lateDataTablelengthcontrols |

GWT行為由上述 observable case命名；visibility/typed-model/SQL為technical guard，禁止file-existence或反射private parser測試。既有parser scientific-case改經Rules＋Shape保最後0.07 assertion；alias案例改經Validate public boundary且保所有index assertion，不降低涵盖。

Guardrails全核：multipleprofiles同table单boundary apply（3sheet acceptance bundle明示fixturepackaging、全lexical无cell编辑、原ReadAll，不新增publicworkflow；singleprofile原独立request）／三profilerawheader3/4/4→normalized27/25/26 apply精确sourcepins／原optional counts及summary policyapply／source數字原文本/年级191/scientificpercent apply／subtotal仅原existingdomaininvariant、工具加wholecell+numeric sums／NFKC skip原exacttext，不增加presentationtransforms／summaryskip单table15/8/10／queryreadDTO现有保留并修legacyorder／schema25allfields/nullable/UTF16 apply／wholeJSON488766/twoDB977532/113buckets/countpercent apply／actualBulk及missingrefs/lateallocator/lateShapefailure原transaction apply／realreferences NOT_RUN。

Scope不新增stage/engine/interface/DTOcopy、helper是否必要按实际caller：business1caller私有、sourceheader2caller internalshared immutablegrammar、providerDataTable/factory为原port技术adapter合法。数值signed修复依据legacy int.Parse与decimal.Parse接受负号，不把示例数据非负当未经声明业务限制。严格源解析失败仍fail；signed percent不施0..100cap。当前源grammar oracle限定固定3hash/固定tokenprofile，不冒称通用culture/parser。Before已完整PASS：45378源／wholeJSON488766／兩實際DB輪977532／25schema/probe/allfields/113buckets與COUNT/PERCENTsums/SEQ；5工具反例PASS。独立designQA PASS后才formalcompiledred/填充。

Reviewer建議已補：DecimalMax負號targetcapacity、negative mathematical TotalMismatch、matching負gender總計、原year0/-1/学年度suffix controls與兩resolvedkeys容量，正式draft以實際TRXcase計數為準。
