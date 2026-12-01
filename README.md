

# NotesApi

To proste API do tworzenia i zarządzania własnymi notatkami. Zostało zrobione w ASP.NET Core 8 i pozwala użytkownikom rejestrować się, logować oraz dodawać, wyświetlać, edytować i usuwać swoje notatki.

- **Rejestracja:** `/register`
- **Logowanie:** `/login` – po zalogowaniu zwracany jest token JWT.
- **Notatki:** `/notes` – dostęp do notatek mają tylko zalogowani użytkownicy i każdy może zarządzać wyłącznie swoimi notatkami.

Projekt korzysta z SQLite i Entity Framework Core.

## Użyte pakiety

- `Microsoft.EntityFrameworkCore` – obsługa bazy danych.
- `Microsoft.EntityFrameworkCore.Sqlite` – połączenie z bazą SQLite.
- `Microsoft.EntityFrameworkCore.Design` – tworzenie i obsługa migracji.
- `Microsoft.AspNetCore.Authentication.JwtBearer` – logowanie i autoryzacja za pomocą tokenów JWT.
- `Swashbuckle.AspNetCore` – Swagger do testowania API.

## Jak uruchomić?

1. Otworzyć projekt `NotesApi.csproj` w Visual Studio.
2. Przywrócić pakiety.
3. Uruchomić projekt.

4. Po uruchomieniu aplikacji przez Visual Studio 2026

Odpali się nam program w przeglądarce np. https://localhost:63063/
Po https://localhost:63063/ należy dopisać swagger
https://localhost:port/swagger



Po zalogowaniu trzeba użyć otrzymanego tokenu JWT, żeby korzystać z funkcji związanych z notatkami.

Baza danych aktualizuje się automatycznie przy uruchomieniu projektu dzięki migracjom EF Core.
