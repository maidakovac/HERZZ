# HERZZ – salon ljepote

Seminarski rad iz predmeta Razvoj softvera II, Maida Kovač, IB210007.

## Servisi

| Servis | Uloga | Adresa |
|---|---|---|
| `api` | Glavni REST API | http://localhost:5080 |
| `worker` | Prima poruke iz RabbitMQ-a i šalje emailove | – |
| `rabbitmq` | Posrednik za poruke | http://localhost:15672 |
| `db` | SQL Server 2022, baza `210007` | `localhost,14330` |

## Pokretanje

1. Kopirati `.env.example` u `.env` i popuniti prazne vrijednosti.
2. Pokrenuti `docker compose up --build`.
3. Otvoriti http://localhost:5080/health. Očekivani odgovor je `Healthy`.
4. Dokumentacija API-ja je na http://localhost:5080/swagger.

API pri prvom pokretanju sam kreira bazu i upisuje testne podatke.

## Pristupni podaci

| Kontekst | Korisničko ime | Lozinka |
|---|---|---|
| Desktop verzija (Admin) | desktop | test |
| Mobilna verzija (Client) | mobile | test |
| Blokirana klijentica (Client) | blokirana | test |

Za plaćanje se koristi Stripe testna kartica `4242 4242 4242 4242`, bilo koji budući datum i bilo koji CVC.

Emailovi svih testnih korisnika stižu u sandučić naveden u `SMTP_USERNAME`.

## Nova migracija

```
docker run --rm -v "$PWD:/app" -w /app mcr.microsoft.com/dotnet/sdk:10.0 sh -c "dotnet tool restore && dotnet restore Herzz.slnx && dotnet ef migrations add NazivMigracije --project src/Herzz.Services --startup-project src/Herzz.API --output-dir Database/Migrations"
```
