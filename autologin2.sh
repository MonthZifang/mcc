#!/bin/sh
# Continuously answer the server's login dialog whenever it appears.
PW="${MCC_SERVER_PASSWORD:-}" # 从环境变量读取，勿硬编码
LAST=0
while true; do
  N=$(docker logs mcc-yzfbot1 2>&1 | grep -c "Server showed custom dialog" 2>/dev/null || echo 0)
  if [ -n "$N" ] && [ "$N" -gt "$LAST" ] 2>/dev/null; then
    sleep 2
    docker exec mcc-yzfbot1 sh -c "echo '/dialog input password $PW' > /tmp/mcc_in" 2>/dev/null
    sleep 1
    docker exec mcc-yzfbot1 sh -c "echo '/dialog click 1' > /tmp/mcc_in" 2>/dev/null
    LAST=$N
  fi
  sleep 4
done
