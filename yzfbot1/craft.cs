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
var proto = mc!.GetType().GetField("handler", flags)!.GetValue(mc);
var m = proto!.GetType().GetMethod("SendPlaceRecipe");
MCC.LogToConsole("SendPlaceRecipe=" + (m == null ? "NOTFOUND" : "OK"));
if (m != null)
{
    foreach (var p in m.GetParameters())
        MCC.LogToConsole("  param " + p.Name + " : " + p.ParameterType.Name);
    // recipe 123 = Bone Meal ; windowId 0 = player inventory
    var r = m.Invoke(proto, new object[]{ 0, "123", true });
    MCC.LogToConsole("placeRecipe(123,makeAll)=" + r);
}
return "ok";
