#!/bin/sh
# Answer the server's login dialog for every MCC bot container.
PW="${MCC_SERVER_PASSWORD:-}" # 从环境变量读取，勿硬编码
CONTAINERS="mcc-yzfbot1 mcc-yzfbot2 mcc-yzf mcc-monthzifang"
for C in $CONTAINERS; do eval "LAST_${C}=0"; done
while true; do
  for C in $CONTAINERS; do
    N=$(docker logs "$C" 2>&1 | grep -c "Server showed custom dialog" 2>/dev/null || echo 0)
    [ -z "$N" ] && N=0
    VAR="LAST_${C}"
    eval "L=\$$VAR"
    if [ "$N" -gt "$L" ] 2>/dev/null; then
      sleep 2
      docker exec "$C" sh -c "echo '/dialog input password $PW' > /tmp/mcc_in" 2>/dev/null
      sleep 1
      docker exec "$C" sh -c "echo '/dialog click 1' > /tmp/mcc_in" 2>/dev/null
      eval "$VAR=$N"
      echo "$(date '+%F %T') handled $C (count=$N)" >> /server/mcc/autologin_multi.log
    fi
  done
  sleep 4
done
