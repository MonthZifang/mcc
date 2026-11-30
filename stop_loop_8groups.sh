#!/bin/sh
set -eu
PIDFILE=/server/mcc/loop_8groups.forever.pid
[ -s "$PIDFILE" ] || { echo "loop pid file missing"; exit 1; }
PID=$(cat "$PIDFILE")
kill -TERM "$PID"
echo "stop requested for PID $PID; it will finish the current cycle before exiting"
