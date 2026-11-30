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

// set IsSneaking property directly so MCC state matches the packet
var isSneak = mc.GetType().GetProperty("IsSneaking");
MCC.LogToConsole("prop found=" + (isSneak != null));
if (isSneak != null && isSneak.CanWrite) { isSneak.SetValue(mc, true); MCC.LogToConsole("SetIsSneaking=true"); }
var sea = proto!.GetType().GetMethod("SendEntityAction");
sea!.Invoke(proto, new object[] { peid, 0 });
Thread.Sleep(600);
MCC.LogToConsole("IsSneaking now=" + isSneak?.GetValue(mc));

// press F (swap offhand) a few times
var dig = proto.GetType().GetMethod("SendPlayerDigging");
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var floor = new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y), Math.Floor(loc.Z));
for (int i = 0; i < 3; i++)
{
    var r = dig!.Invoke(proto, new object[] { 6, floor, MinecraftClient.Mapping.Direction.Down, 100+i });
    var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
    MCC.LogToConsole("F#" + i + " sent=" + r + " invCount=" + invs.Count);
    Thread.Sleep(1200);
}
return "ok";
