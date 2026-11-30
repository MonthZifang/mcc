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
MCC.LogToConsole("DoWindowAction=" + (dwa==null?"NOTFOUND":"OK"));
// WindowActionType.LeftClick = 0
foreach (var row in new[]{"25","24","26","39"})
{
   var r = dwa!.Invoke(mc, new object[]{ 3, System.Convert.ToInt32(row), 0 });
   MCC.LogToConsole("click " + row + " -> " + r);
   Thread.Sleep(700);
}
return "ok";
