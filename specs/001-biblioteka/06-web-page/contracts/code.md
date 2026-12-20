# Funkcje i metody na stronie

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu JavaScript. Dane strony opisuje [model danych](../data-model.md), a wiadomości [kontrakt strony](ui.md).

## `js/jwt.js`

| Element | Po co |
|---|---|
| `export function readClaims(token)` | Odczytuje napisy (fachowo „claims”) zapisane w JWT. |

## `js/session.js`

| Element | Po co |
|---|---|
| `async function read(response)` | Odczytuje odpowiedź serwera albo zgłasza błąd z wyjaśnieniem dla człowieka. |
| `export class Session` | Pilnuje JWT jednej roli i rozmawia z serwerem. To najważniejsza klasa na stronie. |
| `constructor(role, onToken, onEvent)` | Tworzy sesję dla jednej roli. |
| `async login(login, password)` | Loguje użytkownika. |
| `async register(login, password)` | Zakłada konto klienta i od razu go loguje. |
| `async refresh()` | Wymienia refresh token na nowy JWT. |
| `async logout()` | Wylogowuje użytkownika. |
| `async call(method, path, body)` | Wysyła żądanie z JWT, a gdy JWT jest nieważny, odświeża go i próbuje jeszcze raz. |
| `async #send(method, path, body, token)` | Wysyła jedno żądanie do serwera. |
| `#remember(answer)` | Zapamiętuje nowy JWT i zawiadamia o nim stronę. |
| `#forget()` | Zapomina JWT i zawiadamia o tym stronę. |

## `js/app.js`

| Element | Po co |
|---|---|
| `function readForm(form)` | Zamienia wypełniony formularz na zwykły obiekt. |
| `function createLibrary()` | Tworzy dane i zachowanie całej strony. |
| `async init()` | Przygotowuje stronę do pracy. |
| `receive(token, seconds)` | Przyjmuje nowy JWT albo wiadomość, że JWT już nie ma. |
| `tick()` | Odlicza czas do końca ważności JWT. |
| `async renew()` | Odświeża JWT i listy na stronie. |
| `async attempt(action, success)` | Wykonuje jedną czynność, odświeża listy i mówi, jak poszło. |
| `async submit(form, action, success)` | Wysyła dane z formularza i czyści go, gdy wszystko się udało. |
| `async load()` | Pobiera z serwera listy potrzebne na tej stronie. |
| `shows(role)` | Mówi, czy pokazać część strony przeznaczoną dla podanej roli. |
| `roleName(role)` | Podaje polską nazwę roli. |
| `logIn(form)` | Loguje użytkownika. |
| `register(form)` | Zakłada konto klienta i loguje go. |
| `logOut()` | Wylogowuje użytkownika. |
| `changeOwnPassword(form)` | Zmienia hasło zalogowanemu użytkownikowi. |
| `borrow(book)` | Wypożycza książkę. |
| `giveBack(loan)` | Oddaje książkę. |
| `hasBook(bookId)` | Mówi, czy klient ma już tę książkę. |
| `addBook(form)` | Dodaje książkę do kolekcji. |
| `changeStatus(client, status)` | Zmienia status klienta. |
| `addStaff(form)` | Dodaje admina albo bibliotekarza. |
| `async deleteAccount(account)` | Kasuje konto admina albo bibliotekarza, ale dopiero po drugim kliknięciu. |
| `setPassword(form)` | Ustawia nowe hasło innemu użytkownikowi. |
| `otherAccounts()` | Podaje wszystkie konta oprócz własnego. |
| `badge()` | Tworzy napis do lewego górnego rogu. |
| `claimRows()` | Przygotowuje wiersze tabelki z napisami z JWT. |
| `say(text, failed = false)` | Pokazuje wiadomość na górze strony. |
| `log(text)` | Dopisuje zdarzenie do dziennika na stronie. |
