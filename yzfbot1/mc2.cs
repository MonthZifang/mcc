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
// cursor currently holds 63 bones. Put back into empty slot 39 (free inventory slot)
var r = dwa!.Invoke(mc, new object[]{ 0, 39, 0 });
MCC.LogToConsole("putback39=" + r);
Thread.Sleep(600);
return "ok";
