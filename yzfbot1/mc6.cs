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
// WindowActionType.ShiftClick = 3  -> shift-click craft result into inventory
for (int i = 0; i < 4; i++)
{
    var r = dwa!.Invoke(mc, new object[]{ 0, 0, 3 });
    MCC.LogToConsole("shiftResult#" + i + "=" + r);
    Thread.Sleep(700);
}
return "ok";
