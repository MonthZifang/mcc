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
var getBlock = world.GetType().GetMethod("GetBlock", new System.Type[]{ typeof(MinecraftClient.Mapping.Location) });
var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
int bx=(int)Math.Floor(loc.X), by=(int)Math.Floor(loc.Y), bz=(int)Math.Floor(loc.Z);
MCC.LogToConsole("BASE=" + bx + "," + by + "," + bz);
int found = 0; int air = 0;
for (int dy=-3; dy<=3; dy++)
  for (int dx=-8; dx<=8; dx++)
    for (int dz=-8; dz<=8; dz++)
    {
       var L = new MinecraftClient.Mapping.Location(bx+dx, by+dy, bz+dz);
       object? b = null;
       try { b = getBlock!.Invoke(world, new object[]{ L }); } catch { continue; }
       if (b == null) continue;
       var nm = b.GetType().GetProperty("Type")?.GetValue(b)?.ToString();
       if (nm == "Air") { air++; continue; }
       found++;
       if (found <= 25) MCC.LogToConsole("BLK " + nm + " @" + (bx+dx) + "," + (by+dy) + "," + (bz+dz));
    }
MCC.LogToConsole("SUMMARY nonAir=" + found + " air=" + air);
return "ok";
