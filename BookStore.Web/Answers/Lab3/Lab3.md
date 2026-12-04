# Laboratorium 3 - Zadania i odpowiedzi

### Zadanie B1. Tabela wszystkich adresów aplikacji
- 
Tabela wygenerowana przez akcję `/Home/Routes`:

| Adres | Kontroler.Akcja | Metoda HTTP |
|---|---|---|
| `/Admin/Authors/Create` | `Authors.Create` | GET |
| `/Admin/Authors/Create` | `Authors.Create` | POST |
| `/Admin/Authors/Index` | `Authors.Index` | ANY |
| `/Admin/Dashboard/Index` | `Dashboard.Index` | ANY |
| `/Book/Archive` | `Book.Archive` | ANY |
| `/Book/ByIsbn` | `Book.ByIsbn` | ANY |
| `/Book/ByYear` | `Book.ByYear` | ANY |
| `/Book/Create` | `Book.Create` | GET |
| `/Book/Create` | `Book.Create` | POST |
| `/Book/Details/{id:int}` | `Book.Details` | GET |
| `/Book/Echo` | `Book.Echo` | ANY |
| `/Book/Health` | `Book.Health` | ANY |
| `/Book/Hello` | `Book.Hello` | ANY |
| `/Book/Import` | `Book.Import` | POST |
| `/Book/Index` | `Book.Index` | ANY |
| `/Book/Inspect` | `Book.Inspect` | ANY |
| `/Book/Square` | `Book.Square` | ANY |
| `/Book/Status` | `Book.Status` | ANY |
| `/Book/Sum` | `Book.Sum` | ANY |
| `/Book/UserAgent` | `Book.UserAgent` | ANY |
| `/Home/Boom` | `Home.Boom` | ANY |
| `/Home/Docs` | `Home.Docs` | ANY |
| `/Home/Error` | `Home.Error` | ANY |
| `/Home/HttpStatus` | `Home.HttpStatus` | ANY |
| `/Home/Index` | `Home.Index` | ANY |
| `/Home/Privacy` | `Home.Privacy` | ANY |
| `/Home/Routes` | `Home.Routes` | ANY |

---

### Część D. Sprawdzenie middleware
1.
Nagłówki X-Elapsed-Ms i X-Request-Count w zakładce Network:
Odpowiedź: w naglowkach odpowiedzi pojawily sie oba pola, x-request-count rosnie przy kazdym odswiezeniu strony o 1 a x-elapsed-ms pokazuje czas przetworzenia zadania w milisekundach
2.
Przeniesienie UseMiddleware za UseStaticFiles() - które żądania zostaną pominięte?
Odpowiedź: pominiete zostana wszystkie zadania o pliki statyczne z folderu wwwroot (np bootstrap, site.css, jquery, favicon) bo middleware usestaticfiles obsluguje je i od razu zwraca odpowiedz przerywajac dalszy potok
3.
Short-circuit dla ścieżki `/blokada`:
Odpowiedź: po wejsciu na /blokada middleware ustawia kod 403 i robi return bez wywolania next dzieki czemu zadanie w ogole nie trafia do routingu ani kontrolerow

---

### Część F. Sprawdzenie stron błędów
1.
Wejście na `/nie-ma-takiej-strony` oraz `/Book/Details/9999`:
Odpowiedź: zamiast pustej strony przegladarki wyswietla sie nasz wlasny widok httpstatus z kodem 404, a w pasku adresu zostaje oryginalny wpisany url
2.
Wejście na `/Home/Boom`:
Odpowiedź: globalexceptionfilter lapie nieobsluzony wyjatek, loguje go w konsoli i zwraca widok error ze statusem 500
3.
`/Book/Status?code=418` z Lab 1 - co się teraz zmieniło w odpowiedzi na Zadanie C1 z Lab 1?
Odpowiedź: w lab 1 statuscode(418) zwracal pusta biala strone z samym naglowkiem http, a teraz dzieki usestatuscodepageswithreexecute aplikacja przechwytuje ten kod i renderuje normalny widok html z opisem bledu
