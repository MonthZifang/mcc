//MCCScript 1.0
var f=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance; var t=typeof(MinecraftClient.Scripting.ChatBot); object? mc=null; object cur=MCC;
for(int i=0;i<6&&mc==null;i++){var m=t.GetField("master",f)?.GetValue(cur);if(m!=null){cur=m;continue;}mc=t.GetField("_handler",f)?.GetValue(cur);}
var get=mc!.GetType().GetMethod("GetCurrentLocation")!;var upd=mc.GetType().GetMethod("UpdateLocation",new[]{typeof(MinecraftClient.Mapping.Location),typeof(bool)})!;var send=mc.GetType().GetMethod("SendLocationUpdate")!;
var start=(MinecraftClient.Mapping.Location)get.Invoke(mc,null)!; MCC.LogToConsole("start="+start.X+","+start.Z);
for(int i=1;i<=5;i++){var p=(MinecraftClient.Mapping.Location)get.Invoke(mc,null)!;var n=new MinecraftClient.Mapping.Location(p.X+0.2,p.Y,p.Z);upd.Invoke(mc,new object[]{n,false});send.Invoke(mc,null);Thread.Sleep(250);}
var end=(MinecraftClient.Mapping.Location)get.Invoke(mc,null)!;MCC.LogToConsole("end="+end.X+","+end.Z);return "ok";
