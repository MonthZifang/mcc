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
// pick 1 bone from slot 37 (right click = take half? no, right click takes 1)
// Actually right-click on a slot picks up HALF. To place exactly 1, use right-click on dest.
var a = dwa!.Invoke(mc, new object[]{ 0, 37, 0 });  // left pickup stack
MCC.LogToConsole("pickup37=" + a);
Thread.Sleep(500);
var b = dwa!.Invoke(mc, new object[]{ 0, 2, 1 });   // right place 1
MCC.LogToConsole("place2=" + b);
Thread.Sleep(500);
var c = dwa!.Invoke(mc, new object[]{ 0, 40, 0 });  // put rest back
MCC.LogToConsole("putback40=" + c);
Thread.Sleep(800);
return "ok";
