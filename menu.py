import json,subprocess,sys
out = subprocess.run(["python3","/server/mcc/mcp.py","mcc_inventory_snapshot",json.dumps({"inventoryId":int(sys.argv[1]) if len(sys.argv)>1 else 1})],capture_output=True,text=True).stdout
d = json.loads(out)
for s in d["data"]["slots"]:
    nbt = s.get("nbt") or {}
    cn = nbt.get("minecraft:custom_name")
    name = ""
    if isinstance(cn, dict):
        name = cn.get("CustomName","")
    print(f'{s["slot"]:3d}  {s["type"]:<28} x{s["count"]}  {name}')
