# Laboratorium 2 - Zadania i odpowiedzi

### Zadanie B1
- 
Co się stanie, gdy widok zdefiniuje sekcję, której layout nie renderuje?
Odpowiedź: aplikacja wyrzuci wyjatek invalidoperationexception w trakcie ladowania strony bo framework wymaga zeby zadeklarowana sekcja miala swoj odpowiednik rendersection w layoucie

---

### Zadanie E1. Walidacja ISBN
- 
Dlaczego sumę kontrolną zostawiamy jako opcję?
Odpowiedź: zeby nie zablokowac importu starych danych z bazy gravity w lab 5 bo czesc istniejacych tam rekordow ma numery niespelniajace sumy kontrolnej i nie daloby sie ich potem edytowac

---

### Sprawdzenie
1.
Wyślij pusty formularz - co się dzieje?
Odpowiedź: od razu pod polami wyskakuja czerwone bledy bez przeladowania strony bo dziala walidacja po stronie przegladarki przez skrypty jquery unobtrusive
2.
Wyłącz JavaScript i wyślij ponownie:
Odpowiedź: strona sie przeladowuje z wyslanym postem ale formularz wraca z wpisanymi danymi i bledami bo tym razem weryfikacje zrobil modelstate na serwerze
3.
Eksperyment z Post-Redirect-Get (PRG):
- Ile razy książka została dodana po F5?
  Odpowiedź: tylko raz bo redirect zmienia metode na get i odswiezenie strony powtarza tylko geta na liste
- Co się dzieje po F5, gdy zamiast RedirectToAction użyjemy View("Index", ...)?
  Odpowiedź: przegladarka pyta o ponowne wyslanie formularza i kazde kolejne f5 dodaje duplikat tej samej ksiazki
4.
Rola atrybutów data-val-*:
Odpowiedź: tag helpery generuja je w htmlu na podstawie adnotacji z c# zeby biblioteki js w przegladarce wiedzialy jakie reguly walidacji maja sprawdzac przed wyslaniem forma

---

### Zadania do samodzielnego wykonania
1.
Atrybut [RegularExpression] dla kodu wydawcy:
Odpowiedź: dodano pole publishercode z wyrazeniem regularnym formatu 3 litery myslnik 4 cyfry, przy wpisaniu zlych znakow formularz blokuje wysylke i pokazuje komunikat bledu
2.
Walidacja IValidatableObject (książka sprzed 1900 r. a cena > 100 zł):
- Gdzie wyświetlić komunikat (asp-validation-summary)?
  Odpowiedź: komunikat bledu mozna wyswietlic bezposrednio przy polu ceny wskazujac nameof price albo globalnie w divie asp-validation-summary na gorze formularza
3.
Sekcja Scripts z console.log oraz sekcja Footer w layoucie:
Odpowiedź: w widoku index dodano sekcje scripts wypisujaca log w konsoli f12 oraz sekcje footer ktora renderuje sie na samym dole strony zdefiniowana w layout

---

### Pytania kontrolne
1.
Dlaczego @Model.Title jest bezpieczne, a @Html.Raw(Model.Title) - nie?
Odpowiedź: model title automatycznie enkoduje znaki html chroniac przed atakami xss a html raw wkleja surowy tekst bez filtrowania wiec moze wykonac zlosliwy skrypt
2.
Czym różni się ViewBag/ViewData od TempData i kiedy które stosować?
Odpowiedź: viewdata i viewbag zyja tylko w ramach jednego biezacego zadania do przekazania danych do widoku a tempdata uzywa sesji i przetrwa jedno przekierowanie wiec nadaje sie idealnie pod wzorzec post redirect get
3.
Po co tworzyć model widoku, skoro istnieje encja? Wymień trzy powody.
Odpowiedź: zabezpiecza przed overpostingiem zeby uzytkownik nie nadpisal pol typu id, pozwala dodac reguly walidacji formularza inne niz ograniczenia w bazie i zawiera tylko te pola ktore realnie sa potrzebne na danym ekranie
4.
Co robi ModelState.IsValid i kiedy jest wykonywany?
Odpowiedź: sprawdza czy wszystkie przeslane w requescie dane przeszly pomyslnie walidacje atrybutow i typow, a wykonuje sie automatycznie tuz po zakonczeniu model bindingu a przed wejsciem do ciala akcji kontrolera