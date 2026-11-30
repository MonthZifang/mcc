#!/bin/sh
# send an MCC internal command into bot1's stdin
docker exec -i mcc-yzfbot1 sh -c 'cat >> /tmp/mcc_in' 2>/dev/null || true
