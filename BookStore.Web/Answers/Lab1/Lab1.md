# Laboratorium 1 – Zadania i odpowiedzi

### Zadanie A1. Rola elementów projektu
| Element | Rola |
|---|---|
| Program.cs | konfiguracja usług i potoku żądań (builder.Services…, app.Use…, MapControllerRoute), głowny punkt startowy aplikacji |
| Controllers/ | klasy obslugujace przychodzace żądania HTTP (metody akcji) i sterujace przepływem logiki|
| Models/ | klasy reprezentujące strukture danych biznesowych, modele widoków i obiekty transferu danych(DTO)|
| Views/ | szablony Razor (.cshtml) genereujące kod HTML; podkatalog views/shared zawiera szablon bazowy|
| wwwroot/ | pliki statyczne (CSS, JS, biblioteki) – jedyny katalog serwowany przez serwer bezposrednio pod adresem URL |
| appsettings.json | plik konfiguracyjny(połączenia do bazy, logowanie, parametry środowiska) |
| Properties/launchSettings.json | ustawienia profili uruchomieniowych(porty, zmienne środowiskowe) używane tylko lokalnie podczas developmentu)|

---

### Część B. Podgląd HTTP w przeglądarce

| Pytanie | Odpowiedź |
|---|---|
| Metoda żądania | GET |
| Kod statusu odpowiedzi | 200 OK |
| Content-Type odpowiedzi | text/html; charset=utf-8 |
| Nagłówek User-Agent żądania | Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/156.0.0.0 Safari/537.36 |
| Ile żądań wykonała strona łącznie i dlaczego więcej niż jedno? | 9 requestów, bo po pobraniu bazowego pliku HTML przeglądarka musi pobrac zasoby statyczne (pliki bootstrapa, site.css, favicon itp...) |

* Nieistniejący adres `/abc` – kod statusu: 404 NOT FOUND

---

### Zadanie C1
* Wywołaj `/Book/Status?code=404`, `?code=418`, `?code=500` i zanotuj w zakładce Network, jak przeglądarka je wyświetla:
    * `?code=404`: 404 NOT FOUND
    * `?code=418`: 418 I'm a teapot
    * `?code=500`: 500 Internal Server Error
* Czy `StatusCode(404)` pokazuje stronę błędu? Dlaczego nie? (wskazówka: wróć do tego pytania w Lab 3): Nie, strona wyswieta pusta strone. Metoda StatusCode(code) odsyła jedynie nagłowek ze statusem HTTP bez tresci w ciele odpowiedzi. 

---

### Część D. Sprawdzenie w Postmanie
* Wyślij ten sam POST z Content-Type: `text/plain`. Jaki kod statusu dostajesz? (415 Unsupported Media Type – powiązanie [FromBody] wymaga zgodnego Content-Type):
* Wyślij GET `/Book/Import`. Jaki kod? (405 Method Not Allowed):

---

### Zadania do samodzielnego wykonania
1. Dodaj akcję `Sum(int a, int b)` dostępną pod `/Book/Sum?a=2&b=3`, zwracającą 5. Co się stanie po `?a=x`? Jaki jest kod statusu i dlaczego (model binding)?
    * Odpowiedź: Na ekranie pojawi sie 3, status 200 OK, model binding nie potrafi przekonwertowac ciagu znakow "x" na int wiec przypisuje domyslnie 0
2. Dodaj akcję zwracającą nagłówek User-Agent klienta przez `Request.Headers.UserAgent`. Wywołaj ją z przeglądarki i z Postmana – porównaj wyniki:
    * Przeglądarka: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/156.0.0.0 Safari/537.36
    * Postman: PostmanRuntime/2.15.0
    * Porównanie: Przegladarka przesyla pelny ciag identyfikujacy  silnik renderujacy. system op oraz wersje przegladarki, a postman tylko sygnature swojego silnika uruchomieniowego
3. Dodaj akcję `Book/Health` zwracającą `Json(new { status = "ok", time = DateTime.Now })`. Zwróć uwagę na nagłówek Content-Type: application/json:
    * Zaobserwowany Content-Type:
      application/json; charset=utf-8

---

### Efekt do zaliczenia (Zrzuty ekranu)
* Zrzut ekranu zakładki Network dla `/Book/Echo?name=Ala`:

* Zrzut ekranu z Postmana pokazujący poprawny `POST /Book/Import` (200):

* Zrzut ekranu z Postmana pokazujący błąd 415:


---

### Pytania kontrolne
1. Czym różnią się metody GET i POST z punktu widzenia idempotentności i miejsca przekazywania danych?
    * Odpowiedź: GET jest idempotentny i przesyla dane jawnie w adresie URL, a POST nie jest idempotentny i przekazuje dane ukryte w ciele żądania
2. Co oznaczają kody 200, 302, 400, 401, 403, 404, 405, 415, 500?
    * 200: sukces, żądanie zostało poprawnie obslużone
    * 302: tymczasowe przekierowanie pod inny adres
    * 400: błędne żądanie klienta, np błąd składni
    * 401: brak uwierzytelniania, uzytkownik musi sie zalogowac 
    * 403: brak uprawnien do zasobu mimo zalogowania
    * 404: zasob nie istnieje pod wskazanym adresem
    * 405: niedozwolona metoda http dla tego endpointu
    * 415: zly format danych w ciele wzgledem content-type
    * 500: wewnetrzny nieobsluzony blad serwera
3. Skąd model binding wie, czy id pochodzi z ścieżki, czy z query string?
    * Odpowiedź: sprawdza najpierw segmenty trasy w url z routingu, a dopiero potem query string, wiec sciezka ma pierwszenstwo
4. Dlaczego pliki z wwwroot są dostępne pod adresem, a pliki z Controllers/ nie?
    * Odpowiedź: wwwroot wystawia publicznie middleware usestaticfiles zeby serwowac pliki, a w controllers jest prywatny kod c# do logiki aplikacji