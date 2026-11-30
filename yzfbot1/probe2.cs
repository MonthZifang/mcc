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
// player inventory contents
var gi = mc!.GetType().GetMethod("GetInventory");
var inv = gi!.Invoke(mc, new object[] { 0 });
if (inv == null) { MCC.LogToConsole("inv0=NULL"); return "no"; }
var itemsProp = inv.GetType().GetProperty("Items");
var items = (System.Collections.IDictionary)itemsProp!.GetValue(inv)!;
MCC.LogToConsole("inv0 slots=" + items.Count);
foreach (System.Collections.DictionaryEntry e in items)
{
    var it = e.Value;
    var t = it.GetType().GetProperty("Type")!.GetValue(it);
    var c = it.GetType().GetProperty("Count")!.GetValue(it);
    MCC.LogToConsole("SLOT " + e.Key + " = " + t + " x" + c);
}
// position + current slot
var loc = mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null);
MCC.LogToConsole("loc=" + loc);
var cs = mc.GetType().GetMethod("GetCurrentSlot")!.Invoke(mc, null);
MCC.LogToConsole("curSlot=" + cs);
return "ok";
