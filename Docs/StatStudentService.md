# StatStudentService

- 表冊名稱 學1-1.正式學籍在學學生人數-以「系(所)」統計

- Controller
:::code language="csharp" source="../slnOpenInfo/Controllers/Report/Student/StatStudentController.cs" range="20-20":::

- filter cshtml
:::code language="razor" source="../slnOpenInfo/Views/Report/Student/_PartialStatStudentFilter.cshtml" range="1-10":::

- list cshtml
:::code language="razor" source="../slnOpenInfo/Views/Report/Student/_PartialStatStudentList.cshtml" range="1-10":::


- service
:::code language="csharp" source="../IP_Web.Domain.Student/ServiceLayer/StatStudentService.cs" range="19-19":::

- view model
:::code language="csharp" source="../IP_Web.Domain.Student/ServiceLayer/ViewModel/StatStudentViewModel.cs" range="11-11":::

- page parameter
:::code language="csharp" source="../IP_Web.Domain.Student/ServiceLayer/PageParameter/StudentParameterRequest.cs" range="9-9":::

- stat definition
:::code language="csharp" source="../IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatStudentDefinitionCollection.cs" range="11-11":::


- tourCard
:::code language="csharp" source="../IP_Web.Domain.Student/ServiceLayer/ToruCard/StatStudentCardModel.cs" range="11":::