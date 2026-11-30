//MCCScript 1.0
// Manually nudge the player one block sideways so the crafting table is not underfoot.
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
var loc = (MinecraftClient.Mapping.Location)getLoc!.Invoke(mc, null)!;
MCC.LogToConsole("before=" + loc.X + "," + loc.Y + "," + loc.Z);
// move +1 in X (to 791.5) so table at 790 is beside us
var newLoc = new MinecraftClient.Mapping.Location(791.5, 160.0, 3724.5);
upd!.Invoke(mc, new object[]{ newLoc, false });
Thread.Sleep(300);
var ok = send!.Invoke(mc, null);
MCC.LogToConsole("moved to 791.5,160,3724.5 sent=" + ok);
Thread.Sleep(800);
var after = (MinecraftClient.Mapping.Location)getLoc.Invoke(mc, null)!;
MCC.LogToConsole("after=" + after.X + "," + after.Y + "," + after.Z);
return "ok";
