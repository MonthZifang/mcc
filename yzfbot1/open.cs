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

// self entity id
var peid = System.Convert.ToInt32(mc.GetType().GetMethod("GetPlayerEntityID")!.Invoke(mc, null));
MCC.LogToConsole("peid=" + peid);

// 1) sneak on
var sea = proto!.GetType().GetMethod("SendEntityAction");
sea!.Invoke(proto, new object[] { peid, 0 });
MCC.LogToConsole("sneakON");
Thread.Sleep(800);

// 2) F = swap with offhand (status 6)
var dig = proto.GetType().GetMethod("SendPlayerDigging");
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var floor = new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y), Math.Floor(loc.Z));
var r = dig!.Invoke(proto, new object[] { 6, floor, MinecraftClient.Mapping.Direction.Down, 0 });
MCC.LogToConsole("F_swap=" + r);
Thread.Sleep(2500);

// 3) list inventories
var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
MCC.LogToConsole("invCount=" + invs.Count);
foreach (System.Collections.DictionaryEntry e in invs)
{
    var t = e.Value.GetType().GetProperty("Title")?.GetValue(e.Value);
    var ty = e.Value.GetType().GetProperty("Type")?.GetValue(e.Value);
    MCC.LogToConsole("INV id=" + e.Key + " type=" + ty + " title=" + t);
}
return "ok";
