import json,subprocess,sys
inv=int(sys.argv[1]); slot=int(sys.argv[2])
out = subprocess.run(["python3","/server/mcc/mcp.py","mcc_inventory_snapshot",json.dumps({"inventoryId":inv})],capture_output=True,text=True).stdout
d = json.loads(out)
for s in d["data"]["slots"]:
    if s["slot"]==slot:
        print(json.dumps(s,ensure_ascii=False,indent=1))
