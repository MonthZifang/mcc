#!/bin/sh
PW="${MCC_SERVER_PASSWORD:-}" # 从环境变量读取，勿硬编码
LOG=/server/mcc/yzfbot1/console-log.txt
LAST=0
while true; do
  N=$(grep -c "Server showed custom dialog: 登录" "$LOG" 2>/dev/null || echo 0)
  if [ "$N" -gt "$LAST" ] 2>/dev/null; then
    LAST=$N
    sleep 3
    docker exec mcc-yzfbot1 sh -c "echo '/dialog show' > /tmp/mcc_cmd" 2>/dev/null
    sleep 2
    docker exec mcc-yzfbot1 sh -c "echo '/dialog input password $PW' > /tmp/mcc_cmd" 2>/dev/null
    sleep 2
    docker exec mcc-yzfbot1 sh -c "echo '/dialog click-label 登录' > /tmp/mcc_cmd" 2>/dev/null
    echo "DIALOG_TRY n=$N $(date +%H:%M:%S)" >> /server/mcc/watcher.state
  fi
  sleep 4
done
