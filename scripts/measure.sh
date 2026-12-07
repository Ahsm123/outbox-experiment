#!/usr/bin/env bash
# Per order: how many reservations did it get? 0 = lost event, 1 = OK, more than 1 = duplicate reservation.
set -euo pipefail
cd "$(dirname "$0")/.."

orders=$(docker compose exec -T order-db psql -U postgres -d order -At -c \
    "select o.id from orders o order by o.created_at_utc")
reservations=$(docker compose exec -T inventory-db psql -U postgres -d inventory -At -F ' ' -c \
    "select r.order_id, count(*) from reservations r group by r.order_id")
stock=$(docker compose exec -T inventory-db psql -U postgres -d inventory -At -c \
    "select s.quantity from stock s where s.sku = 'SKU-1'")

total=0
lost=0
duplicates=0
printf "%-38s %-13s %s\n" "order_id" "reservations" "status"
for id in $orders; do
    count=$(echo "$reservations" | awk -v id="$id" '$1 == id { print $2 }')
    count=${count:-0}
    status="OK"
    if [ "$count" -eq 0 ]; then
        status="LOST EVENT"
        lost=$((lost + 1))
    elif [ "$count" -gt 1 ]; then
        status="DUPLICATE"
        duplicates=$((duplicates + 1))
    fi
    total=$((total + 1))
    printf "%-38s %-13s %s\n" "$id" "$count" "$status"
done

echo
echo "orders: $total, lost events: $lost, duplicate reservations: $duplicates"
echo "stock: $stock (expected $((1000 - total)) if every order was reserved exactly once)"
