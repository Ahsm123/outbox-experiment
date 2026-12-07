begin;

-- No check on quantity >= 0: duplicate reservations must be visible, not rejected.
create table stock (
    sku text not null,
    quantity int not null,
    constraint stock_sku_pk primary key (sku)
);

-- Deliberately no unique constraint on order_id: the experiment counts duplicates per order.
create table reservations (
    id uuid not null default gen_random_uuid(),
    order_id uuid not null,
    sku text not null,
    quantity int not null,
    reserved_at_utc timestamptz not null default now(),
    constraint reservations_id_pk primary key (id)
);

-- Variant B2: message IDs the idempotent consumer has already processed.
create table processed_messages (
    message_id uuid not null,
    processed_at_utc timestamptz not null default now(),
    constraint processed_messages_message_id_pk primary key (message_id)
);

-- Crash injection bookkeeping: each injected crash happens once per order.
create table crash_log (
    crash_point text not null,
    order_id uuid not null,
    crashed_at_utc timestamptz not null default now(),
    constraint crash_log_crash_point_order_id_pk primary key (crash_point, order_id)
);

commit;
