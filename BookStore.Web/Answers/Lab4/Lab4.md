# Laboratorium 4 - Zadania i odpowiedzi

### Część C. Migracje i aktualizacja bazy
1.
Wygenerowany plik migracji `InitialCreate`:
Odpowiedź: w metodzie `Up` znajduje sie `migrationBuilder.CreateTable` tworzace tabele `Books` z kolumnami i indeksem unikalnym na `Isbn` oraz `migrationBuilder.InsertData` wrzucajace dane startowe (Solaris i Lalka)
2.
Podgląd pliku `bookstore.db`:
Odpowiedź: w bazie widoczne sa dwie tabele - `Books` z naszymi rekordami oraz `__EFMigrationsHistory` przechowujaca historie wykonanych migracji
3.
Logowanie zapytań SQL w konsoli:
Odpowiedź: po ustawieniu `Microsoft.EntityFrameworkCore.Database.Command` na `Information` w konsoli widac wygenerowane przez ef core surowe zapytania `SELECT`, `INSERT`, `UPDATE` i `DELETE` razem z czasem wykonania

---

### Część D. Serwis i wstrzykiwanie zależności
1.
Zadanie D1. Zamiana `AddScoped` na `AddSingleton` dla `IBookService`:
Odpowiedź: przy starcie aplikacji w trybie development kontener di rzuca wyjatek walidacji zakresow (captive dependency) bo serwis singleton nie moze wstrzykiwac obiektu o cyklu zycia scoped jakim jest `AppDbContext`
2.
Zadanie D2. Dlaczego kontroler zależy od `IBookService`, a nie od `AppDbContext`?
Odpowiedź: rozdziela logike prezentacji od dostepu do danych (zasada odwracania zaleznosci) i ulatwia pisanie testow jednostkowych w lab 7 bo zamiast stawiac prawdziwa baze danych mozna podlozyc prostego mocka lub faka tego interfejsu

---

### Weryfikacja
1.
Stronicowanie przy większej liczbie rekordów i wejście na `/Book?page=99`:
Odpowiedź: przy `pageSize=5` i kilkunastu ksiazkach lista dzieli sie na odpowiednie strony, a podanie strony spoza zakresu (`/Book?page=99`) zwraca po prostu pusta liste bez rzucania wyjatku
2.
Log SQL dla stronicowania:
Odpowiedź: w logach widac zapytanie z klauzulami `ORDER BY`, `LIMIT` oraz `OFFSET`, co potwierdza ze stronicowanie dzieje sie po stronie bazy sqlite a nie w pamieci aplikacji
3.
Różnica między zapytaniem z `AsNoTracking()` i bez niego:
Odpowiedź: samo zapytanie sql wysylane do bazy jest identyczne, ale dzieki `AsNoTracking()` ef core nie wrzuca pobranych encji do change trackera w pamieci (`ChangeTracker.Entries().Count()` wynosi 0), co przyspiesza czyste odczyty i oszczedza ram

---

### Zadania do samodzielnego wykonania
1.
Sortowanie (`sort=title|price|date`, `dir=asc|desc`) w `GetPageAsync`:
Odpowiedź: zaimplementowano dynamiczne sortowanie wylacznie przy uzyciu metod linq (`OrderBy` / `OrderByDescending`) bez sklejania surowych stringow sql
2.
Wyszukiwanie na wielu polach (tytuł lub ISBN):
Odpowiedź: dodano warunek `b.Title.Contains(search) || b.Isbn.Contains(search)` w linq, w logach widac ze ef core tlumaczy to na warunek `WHERE` wykonywany bezposrednio po stronie bazy danych
3.
Automatyczna migracja `Database.MigrateAsync()` przy starcie:
Odpowiedź: po zbudowaniu aplikacji tworzony jest tymczasowy zakres `app.Services.CreateScope()`, z ktorego pobierany jest `AppDbContext` i wywolywane `await db.Database.MigrateAsync()`, dzieki czemu baza aktualizuje sie sama przy uruchomieniu serwera