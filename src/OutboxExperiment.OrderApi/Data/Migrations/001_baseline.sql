begin;

create table orders (
    id uuid not null,
    sku text not null,
    quantity int not null,
    created_at_utc timestamptz not null default now(),
    constraint orders_id_pk primary key (id),
    constraint orders_quantity_check check (quantity > 0)
);

-- Variant B: written in the same transaction as the order and read by the relay.
create table outbox (
    id uuid not null,
    order_id uuid not null,
    payload jsonb not null,
    created_at_utc timestamptz not null default now(),
    sent_at_utc timestamptz null,
    constraint outbox_id_pk primary key (id),
    constraint outbox_order_id_fk foreign key (order_id)
        references orders (id) on delete cascade
);

-- Crash injection so each injected crash happens only once per order.
create table crash_log (
    crash_point text not null,
    order_id uuid not null,
    crashed_at_utc timestamptz not null default now(),
    constraint crash_log_crash_point_order_id_pk primary key (crash_point, order_id)
);

commit;
