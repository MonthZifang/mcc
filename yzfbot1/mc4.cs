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
// left click slot 0 = take craft result
var r = dwa!.Invoke(mc, new object[]{ 0, 0, 0 });
MCC.LogToConsole("takeResult=" + r);
Thread.Sleep(800);
return "ok";
