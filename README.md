# Salon Fryzjerski - System rezerwacji wizyt online

Aplikacja webowa oparta o wzorzec **ASP.NET Core MVC**, umożliwiająca klientom przeglądanie oferty usług fryzjerskich oraz rezerwację wizyt online, a administratorowi zarządzanie ofertą, grafikiem terminów i statusem rezerwacji.

Projekt został wykonany jako projekt semestralny z przedmiotu *Programowanie aplikacji internetowych MVC*.

---

## Funkcjonalności

### Użytkownik (rola `User`)
* Rejestracja nowego konta oraz logowanie (ASP.NET Core Identity).
* Przeglądanie dostępnych usług fryzjerskich (nazwa, opis, cena, czas trwania).
* Rezerwacja wybranej usługi na wolny termin z grafiku (z dynamicznym podglądem usługi, filtrowaniem godzin według daty, licznikiem znaków i walidację formularza).
* Podgląd listy własnych wizyt (**Moje rezerwacje**) wraz z ich aktuanym statusem.
* Edycja aktywnych przyszłych rezerwacji (zmiana usługi, terminu lub uwag) oraz ich anulowanie (z automatycznym zwolnieniem terminu w grafiku).
* Usuwanie anulowanych lub odrzuconych wizyt z historii.

### Administrator (rola `Admin`)
* **Dashboard administratora** - podgląd liczby aktywnych i oczekujących rezerwacji, liczby usług, dostępnych przyszłych terminów oraz listy ostatnich wizyt.
* **Zarządzanie usługami (CRUD)** - dodawanie, edycja i usuwanie usług fryzjerskich.
* **Zarządzanie grafikiem terminów (CRUD)** - dodawanie, edycja i usuwanie dostępnych dat i godzin wizyt.
* **Zarządzanie rezerwacjami** - filtrowanie po statusie, wyszukiwanie na żywo po kliencie lub usłudze oraz zatwierdzanie i odrzucanie wizyt (odrzucenie automatycznie zwalnia przyszły termin).

---

## Wykorzystane technologie

* **Backend:** .NET 10, ASP.NET Core MVC (C#)
* **Baza danych i ORM:** Entity Framework Core 10 (Code First, migracje, relacje, Seeder) + SQL Server LocalDB
* **Autoryzacja i uwierzytelnianie:** ASP.NET Core Identity (role `Admin` i `User`)
* **Frontend:** Razor Views (`_Layout`, widoki częściowe `Partials`, Tag Helpers), Bootstrap 5, autorski ciemny motyw CSS (`site.css`), czysty JavaScript (`site.js`)

---

## Model bazy danych

Aplikacja korzysta z czterech powiązanych encji:
* **`AppUser`** (rozszerzenie `IdentityUser`) - dane konta użytkownika (`FirstName`, `LastName`, `Email`) oraz relacja 1:N z rezerwacjami.
* **`Service`** - usługa fryzjerska (`Name`, `Description`, `Price`, `DurationMinutes`).
* **`TimeSlot`** - termin w grafiku salonu (`StartTime`, `IsAvailable`).
* **`Reservation`** - rezerwacja łącząca użytkownika (`UserId`), usługę (`ServiceId`), termin (`TimeSlotId`, `Date`), status (`Pending`, `Approved`, `Rejected`, `Cancelled`) oraz opcjonalne uwagi (`Notes`).

---

## Konta testowe (Seeder)

Przy pierwszym uruchomeiniu aplikacja automatycznie tworzy role, przykładowe usługi (5 pozycji), wolne terminy na najbliższe 5 dni oraz dwa konta testowe:

| Rola | E-mail | Hasło |
| :--- | :--- | :--- |
| **Administrator** | `admin@salon.pl` | `Admin123!` |
| **Klient** | `klient@salon.pl` | `Klient123!` |

---

## Uruchomienie projektu lokalnie

### Wymagania wstępne
* [.NET 10 SDK](https://dotnet.microsoft.com/)
* SQL Server LocalDB (instalowany domyślnie z Visual Studio / SQL Server Express)
* Narzędzie `dotnet-ef` (jeśli nie jest zainstalowane: `dotnet tool install --global dotnet-ef --version 10.0.*`)

### Kroki uruchomienia
1. Sklonuj repozytorium i przejdź do folderu projektu:
   ```bash
   git clone https://github.com/Sprintella/SalonFryzjerski.git
   cd SalonFryzjerski
   ```
2. Zastosuj migrację, aby utworzyć lokalną bazę danych:
   ```bash
   dotnet ef database update
   ```
3. Uruchom aplikację:
   ```bash
   dotnet run
   ```
4. Otwórz w przeglądarce adres wyświetlony w terminalu (np. `http://localhost:5000` lub `http://localhost:7142`). Baza danych zostanie automatycznie uzupełniona danymi startowymi.

---

## Struktura projektu

```text
SalonFryzjerski/
├── Controllers/       # Kontrolery MVC (Home, Account, Reservations, Admin*)
├── Data/              # ApplicationDbContext oraz DbSeeder
├── Migrations/        # Migracje Entity Framework Core
├── Models/            # Encje domenowe (AppUser, Service, TimeSlot, Reservation)
├── ViewModels/        # Modele widoków dla formularzy i Dashboardu
├── Views/             # Widoki Razor oraz widoki częściowe (Shared/)
├── wwwroot/           # Pliki statyczne (ciemny motyw site.css, site.js, Bootstrap)
```