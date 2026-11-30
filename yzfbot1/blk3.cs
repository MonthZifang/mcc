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
foreach (var y in new[]{159,160,161})
{
   var L = new MinecraftClient.Mapping.Location(793, y, 3724);
   var b = gbl!.Invoke(world, new object[]{ L });
   MCC.LogToConsole("BLK 793," + y + ",3724 = " + (b==null?"NULL":b.GetType().GetProperty("Type")!.GetValue(b)?.ToString()));
}
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
var under = gbl!.Invoke(world, new object[]{ new MinecraftClient.Mapping.Location(Math.Floor(loc.X), Math.Floor(loc.Y)-1, Math.Floor(loc.Z)) });
MCC.LogToConsole("BLK underFeet = " + (under==null?"NULL":under.GetType().GetProperty("Type")!.GetValue(under)?.ToString()));
return "ok";
