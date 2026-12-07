#!/usr/bin/env bash
# Places one order. In S1 the order service crashes mid-request, so an empty reply is expected.
set -uo pipefail

curl -s -X POST http://localhost:5001/api/v1/orders \
    -H "Content-Type: application/json" \
    -d '{"sku": "SKU-1", "quantity": 1}' \
    || echo "(no response: the order service crashed)"
echo
