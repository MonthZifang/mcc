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
var loc = (MinecraftClient.Mapping.Location)mc!.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
MCC.LogToConsole("POS " + loc.X + " " + loc.Y + " " + loc.Z);
// chunk loaded?
var world = mc.GetType().GetMethod("GetWorld")!.Invoke(mc, null)!;
var isLoaded = world.GetType().GetMethod("GetChunkColumn") ?? null;
MCC.LogToConsole("worldMethods=" + string.Join(",", System.Array.ConvertAll(world.GetType().GetMethods(), m=>m.Name)).Substring(0, Math.Min(600, string.Join(",", System.Array.ConvertAll(world.GetType().GetMethods(), m=>m.Name)).Length)));
return "ok";
