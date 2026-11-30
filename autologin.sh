#!/bin/sh
# Answer the server's "登录" GUI dialog automatically on every connect.
PW="${MCC_SERVER_PASSWORD:-}" # 从环境变量读取，勿硬编码
LAST=0
while true; do
  N=$(docker logs mcc-yzfbot1 2>&1 | grep -c "Server showed custom dialog" 2>/dev/null || true)
  [ -z "$N" ] && N=0
  if [ "$N" -gt "$LAST" ] 2>/dev/null; then
    sleep 2
    docker exec mcc-yzfbot1 sh -c "echo '/dialog input password $PW' > /tmp/mcc_cmd" 2>/dev/null
    sleep 2
    docker exec mcc-yzfbot1 sh -c "echo '/dialog click 1' > /tmp/mcc_cmd" 2>/dev/null
    LAST=$N
    echo "AUTOLOGIN n=$N $(date +%H:%M:%S)" >> /server/mcc/autologin.log
  fi
  sleep 3
done
