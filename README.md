# Outbox experiment

Eksperiment til synopsen: kan en transactional outbox forhindre tabte events, og kan en idempotent consumer forhindre dobbelt reservationer?

## Varianter og scenarier

| Variant | Beskrivelse |
|---|---|
| A | Naiv dual write: commit ordre, publicér direkte |
| B1 | Outbox + polling relay, consumer uden dedup |
| B2 | Outbox + polling relay, idempotent consumer |

| Scenarie | Crash-punkt | Gælder for |
|---|---|---|
| S1 | Order service: lige efter DB commit | A, B1, B2 |
| S2 | Relay: efter publish (confirmed), før "mark sent" | B1, B2 |
| S3 | Consumer: efter reservation er committet, før ack | A, B1, B2 |

Crashet sker med `Environment.FailFast` ét sted i koden med (`CrashInjector`) og kun én gang pr. ordre (`crash_log`-tabellen). Docker starter servicen igen (`restart: on-failure`). Det er crash-recovery-modellen.

## Kør et eksperiment
Se **[EKSPERIMENT.md](EKSPERIMENT.md)** for hypoteser, procedure og resultattabel. Kort fortalt:
```bash
VARIANT=A CRASH_AT=S1 docker compose up -d --build
scripts/reset.sh
scripts/order.sh      # gentag N gange
scripts/measure.sh
```
Seq (http://localhost:5342) viser tidslinjen for én ordre på tværs af begge services: filtrér på `OrderId = '<id>'`.

## Andre steder at kigge
- **RabbitMQ management:** http://localhost:15672 (guest/guest). Køen `order-placed`.
- **Databaser:** `docker compose exec order-db psql -U postgres -d order` og `docker compose exec inventory-db psql -U postgres -d inventory`. Tabellerne har tidsstempler (`crash_log`, `reservations`, senere `outbox.sent_at_utc`).

## Porte

| Service | Port |
|---|---|
| order-api | 5001 |
| inventory-api | 5002 |
| order-db | 5433 |
| inventory-db | 5434 |
| rabbitmq | 5672, management 15672 |
| seq | 5342 (UI), 5341 (ingestion) |

## Vigtigt
- **Publisher confirms** (`OrderPlacedPublisher`): publish er først færdigt, når RabbitMQ har bekræftet beskeden.
- **Manual ack** (`OrderPlacedWorker`): consumeren acker først, når reservationen er committet. Et crash før ack giver redelivery.
- **Docker's restart delay** fordobles, hvis en container crasher igen inden for 10 sekunder. Derfor skal der være lidt tid mellem ordrerne.
