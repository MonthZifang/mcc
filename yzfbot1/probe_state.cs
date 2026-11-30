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
var invs = (System.Collections.IDictionary)mc!.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
foreach (System.Collections.DictionaryEntry e in invs)
{
    var c = e.Value;
    var t = c.GetType();
    var sid = t.GetField("StateID")?.GetValue(c);
    var id = t.GetField("ID")?.GetValue(c);
    var title = t.GetProperty("Title")?.GetValue(c);
    MCC.LogToConsole("WIN id=" + id + " stateID=" + sid + " title=" + title);
}
return "ok";
