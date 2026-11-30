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
var place = proto!.GetType().GetMethod("SendPlayerBlockPlacement");
// try all faces on the real table position
var tgt = new MinecraftClient.Mapping.Location(790, 159, 3724);
foreach (var f in new[]{0,1,2,3,4,5})
{
   object face = System.Enum.ToObject(typeof(MinecraftClient.Mapping.Direction), f);
   try {
     var r = place!.Invoke(proto, new object[]{ 0, tgt, face, 0 });
     var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
     MCC.LogToConsole("face" + f + " -> " + r + " invCount=" + invs.Count);
     if (invs.Count > 1) { MCC.LogToConsole("OPENED!"); return "opened"; }
   } catch (Exception ex) { MCC.LogToConsole("face" + f + " ERR " + ex.InnerException?.Message); }
   Thread.Sleep(400);
}
return "none";
