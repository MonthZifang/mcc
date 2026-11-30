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
var gw = mc!.GetType().GetMethod("GetWorld");
var world = gw!.Invoke(mc, null);
MCC.LogToConsole("world=" + (world == null ? "NULL" : world.GetType().FullName));
if (world != null)
{
    var getBlock = world.GetType().GetMethod("GetBlock", new System.Type[]{ typeof(MinecraftClient.Mapping.Location) });
    MCC.LogToConsole("GetBlock=" + (getBlock == null ? "NOTFOUND" : "OK"));
    var loc = (MinecraftClient.Mapping.Location)mc.GetType().GetMethod("GetCurrentLocation")!.Invoke(mc, null)!;
    int bx=(int)Math.Floor(loc.X), by=(int)Math.Floor(loc.Y), bz=(int)Math.Floor(loc.Z);
    for (int dy=-1; dy<=2; dy++)
      for (int dx=-2; dx<=2; dx++)
        for (int dz=-2; dz<=2; dz++)
        {
           var L = new MinecraftClient.Mapping.Location(bx+dx, by+dy, bz+dz);
           var b = getBlock!.Invoke(world, new object[]{ L });
           var nm = b?.GetType().GetProperty("Type")?.GetValue(b)?.ToString();
           if (nm != null && nm != "Air") MCC.LogToConsole("B " + (bx+dx) + "," + (by+dy) + "," + (bz+dz) + " = " + nm);
        }
}
return "ok";
