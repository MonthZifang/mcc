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
// workstation at x=793, z=3724, y in {159,160,161}
foreach (var y in new[]{160, 159, 161})
{
    foreach (var face in new[]{ MinecraftClient.Mapping.Direction.Up, MinecraftClient.Mapping.Direction.North, MinecraftClient.Mapping.Direction.South, MinecraftClient.Mapping.Direction.East, MinecraftClient.Mapping.Direction.West })
    {
        var tgt = new MinecraftClient.Mapping.Location(793, y, 3724);
        try {
            var r = place!.Invoke(proto, new object[]{ 0, tgt, face, 0 });
            MCC.LogToConsole("click y=" + y + " face=" + face + " -> " + r);
        } catch (Exception ex) { MCC.LogToConsole("err y=" + y + " " + face + " : " + ex.InnerException?.Message); }
        Thread.Sleep(400);
        var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
        if (invs.Count > 1)
        {
            MCC.LogToConsole("OPENED! invCount=" + invs.Count);
            foreach (System.Collections.DictionaryEntry e in invs)
                MCC.LogToConsole("  INV " + e.Key + " :: " + e.Value.GetType().GetProperty("Title")!.GetValue(e.Value));
            return "opened";
        }
    }
}
MCC.LogToConsole("no window opened, invCount=" + ((System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!).Count);
return "fail";
