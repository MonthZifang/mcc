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
var world = mc!.GetType().GetMethod("GetWorld")!.Invoke(mc, null)!;
var gcs = world.GetType().GetMethod("GetChunkLoadingStatus");
var st = gcs!.Invoke(world, null);
MCC.LogToConsole("chunkStatus=" + st);
var gcc = world.GetType().GetMethod("GetChunkColumn");
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
MCC.LogToConsole("methods(GetChunkColumn)=" + (gcc==null?"null":"exists"));
if (gcc != null)
{
    try {
      var cc = gcc.Invoke(world, new object[]{ (int)Math.Floor(loc.X)/16, (int)Math.Floor(loc.Z)/16 });
      MCC.LogToConsole("chunkCol=" + (cc==null?"NULL":"ok"));
    } catch (Exception ex) { MCC.LogToConsole("ccErr=" + ex.InnerException?.Message); }
}
// terrain flag
var gt = mc.GetType().GetMethod("GetTerrainEnabled");
MCC.LogToConsole("terrainEnabled=" + gt?.Invoke(mc, null));
return "ok";
