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
var invs = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
MCC.LogToConsole("invCount=" + invs.Count + " ids=" + string.Join(",", System.Linq.Enumerable.Cast<object>(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Cast<object>(invs.Keys)))));

var pr = ptype.GetMethod("SendPlaceRecipe")!;
// try window ids 0..5 , recipe "123" (bone meal) and 123 raw
foreach (var wid in new[]{0,1,2,3,4,5})
{
   try { var r = pr.Invoke(proto, new object[]{ wid, "123", true }); MCC.LogToConsole("wid="+wid+" -> "+r); }
   catch (Exception ex) { MCC.LogToConsole("wid="+wid+" err " + ex.InnerException?.Message); }
   Thread.Sleep(300);
}
Thread.Sleep(2000);
var invNow = (System.Collections.IDictionary)mc.GetType().GetMethod("GetInventories")!.Invoke(mc, null)!;
MCC.LogToConsole("after invCount=" + invNow.Count);
return "ok";
