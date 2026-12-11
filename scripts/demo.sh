#!/usr/bin/env bash
# End to end demo against the fake ERP. Proves the vertical slice without any GPU or API key.
set -euo pipefail
BASE=${BASE:-http://127.0.0.1:5099}
TENANT='X-Tenant-Id: 11111111-1111-1111-1111-111111111111'
USER='X-User-Id: 22222222-2222-2222-2222-222222222222'
PERMS='X-Permissions: sales.read,stock.read,branch:ARISH'

CONV=$(curl -s -X POST "$BASE/api/v1/conversations" -H "$TENANT" -H "$USER" -H "$PERMS" | jq -r .id)
echo "conversation: $CONV"

ask() {
  echo
  echo "> $1"
  curl -s -N -X POST "$BASE/api/v1/conversations/$CONV/messages" \
    -H "$TENANT" -H "$USER" -H "$PERMS" -H 'Content-Type: application/json' \
    -d "{\"text\":\"$1\"}"
}

ask "مبيعات فرع العريش النهاردة كام؟"
ask "المخزون الناقص في العريش"
ask "مبيعات فرع القاهرة النهاردة"   # expected: SCOPE_DENIED
ask "المبيعات كام النهاردة؟"         # expected: ClarifyingQuestion
