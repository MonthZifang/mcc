//MCCScript 1.0
// Move in small steps (0.4 blocks) so the server never sees an impossible jump.
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var cbType = typeof(MinecraftClient.Scripting.ChatBot);
object? mc = null; object cur = MCC;
for (int i = 0; i < 6 && mc == null; i++)
{
    var mval = cbType.GetField("master", flags)?.GetValue(cur);
    if (mval != null) { cur = mval; continue; }
    mc = cbType.GetField("_handler", flags)?.GetValue(cur);
}
var getLoc = mc!.GetType().GetMethod("GetCurrentLocation");
var upd = mc.GetType().GetMethod("UpdateLocation", new System.Type[]{ typeof(MinecraftClient.Mapping.Location), typeof(bool) });
var send = mc.GetType().GetMethod("SendLocationUpdate");

var start = (MinecraftClient.Mapping.Location)getLoc!.Invoke(mc, null)!;
MCC.LogToConsole("start=" + start.X.ToString("F2") + "," + start.Z.ToString("F2"));
// walk west 2 blocks toward x=788.5 in 0.4 steps, one step per 200ms
double tx = 788.5, tz = 3724.5;
for (int i = 0; i < 12; i++)
{
    var cur2 = (MinecraftClient.Mapping.Location)getLoc.Invoke(mc, null)!;
    double dx = tx - cur2.X, dz = tz - cur2.Z;
    double dist = Math.Sqrt(dx*dx + dz*dz);
    if (dist < 0.15) break;
    double step = Math.Min(0.4, dist);
    var next = new MinecraftClient.Mapping.Location(cur2.X + dx/dist*step, cur2.Y, cur2.Z + dz/dist*step);
    upd!.Invoke(mc, new object[]{ next, false });
    send!.Invoke(mc, null);
    Thread.Sleep(220);
}
var end = (MinecraftClient.Mapping.Location)getLoc.Invoke(mc, null)!;
MCC.LogToConsole("end=" + end.X.ToString("F2") + "," + end.Z.ToString("F2"));
return "ok";
