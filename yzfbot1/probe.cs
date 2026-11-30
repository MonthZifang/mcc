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

// entity id of self
var peid = mc.GetType().GetProperty("GetPlayerEntityID")?.GetValue(mc)
        ?? mc.GetType().GetMethod("GetPlayerEntityID")?.Invoke(mc, null);
MCC.LogToConsole("selfEntityId=" + peid);

var sea = proto!.GetType().GetMethod("SendEntityAction");
MCC.LogToConsole("SendEntityAction=" + (sea == null ? "NOTFOUND" : "OK"));
if (sea != null && peid != null)
{
    // 0=start sneak? protocol: 0 start sneak,1 stop sneak,3 start sprint...
    var r0 = sea.Invoke(proto, new object[] { System.Convert.ToInt32(peid), 0 });
    MCC.LogToConsole("SneakAction0=" + r0);
}

var getInvs = mc.GetType().GetMethod("GetInventories");
var invs = (System.Collections.IDictionary)getInvs!.Invoke(mc, null)!;
MCC.LogToConsole("invCount=" + invs.Count);
foreach (System.Collections.DictionaryEntry e in invs)
    MCC.LogToConsole("INV " + e.Key + " :: " + e.Value.GetType().GetProperty("Title")!.GetValue(e.Value));
return "ok";
