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
var gbl = world.GetType().GetMethod("GetBlock", new System.Type[]{ typeof(MinecraftClient.Mapping.Location) });
foreach (var y in new[]{160,159,161})
{
   var L = new MinecraftClient.Mapping.Location(793, y, 3724);
   object? b = null;
   try { b = gbl!.Invoke(world, new object[]{ L }); } catch(Exception ex){ MCC.LogToConsole("err@"+y+" "+ex.InnerException?.Message); continue; }
   MCC.LogToConsole("block@793," + y + ",3724 = " + (b==null?"NULL":b.GetType().GetProperty("Type")!.GetValue(b)?.ToString()));
}
// own position block
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var L2 = new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y)-1, Math.Floor(loc.Z));
var b2 = gbl!.Invoke(world, new object[]{ L2 });
MCC.LogToConsole("blockUnderFeet = " + (b2==null?"NULL":b2.GetType().GetProperty("Type")!.GetValue(b2)?.ToString()));
MCC.LogToConsole("terrainEnabled=" + mc.GetType().GetMethod("GetTerrainEnabled")!.Invoke(mc, null));
return "ok";
