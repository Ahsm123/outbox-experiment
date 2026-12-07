#!/usr/bin/env bash
# Empties all tables and the queue, and sets the stock back to 1000. Run before each experiment.
set -euo pipefail
cd "$(dirname "$0")/.."

docker compose exec -T order-db psql -U postgres -d order -q -c \
    "truncate table outbox, orders, crash_log;"
docker compose exec -T inventory-db psql -U postgres -d inventory -q -c \
    "truncate table reservations, processed_messages, crash_log;
     insert into stock (sku, quantity) values ('SKU-1', 1000)
     on conflict (sku) do update set quantity = excluded.quantity;"
docker compose exec -T rabbitmq rabbitmqctl purge_queue order-placed -q

echo "Reset done: no orders, no reservations, stock = 1000"
