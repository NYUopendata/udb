using Infrastructure.Seed.DataPipeline;
using Infrastructure.Contract.Pipeline;
using System.Reflection;
foreach(var assembly in new[]{typeof(TrackedPipelineExecutor).Assembly,typeof(IStage<,>).Assembly})
foreach(var t in assembly.GetTypes().Where(t=>t.IsPublic && (t.Namespace=="Infrastructure.Seed.DataPipeline" || t.Namespace=="Infrastructure.Contract.Pipeline"))) {
 Console.WriteLine(t.ToString());
 foreach(var i in t.GetInterfaces())Console.WriteLine("  interface: "+i);
 foreach(var m in t.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly))Console.WriteLine("  "+m);
}
