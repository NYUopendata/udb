using IPWeb.Ulist.Cli;
using var stop=new CancellationTokenSource();
ConsoleCancelEventHandler cancel=(_,e)=>{e.Cancel=true;stop.Cancel();};
if(args.Length>0&&args[0]=="expertise-review")Console.CancelKeyPress+=cancel;
try{return await CliEntrypoint.RunAsync(args,Console.Out,Console.Error,stop.Token);}
finally{Console.CancelKeyPress-=cancel;}
