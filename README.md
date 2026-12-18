# Voltix

Smart metering, billing and payments for private electricity-generator owners and their subscribers.

Voltix replaces paper notebooks and cash chasing with one system: meters report their readings automatically, bills are generated from tariffs, subscribers pay online or in cash, and the owner sees everything live.

Built with ASP.NET Core 8 (Razor Pages), EF Core, SQL Server, SignalR, Stripe and an ESP32 meter API.

## Features

**Owner side**
- Dashboard with outstanding balance, monthly collections and usage trends
- Subscriber management: add subscribers, assign meters, send a one-time portal access link
- Live meter readings (table and chart update without refreshing), plus manual readings
- Tariffs: one rate per kWh plus a fixed fee per amperage; invoices generated in one click
- Payments: online (Stripe) and cash, including partial payments
- Unusual usage alerts (reviewed by the owner)
- Announcements (outages, notices) and a support inbox for subscriber issues

**Subscriber side (portal)**
- Joins through a one-time access link, then logs in with email and password
- Sees bills, balance, readings and live consumption
- Pays any part of a bill online by card
- Gets an alert when usage suddenly spikes
- Reports problems and reads announcements

**Smart meter API**
- `POST /api/MeterReadings/push` for ESP32 devices
- Per-meter device keys (stored hashed), rate limiting, and a check that readings never go backwards

## Tech stack

| Area | Technology |
| --- | --- |
| Web | ASP.NET Core 8, Razor Pages |
| Data | Entity Framework Core, SQL Server (LocalDB for development) |
| Real time | SignalR, Chart.js |
| Payments | Stripe Checkout (test mode) with webhooks |
| IoT | ESP32 (simulated in Wokwi), REST API |
| UI | Bootstrap 5 |

Architecture: Page Model -> Service (interface + class) -> DbContext -> DTO.

## Security

- Per-meter device keys, stored as SHA-256 hashes and shown once
- Login lockout after repeated failures, plus rate limits on login and meter endpoints
- HttpOnly, Secure, SameSite cookies
- Security headers on all responses
- Payments are recorded only from signed Stripe webhooks, and are idempotent
- No secrets in the repository: keys live in user-secrets

## Getting started

Requirements: .NET 8 SDK, SQL Server LocalDB (installed with Visual Studio), a free Stripe account (test mode).

```bash
git clone https://github.com/Ayafarhatt/Voltix.git
cd Voltix
```

### 1. Configure secrets

Never put keys in `appsettings.json`. Use user-secrets:

```bash
dotnet user-secrets set "PaymentGateways:Stripe:SecretKey" "sk_test_..." --project Voltix
dotnet user-secrets set "PaymentGateways:Stripe:PublishableKey" "pk_test_..." --project Voltix
dotnet user-secrets set "PaymentGateways:Stripe:WebhookSecret" "whsec_..." --project Voltix
```

Use Stripe **test** keys only.

### 2. Run

```bash
dotnet run --project Voltix --launch-profile https
```

The database is created and migrated automatically at startup. Open `https://localhost:7014`.

### 3. Stripe webhooks (local)

In a second terminal, forward Stripe events to the app:

```bash
stripe listen --events checkout.session.completed --forward-to https://localhost:7014/api/stripe/webhook --skip-verify
```

Copy the `whsec_...` it prints into the `WebhookSecret` user-secret above.

### 4. Try the meter API

Generate a device key for a subscriber from the owner's Edit Subscriber page (it is shown once), then:

```bash
curl -k -X POST https://localhost:7014/api/MeterReadings/push \
  -H "Content-Type: application/json" \
  -d '{"meterNumber":"100","currentReading":751.0,"apiKey":"<device key>"}'
```

To test with a simulated ESP32, expose the app with a tunnel (for example `cloudflared tunnel --url https://localhost:7014 --no-tls-verify`) and point the Wokwi sketch at the tunnel URL.

## Usage alert rule

For automatic meters only: the baseline is the average of the last 10 readings (minimum 5). An alert is raised when the new usage is at least 3 times the baseline and at least 0.5 kWh, with a 6-hour cooldown per subscriber.

## Roadmap

- Real hardware (ESP32 with a PZEM-004T energy meter)
- Export bills to PDF and Excel
- WhatsApp / SMS reminders
- Hosting and production configuration

## Status

Portfolio project. Payments run in Stripe test mode only.
