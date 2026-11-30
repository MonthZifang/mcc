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
var useItem = ptype.GetMethod("SendUseItem");
MCC.LogToConsole("SendUseItem params=" + string.Join(",", System.Array.ConvertAll(useItem!.GetParameters(), p=>p.ParameterType.Name)));
var place = ptype.GetMethod("SendPlayerBlockPlacement");

// try SendPlayerBlockPlacement with face values 0..5 at the bench
foreach (var y in new[]{160,159,161})
 foreach (var f in new[]{0,1,2,3,4,5})
 {
    var tgt = new MinecraftClient.Mapping.Location(793, y, 3724);
    object faceEnum = System.Enum.ToObject(typeof(MinecraftClient.Mapping.Direction), f);
    try {
        var r = place!.Invoke(proto, new object[]{ 0, tgt, faceEnum, 0 });
        var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
        MCC.LogToConsole("y=" + y + " f=" + f + " -> " + r + " inv=" + invs.Count);
        if (invs.Count > 1) { return "OPENED y=" + y + " f=" + f; }
    } catch (Exception ex) { MCC.LogToConsole("err y=" + y + " f=" + f + " " + ex.InnerException?.Message); }
    Thread.Sleep(300);
 }
return "none";
