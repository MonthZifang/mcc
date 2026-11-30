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
var dwa = mc.GetType().GetMethod("DoWindowAction");
// WindowActionType: LeftClick=0 RightClick=1 ShiftClick=3 (via enum values)
MCC.LogToConsole("DoWindowAction=" + (dwa != null));
// player inventory windowId is 0. craft grid slots are 1..4, result slot 0
// Put bone into slot 1 (left click from slot 36)
// 1. click source slot 36 (pick up 64 bones)
var r1 = dwa!.Invoke(mc, new object[]{ 0, 36, 0 });
MCC.LogToConsole("pickup36=" + r1);
Thread.Sleep(500);
// 2. right click craft slot 1 -> place 1 bone
var r2 = dwa!.Invoke(mc, new object[]{ 0, 1, 1 });
MCC.LogToConsole("place1=" + r2);
Thread.Sleep(500);
// 3. read inventory state
var inv = mc.GetType().GetMethod("GetInventory")!.Invoke(mc, new object[]{0});
if (inv != null) {
   var items = (System.Collections.IDictionary)inv.GetType().GetProperty("Items")!.GetValue(inv)!;
   foreach (System.Collections.DictionaryEntry e in items)
       MCC.LogToConsole("  SLOT " + e.Key + " = " + e.Value.GetType().GetProperty("Type")!.GetValue(e.Value) + " x" + e.Value.GetType().GetProperty("Count")!.GetValue(e.Value));
}
return "ok";
