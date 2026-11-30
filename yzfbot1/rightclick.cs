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
var ptype = proto!.GetType();
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
int bx=(int)Math.Floor(loc.X), by=(int)Math.Floor(loc.Y), bz=(int)Math.Floor(loc.Z);
MCC.LogToConsole("BASE=" + bx + "," + by + "," + bz);

var place = ptype.GetMethod("SendPlayerBlockPlacement");
MCC.LogToConsole("SendPlayerBlockPlacement=" + (place==null?"NOTFOUND":"OK"));
if (place != null)
  MCC.LogToConsole("  params=" + string.Join(",", System.Array.ConvertAll(place.GetParameters(), p=>p.ParameterType.Name)));

// try right-clicking around the bot at feet level, several offsets
foreach (var off in new[]{ new[]{1,0,0}, new[]{-1,0,0}, new[]{0,0,1}, new[]{0,0,-1}, new[]{1,-1,0}, new[]{-1,-1,0}, new[]{0,-1,1}, new[]{0,-1,-1} })
{
    var tgt = new MinecraftClient.Mapping.Location(bx+off[0], by+off[1], bz+off[2]);
    try {
        var r = place!.Invoke(proto, new object[]{ 0, tgt, MinecraftClient.Mapping.Direction.Up, 0 });
        MCC.LogToConsole("place@" + off[0] + "," + off[1] + "," + off[2] + " -> " + r);
    } catch (Exception ex) { MCC.LogToConsole("err " + off[0] + "," + off[1] + "," + off[2] + " : " + ex.InnerException?.Message); }
    Thread.Sleep(500);
}
Thread.Sleep(1500);
var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
MCC.LogToConsole("invCount=" + invs.Count);
return "ok";
