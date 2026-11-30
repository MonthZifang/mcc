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
var upd = mc!.GetType().GetMethod("UpdateLocation", new System.Type[]{ typeof(MinecraftClient.Mapping.Location), typeof(bool) });
var send = mc.GetType().GetMethod("SendLocationUpdate");
upd!.Invoke(mc, new object[]{ new MinecraftClient.Mapping.Location(791.5, 160.0, 3724.5), false });
Thread.Sleep(200);
MCC.LogToConsole("move sent=" + send!.Invoke(mc, null));
Thread.Sleep(1000);
var proto = mc.GetType().GetField("handler", flags)!.GetValue(mc);
var place = proto!.GetType().GetMethod("SendPlayerBlockPlacement");
// face East (we are at x=791.5, table at x=790 -> table is West of us)
var tgt = new MinecraftClient.Mapping.Location(790, 159, 3724);
var r = place!.Invoke(proto, new object[]{ 0, tgt, MinecraftClient.Mapping.Direction.East, 0 });
MCC.LogToConsole("placeEast=" + r);
Thread.Sleep(2500);
var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
MCC.LogToConsole("invCount=" + invs.Count);
return "ok";
