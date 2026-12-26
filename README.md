# Internship-6-Mailbox

Konzolna aplikacija za mailove (.NET 10, EF Core, PostgreSQL).

## Potrebno

- .NET 10 SDK
- PostgreSQL
- dotnet-ef

## Pokretanje

U `Mailbox.Presentation` napraviti `appsettings.json` i upisati svoje podatke za bazu:

```json
{
  "ConnectionStrings": {
    "Database": "Host=localhost;Port=5432;Database=mailbox;Username=postgres;Password=lozinka"
  }
}
```

Zatim iz roota projekta:

```
dotnet run --project Mailbox.Presentation
```

Migracije i seed se primjene same kod pokretanja.

## Korisnici iz seeda

Lozinka za sve: `lozinka123`

- admin@gmail.com (admin)
- ana@gmail.com
- marko@gmail.com
