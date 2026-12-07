# Eksperiment: outbox og idempotent consumer

## Formål
At teste tre hypoteser fra teorien:

- **H1:** Ved naiv dual write (A) går events tabt, når order service crasher efter commit, og reservationer dubleres ved redelivery.
- **H2:** Med outbox (B1) går ingen events tabt, men relayets retries og brokerens redelivery giver dobbelte reservationer.
- **H3:** Med outbox og idempotent consumer (B2) går ingen events tabt, og hvert event giver præcis én reservation.

## Crash-punkter
| | Hvor | Hvad teorien forudsiger |
|---|---|---|
| **S1** | Order service, lige efter DB commit | A: eventet sendes aldrig. B: eventet ligger i outbox og sendes efter restart |
| **S2** | Relay, efter publish er bekræftet, før "mark sent" | Relayet sender igen efter restart, så der kommer en dublet |
| **S3** | Consumer, efter reservationen er committet, før ack | RabbitMQ redeliverer, så der kommer en dublet |

## Kommandoer pr. eksperiment
1. Start: `VARIANT=<A|B1|B2> CRASH_AT=<S1|S2|S3> docker compose up -d --build`
2. Reset: `scripts/reset.sh`
3. Opret ordre = 10 ordrer: `scripts/order.sh`. Vent ~5 sek. mellem hver, så service når at komme op igen.
4. Mål: `scripts/measure.sh`
5. Tjek ordre i Seq (http://localhost:5342) med `OrderId = '<id>'`

Crasher én gang pr. ordre, så hver ordre er én kørsel.

## Resultater
Dato: 2026-12-05 · Git commit: [`f01f4ed`](https://github.com/Ahsm123/outbox-experiment/commit/f01f4ed)

| Variant | Scenarie | N | Tabte events | Dobbelte reservationer | Lager (forventet / faktisk) | Seq OrderId |
|---|---|---:|---:|---:|---|---|
| A  | S1 | 10 | 10 | 0 | 990 / 1000 | `c83dcc59-0bab-403b-b467-05dc581c2890` |
| A  | S3 | 10 | 0 | 10 | 990 / 980 | `a0b9b9e5-dfb2-43dd-b8d2-cfe1221d5f65` |
| B1 | S1 | 10 | 0 | 0 | 990 / 990 | `50807ccd-16b2-42ca-ab84-167894dbd648` |
| B1 | S2 | 10 | 0 | 10 | 990 / 980 | `c4bc6e88-9f88-42e4-95a1-4f9dcdd552db` |
| B1 | S3 | 10 | 0 | 10 | 990 / 980 | `486e2a1f-e5f6-425a-ab64-6be99badcde1` |
| B2 | S1 | 10 | 0 | 0 | 990 / 990 | `ed167196-50db-49c1-9507-abb4837dcefb` |
| B2 | S2 | 10 | 0 | 0 | 990 / 990 | `3a262c3b-a127-48d6-acc2-fe8bfcf1c74b` |
| B2 | S3 | 10 | 0 | 0 | 990 / 990 | `5615f53b-6633-4090-955a-9764752551ee` |

## Observationer i Seq

- **A / S1:** Efter *Injected crash at S1* er der ingen *Published*, så eventet blev aldrig sendt.
- **A / S3:** samme MessageId bliver modtaget to gange, anden gang `redelivered: true`, og reserveret begge gange.
- **B1 / S1:** order service crasher lige efter commit, ligesom i A/S1. Men efter restart finder relayet eventet i outbox og publicerer det, så ordren bliver reserveret. Outbox forhindrer tabet.
- **B1 / S2:** relayet publicerer, crasher før *marked as sent* og publicerer **samme MessageId** igen efter restart. Consumeren reserverer begge gange. I Seq står inventorys andet *Received* lige før relayets andet *Relay published*, fordi relayet først logger, når RabbitMQ har bekræftet publish. Consumeren kan nå at modtage beskeden inden da.
- **B1 / S3:** som A/S3. Brokerens redelivery giver en dublet, uanset om der er outbox.
- **B2 / S1:** som B1/S1. Outbox gør, at intet går tabt.
- **B2 / S2 og S3:** dubletten bliver stadig leveret, samme MessageId modtages to gange, men anden gang logger consumeren *Skipped duplicate message* og reserverer ikke. Der er 20 *Skipped duplicate* i Seq i alt. Leveringen er at-least-once, men har kun effekt én gang.
