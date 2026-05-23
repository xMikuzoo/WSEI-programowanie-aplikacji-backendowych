# Parking Management — Backend API

System zarządzania parkingiem realizowany jako projekt zaliczeniowy z przedmiotu **Programowanie aplikacji backendowych** (WSEI). Zgodny z wymaganiami labów 2-8 (Parking) oraz wytycznymi globalnymi (clean architecture, EF + SQLite, Identity z ownership, JWT z refresh tokenem, seedery, testy integracyjne).

## Autor

**Wojciech Król**

## Repozytorium

GitHub: <https://github.com/xMikuzoo/WSEI-programowanie-aplikacji-backendowych>

## Zrealizowane funkcje

- **Czysta architektura** z podziałem na `AppCore` (domena, DTO, walidatory, serwisy, polityki), `Infrastructure` (EF + SQLite, Memory, Identity, JWT, seedery), `WebApi` (kontrolery, exception handler) i `Tests` (jednostkowe + integracyjne).
- **Encje domenowe parkingu** — `Vehicle`, `ParkingGate` (z `GateType`), `ParkingSession`, `ParkingTariff`, `CameraCapture` (z `CaptureType`), wszystkie dziedziczące po `EntityBase` z Guid Id.
- **Generyczne repozytorium i Unit of Work** — `IGenericRepository<T>` z paginacją (`PagedResult<T>`), `IParkingUnitOfWork` grupujący wszystkie repozytoria.
- **Dwie implementacje warstwy danych**:
  - `Infrastructure/Memory/` — repozytoria in-memory (Singleton, dla szybkich testów jednostkowych).
  - `Infrastructure/EntityFramework/` — repozytoria EF Core + SQLite (Scoped, produkcja), z migracją `InitialCreate` i `HasData` dla 2 bramek + taryfy.
- **Mapowanie encja → DTO** przez `implicit operator` (lab 3) — bez AutoMappera, czysty C#.
- **Walidacja FluentValidation** z auto-walidacją w pipeline ASP.NET — `CreateGateDto`, `UpdateGateDto`, `CreateTariffDto`, `CreateCameraCaptureDto`.
- **Globalna obsługa wyjątków** (`ProblemDetailsExceptionHandler` + `IExceptionHandler`) zwracająca RFC 7807 ProblemDetails dla `GateNotFoundException` (400), `KeyNotFoundException` (404), `ForbiddenOperationException` (403), `AuthenticationFailedException` (401).
- **Identity** (`AppUser : IdentityUser, ISystemUser` + `AppRole : IdentityRole`) z polami `FirstName/LastName/FullName/Department/Status/CreatedAt/LastLoginAt/DeactivatedAt`, metodami `Activate/Deactivate/TouchLastLogin`.
- **JWT z rotującym refresh tokenem** — `AuthService` (login, refresh, revoke), claims `NameIdentifier/Email/GivenName/Surname/department/status/role × N/jti/iat`, `RefreshToken` jako encja persystowana w SQLite.
- **Polityki autoryzacji** (`AdminOnly`, `ParkingOperator`, `RegisteredUser`, `ActiveUser`) zarejestrowane przez `AddJwt` w module Infrastructure.
- **Ownership encji** — `CreatedByUserId` na `ParkingGate` i `CameraCapture`; edycja/usuwanie tylko przez autora lub `Administrator` (zgodnie z wytycznymi globalnymi).
- **Endpointy REST**:
  - `AuthController` — `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/revoke`, `GET /api/auth/me`.
  - `GatesController` — `GET /api/gates` (paged), `GET /api/gates/{id}`, `POST /api/gates`, `PUT /api/gates/{id}`, `PATCH /api/gates/{id}/status`, `POST /api/gates/{gateId}/captures`, `GET /api/gates/{gateId}/captures`, `DELETE /api/gates/{gateId}/captures/{captureId}`.
- **Seedery z `Order`** uruchamiane przy starcie w trybie Development:
  - `IdentityDbSeeder` (Order=1) — role i 3 użytkowników z różnymi rolami.
  - `ParkingDataSeeder` (Order=2) — przykładowe auta, capture, aktywna sesja.
- **Testy jednostkowe** (xUnit, 20 sztuk) — repozytoria generyczne i wyspecjalizowane (Vehicle, ParkingGate, ParkingSession, CameraCapture).
- **Testy integracyjne** (10 sztuk) — `WebApplicationFactory<Program>` + SQLite `:memory:`, pokrywające login/refresh/revoke, autoryzację GET/POST gates, ownership 403, captures end-to-end.
- **Dokumentacja przepływu manualnego** w `WebApi/WebApi.http` (login → bearer → CRUD).

## Wymagania

- .NET SDK 9.0
- `dotnet-ef` jako narzędzie globalne (`dotnet tool install --global dotnet-ef`)

## Struktura projektu

```
.
├── AppCore          # warstwa domeny i logiki biznesowej (encje, DTO, walidatory, serwisy, polityki)
├── Infrastructure   # adaptery utrwalania (EF Core + SQLite, Memory), Identity, JWT, seedery
├── WebApi           # ASP.NET Core Web API (kontrolery, Program.cs, appsettings.json)
└── Tests            # xUnit (testy jednostkowe + integracyjne z WebApplicationFactory)
```

Kluczowe wzorce:

- **Generic repository + Unit of Work** — `IGenericRepository<T>`, `IParkingUnitOfWork` (lab 2-3).
- **Implicit cast operators** dla mapowania encja → DTO (lab 3).
- **FluentValidation** z auto-walidacją w pipeline (lab 4).
- **Global exception handler** zwracający ProblemDetails dla wyjątków domenowych (lab 5).
- **Identity** (AppUser, AppRole) + **JWT** z rotującym refresh tokenem (lab 6-7).
- **Authorization policies** (`AdminOnly`, `ParkingOperator`, `RegisteredUser`, `ActiveUser`) + ownership (`CreatedByUserId`).
- **Seedery z `Order`** wykonywane na starcie aplikacji w trybie Development.

## Uruchomienie

```bash
# 1) Sklonuj repozytorium
git clone https://github.com/xMikuzoo/WSEI-programowanie-aplikacji-backendowych.git
cd WSEI-programowanie-aplikacji-backendowych

# 2) Przywróć zależności i zbuduj solucję
dotnet restore
dotnet build

# 3) Uruchom serwer w trybie Development (port wg WebApi/Properties/launchSettings.json — domyślnie http://localhost:5192)
dotnet run --project WebApi
```

W trybie Development `Program.cs` sam wywołuje `Database.MigrateAsync()` (tworzy `WebApi/parking.db`) oraz uruchamia kolejno seedery (role + użytkownicy + przykładowe dane parkingu). **Nie ma potrzeby ręcznego wywoływania `dotnet ef database update`** — wystarczy `dotnet run`.

Jeśli chcesz zarządzać migracjami ręcznie (np. dodać kolejną migrację), użyj:

```bash
# Dodanie nowej migracji
dotnet ef migrations add NazwaMigracji --project Infrastructure --startup-project WebApi

# Aplikacja migracji bez uruchamiania serwera
dotnet ef database update --project Infrastructure --startup-project WebApi
```

Po uruchomieniu otwórz `WebApi/WebApi.http` w VS / Riderze i wykonaj `POST /api/auth/login` z danymi admina (`admin@app.pl` / `Admin@123!`), aby uzyskać token JWT do dalszych żądań.

### Konfiguracja JWT secret

`appsettings.json` zawiera puste `Jwt:SecretKey` — to celowy placeholder. Realna wartość dla developera jest w `appsettings.Development.json` (nakładane na `appsettings.json` przy `ASPNETCORE_ENVIRONMENT=Development`). W produkcji ustaw zmienną środowiskową `Jwt__SecretKey` (podwójny podkreślnik = separator sekcji). Brak ustawionego klucza powoduje `InvalidOperationException` na starcie — aplikacja nie ruszy bez świadomego sekretu.

## Konta seedowane

| Email           | Hasło           | Rola            | Zakres                        |
| --------------- | --------------- | --------------- | ----------------------------- |
| admin@app.pl    | `Admin@123!`    | Administrator   | wszystko, bypassuje ownership |
| operator@app.pl | `Operator@123!` | ParkingOperator | CRUD bramek i camera captures |
| user@app.pl     | `User@123!`     | RegisteredUser  | tylko odczyt stanu parkingu   |
| manager@app.pl  | `Manager@123!`  | Manager         | raporty i analityka           |

## Polityki autoryzacji (mapowanie endpointów)

| Endpoint                                   | Metoda   | Polityka                        |
| ------------------------------------------ | -------- | ------------------------------- |
| `/api/auth/login`, `/api/auth/refresh`     | POST     | AllowAnonymous                  |
| `/api/auth/revoke`, `/api/auth/me`         | POST/GET | Authorize (any role)            |
| `/api/gates`, `/api/gates/{id}`            | GET      | `RegisteredUser`                |
| `/api/gates/{gateId}/captures` (lista)     | GET      | `RegisteredUser`                |
| `/api/gates`                               | POST     | `ParkingOperator`               |
| `/api/gates/{id}`                          | PUT      | `ParkingOperator` + owner/admin |
| `/api/gates/{id}/status`                   | PATCH    | `ParkingOperator` + owner/admin |
| `/api/gates/{gateId}/captures`             | POST     | `ParkingOperator`               |
| `/api/gates/{gateId}/captures/{captureId}` | DELETE   | `ParkingOperator` + owner/admin |
| `/api/reports/revenue`                     | GET      | `ManagerOnly` (Manager OR Admin)|
| `/api/reports/occupancy`                   | GET      | `ManagerOnly`                   |
| `/api/reports/sessions`                    | GET      | `ManagerOnly`                   |

Brak tokenu → 401. Polityka niespełniona → 403. Brak właściciela (np. bramka z `HasData`) traktowany jest jako „dostęp dla każdego zalogowanego".

## Raporty managera (Task 25)

Trzy endpointy raportowe pod `/api/reports/` chronione polityką `ManagerOnly` (Manager OR Administrator). Każdy obsługuje **3 formaty** wyjściowe wybierane query-paramem `format=Json|Csv|Pdf`:

| Endpoint            | Parametry                                                            | Opis                                                              |
| ------------------- | -------------------------------------------------------------------- | ----------------------------------------------------------------- |
| `GET /api/reports/revenue`   | `from`, `to`, `period=Daily\|Monthly`, `format`                | Suma `ParkingFee` z zamkniętych sesji, grupowana dzień/miesiąc.  |
| `GET /api/reports/occupancy` | `from`, `to`, `format`                                         | Liczba aktywnych sesji per godzina + peak hour.                  |
| `GET /api/reports/sessions`  | `from`, `to`, `licensePlate?`, `gateName?`, `format`           | Zestawienie sesji filtrowane po pojeździe lub bramce.            |

Przykład:
```
GET /api/reports/revenue?from=2026-04-23&to=2026-05-23&period=Daily&format=Csv
Authorization: Bearer <token managera>
→ 200 OK, Content-Type: text/csv, attachment: report.csv
```

**Eksport:**
- `Json` (default) — natywna serializacja przez ASP.NET.
- `Csv` — separator `;`, `InvariantCulture`, `UTF-8`, w nagłówku komentarze z zakresem i totalami.
- `Pdf` — QuestPDF (community license, free non-commercial), A4 z tabelą i podsumowaniem w stopce.

Architektura: każdy format to osobna implementacja `IReportExporter` zarejestrowana w DI; kontroler dobiera ją przez `IEnumerable<IReportExporter>.Single(e => e.Format == ...)` (plugin pattern). Dodanie XLSX wymaga jednej klasy + jednego `AddScoped`, bez zmian w kontrolerze.

**Dane testowe:** `ParkingDataSeeder` przy starcie w trybie Development dorzuca 18 historycznych zamkniętych sesji rozrzuconych po ostatnich 30 dniach (peak hours 8-10, 16-18; stawka 5 PLN/h capped 50 PLN) — generacja deterministyczna (`Random(42)`), więc raporty mają reprodukowalne dane.

## Testowanie ręczne (WebApi.http)

`WebApi/WebApi.http` zawiera kompletny przepływ:

1. POST `/api/auth/login` — wklej `accessToken` i `refreshToken` do zmiennych nagłówkowych.
2. GET `/api/gates` z `Authorization: Bearer {{accessToken}}` → lista bramek.
3. POST `/api/gates` jako operator → 201.
4. POST `/api/auth/refresh` z parą tokenów → nowy access + refresh (stary refresh unieważniony).

## Testy

```bash
dotnet test
```

- **26 testów jednostkowych**:
  - repozytoria — `MemoryGenericRepositoryTest`, `InMemoryVehicleRepositoryTest`, `InMemoryParkingGateRepositoryTest`, `InMemoryParkingSessionRepositoryTest`, `InMemoryCameraCaptureRepositoryTest`,
  - serwis autoryzacji — `AuthServiceTests` z Moq na `UserManager<AppUser>` + realny `ParkingDbContext` na SQLite `:memory:` (login happy path, błędne hasło, konto nieaktywne, brak użytkownika, revoke aktywnego i nieistniejącego tokenu).
- **19 testów integracyjnych** (`Tests/Integration/`):
  - `AuthControllerTests` (4) — login admin/manager, błędne hasło, refresh tokenu.
  - `GatesControllerTests` (5) — auth, 404, RegisteredUser może czytać, ParkingOperator tworzy.
  - `CameraCapturesTests` (2) — capture na istniejącej i nieistniejącej bramce.
  - `ReportsControllerTests` (8) — auth 401/403, JSON/CSV/PDF, filtr po pojeździe, occupancy 24h, invalid range → 400.
  - `ParkingAppTestFactory` używa SQLite w trybie `:memory:` z otwartym połączeniem na czas trwania klasy testowej.

## Architektura warstw

```
WebApi (controllers, exception handler, JWT setup)
   ↓ zależy od
AppCore (encje, DTO, IUnitOfWork, IParkingGateService, IAuthService, walidatory, polityki)
   ↑
Infrastructure (EF Core + SQLite, Identity, Memory*, JWT/AuthService, seedery, moduły DI)
```

Serwis `ParkingGateService` (`AppCore/Services/`) zależy wyłącznie od `IParkingUnitOfWork` — dzięki temu jeden kod obsługuje zarówno wariant EF (`AddParkingEfModule`) jak i wariant w pamięci (`AddParkingMemoryModule`).
