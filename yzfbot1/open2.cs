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
var peid = System.Convert.ToInt32(mc.GetType().GetMethod("GetPlayerEntityID")!.Invoke(mc, null));

// sneak ON and verify internal flag
var sea = proto!.GetType().GetMethod("SendEntityAction");
sea!.Invoke(proto, new object[] { peid, 0 });
Thread.Sleep(500);
var isSneak = mc.GetType().GetProperty("IsSneaking");
MCC.LogToConsole("IsSneaking=" + (isSneak?.GetValue(mc)?.ToString() ?? "n/a"));

// try USE ITEM (right click) as alternative to open menu
var useItem = proto.GetType().GetMethod("SendUseItem");
MCC.LogToConsole("SendUseItem=" + (useItem == null ? "NOTFOUND" : "OK"));
if (useItem != null)
{
    var ps = useItem.GetParameters();
    MCC.LogToConsole("  params=" + string.Join(",", System.Array.ConvertAll(ps, p => p.ParameterType.Name)));
}

// try F several times with incrementing sequence id
var dig = proto.GetType().GetMethod("SendPlayerDigging");
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var floor = new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y), Math.Floor(loc.Z));
for (int i = 0; i < 3; i++)
{
    var r = dig!.Invoke(proto, new object[] { 6, floor, MinecraftClient.Mapping.Direction.Down, i });
    MCC.LogToConsole("F#" + i + "=" + r);
    Thread.Sleep(900);
    var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
    MCC.LogToConsole("  invCount=" + invs.Count);
}
return "ok";
