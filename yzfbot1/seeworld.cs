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
MCC.LogToConsole("chunkStatus=" + world.GetType().GetMethod("GetChunkLoadingStatus")!.Invoke(world, null));
var getBlock = world.GetType().GetMethod("GetBlock", new System.Type[]{ typeof(MinecraftClient.Mapping.Location) });
// check the bench location specifically
foreach (var y in new[]{160,159,161})
{
   var L = new MinecraftClient.Mapping.Location(793, y, 3724);
   var b = getBlock!.Invoke(world, new object[]{ L });
   MCC.LogToConsole("block@793," + y + ",3724 = " + (b==null?"NULL":b.GetType().GetProperty("Type")!.GetValue(b)?.ToString()));
}
// terrain flag
MCC.LogToConsole("terrainEnabled=" + mc.GetType().GetMethod("GetTerrainEnabled")!.Invoke(mc, null));
return "ok";
