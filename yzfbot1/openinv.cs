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
var ptype = proto!.GetType();

// list methods that mention window/container/inventory
foreach (var m in ptype.GetMethods())
{
    var n = m.Name;
    if (n.Contains("Window") || n.Contains("Container") || n.Contains("Inventory") || n.Contains("Recipe") || n.Contains("Click"))
        MCC.LogToConsole("M " + n + "(" + string.Join(",", System.Array.ConvertAll(m.GetParameters(), p=>p.ParameterType.Name)) + ")");
}
return "ok";
