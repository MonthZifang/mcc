//MCCScript 1.0
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var cbType = typeof(MinecraftClient.Scripting.ChatBot);
object? mc = null;
object cur = MCC;
for (int i = 0; i < 6 && mc == null; i++)
{
    var mval = cbType.GetField("master", flags)?.GetValue(cur);
    if (mval != null) { cur = mval; continue; }
    mc = cbType.GetField("_handler", flags)?.GetValue(cur);
}
var proto = mc!.GetType().GetField("handler", flags)!.GetValue(mc);
MCC.LogToConsole("proto=" + proto!.GetType().FullName);

var m = proto.GetType().GetMethod("SendPlayerDigging");
MCC.LogToConsole("dig=" + (m == null ? "NOTFOUND" : "OK"));

var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var floor = new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y), Math.Floor(loc.Z));
MCC.LogToConsole("loc=" + floor.X + "," + floor.Y + "," + floor.Z);
var r = m!.Invoke(proto, new object[] { 6, floor, MinecraftClient.Mapping.Direction.Down, 0 });
MCC.LogToConsole("SWAP6=" + r);
return "ok";
