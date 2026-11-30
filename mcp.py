#!/usr/bin/env python3
import json, os, sys, urllib.request

PORT = os.environ.get("MCC_MCP_PORT", "33333")
URL = f"http://127.0.0.1:{PORT}/mcp"

def post(payload, sid=None):
    data = json.dumps(payload).encode()
    req = urllib.request.Request(URL, data=data, method="POST")
    req.add_header("Content-Type", "application/json")
    req.add_header("Accept", "application/json, text/event-stream")
    if sid: req.add_header("mcp-session-id", sid)
    with urllib.request.urlopen(req, timeout=30) as r:
        sid_out = r.headers.get("mcp-session-id", sid)
        body = r.read().decode()
    return body, sid_out

def parse_sse(body):
    for line in body.splitlines():
        if line.startswith("data: "):
            return json.loads(line[6:])
    return None

def main():
    body, sid = post({"jsonrpc":"2.0","id":1,"method":"initialize",
        "params":{"protocolVersion":"2024-11-05","capabilities":{},
                  "clientInfo":{"name":"cli","version":"1"}}})
    post({"jsonrpc":"2.0","method":"notifications/initialized"}, sid)
    tool = sys.argv[1]
    args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else {}
    body, _ = post({"jsonrpc":"2.0","id":3,"method":"tools/call",
                    "params":{"name":tool,"arguments":args}}, sid)
    msg = parse_sse(body)
    if msg is None:
        print("RAW:", body); return
    res = msg.get("result", {})
    if "content" in res:
        for c in res["content"]:
            if c.get("type") == "text":
                try:
                    obj = json.loads(c["text"])
                    print(json.dumps(obj, ensure_ascii=False, indent=1))
                except Exception:
                    print(c["text"])
    else:
        print(json.dumps(msg, ensure_ascii=False, indent=1))

main()
