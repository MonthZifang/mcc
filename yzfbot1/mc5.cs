//MCCScript 1.0
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var cbType = typeof(MinecraftClient.Scripting.ChatBot);
object? mc = null; object cur = MCC;
for (int i = 0; i < 6 && mc == null; i++)
{
    var mval = cbType.GetField("master", flags)?.GetValue(cur);
    if (mval != null) { cur = mval; continue; }
    mc = cbType.GetField("_handler", flags)?.GetValue(cur);
}
var dwa = mc!.GetType().GetMethod("DoWindowAction");
// grab 64 bones from slot 37, right-place 1 into grid slot 1 and slot 2, put rest back
var a = dwa!.Invoke(mc, new object[]{ 0, 37, 0 }); MCC.LogToConsole("pickup37=" + a); Thread.Sleep(400);
var b = dwa!.Invoke(mc, new object[]{ 0, 1, 1 });  MCC.LogToConsole("grid1=" + b);    Thread.Sleep(400);
var c = dwa!.Invoke(mc, new object[]{ 0, 2, 1 });  MCC.LogToConsole("grid2=" + c);    Thread.Sleep(400);
var d = dwa!.Invoke(mc, new object[]{ 0, 41, 0 }); MCC.LogToConsole("rest41=" + d);   Thread.Sleep(900);
return "ok";
