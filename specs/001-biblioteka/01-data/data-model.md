# Model danych modułu 01 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md) · [Klasy i metody](contracts/code.md)

Numery `Id` nadaje baza: 1, 2, 3 i dalej. Wyjątkiem jest sesja, która ma losowy `Guid`.

## Wyliczenia

| Wyliczenie | Wartości po kolei | Uwagi |
|---|---|---|
| `Role` | `Admin`, `Librarian`, `Client` | W bazie zapisana jako liczba 0, 1, 2. Od kolejności zależy układ listy kont. |
| `ClientStatus` | `Bronze`, `Silver`, `Gold`, `Platinum` | W bazie liczba 0–3. Nowy klient ma `Bronze`. |

## Tabela `Accounts` (klasa `Account`)

| Pole | Typ | Zasady |
|---|---|---|
| `Id` | int | klucz główny |
| `Login` | string | wymagany, unikalny, porównywany bez względu na wielkość liter (`NOCASE`) |
| `PasswordHash` | string | wymagany, skrót hasła razem z solą |
| `Role` | Role | wymagana, po założeniu konta się nie zmienia |
| `Status` | ClientStatus? | wartość ma tylko klient, u pracowników jest `null` |
| `Loans` | lista Loan | powiązanie jeden do wielu, po `Loan.AccountId` |

## Tabela `Sessions` (klasa `Session`)

| Pole | Typ | Zasady |
|---|---|---|
| `Id` | Guid | klucz główny, losowy numer sesji |
| `AccountId` | int | klucz obcy do `Accounts` |
| `Account` | Account | powiązanie z kontem |
| `RefreshTokenHash` | string | wymagany, skrót SHA-256 aktualnego refresh tokena (64 znaki szesnastkowe) |
| `ExpiresAt` | DateTimeOffset | wymagany, koniec sesji, ustalony przy logowaniu |

Jedna sesja to jeden wiersz. Skasowanie wiersza oznacza, że refresh token przestaje działać.

## Tabela `Books` (klasa `Book`)

| Pole | Typ | Zasady |
|---|---|---|
| `Id` | int | klucz główny |
| `Title` | string | wymagany |
| `Author` | string | wymagany |

## Tabela `Loans` (klasa `Loan`)

| Pole | Typ | Zasady |
|---|---|---|
| `Id` | int | klucz główny |
| `AccountId` | int | klucz obcy do `Accounts` |
| `BookId` | int | klucz obcy do `Books` |
| `Book` | Book | powiązanie z książką |

Para `AccountId` i `BookId` jest unikalna. Wiersz istnieje tylko wtedy, gdy książka jest wypożyczona. Przy oddaniu znika, więc historii wypożyczeń nie ma.

Skasowanie konta kasuje też jego sesje i wypożyczenia, bo EF Core ustawia usuwanie kaskadowe dla wymaganych powiązań.

## Ustawienia pierwszego admina (klasa `FirstAdminSettings`)

| Pole | Wiadomość, gdy brakuje |
|---|---|
| `Login` | „Ustaw FirstAdmin:Login, czyli login pierwszego admina.” |
| `Password` | „Ustaw FirstAdmin:Password, czyli hasło pierwszego admina.” |

Hasła pierwszego admina nie oceniamy pod względem siły, bo przykładowe `admin` by nie przeszło.

## Książki na start

Lista `StartingBooks`, w tej kolejności:

| Nr | Tytuł | Autor |
|---|---|---|
| 1 | Akademia pana Kleksa | Jan Brzechwa |
| 2 | Ania z Zielonego Wzgórza | Lucy Maud Montgomery |
| 3 | Bajki robotów | Stanisław Lem |
| 4 | Chłopcy z Placu Broni | Ferenc Molnár |
| 5 | Dzieci z Bullerbyn | Astrid Lindgren |
| 6 | Harry Potter i Kamień Filozoficzny | J.K. Rowling |
| 7 | Hobbit, czyli tam i z powrotem | J.R.R. Tolkien |
| 8 | Karolcia | Maria Krüger |
| 9 | Król Maciuś Pierwszy | Janusz Korczak |
| 10 | Krzyżacy | Henryk Sienkiewicz |
| 11 | Kubuś Puchatek | A.A. Milne |
| 12 | Lalka | Bolesław Prus |
| 13 | Lew, czarownica i stara szafa | C.S. Lewis |
| 14 | Mały Książę | Antoine de Saint-Exupéry |
| 15 | Pan Tadeusz | Adam Mickiewicz |
| 16 | Pinokio | Carlo Collodi |
| 17 | Przygody Tomka Sawyera | Mark Twain |
| 18 | Tajemniczy ogród | Frances Hodgson Burnett |
| 19 | W osiemdziesiąt dni dookoła świata | Juliusz Verne |
| 20 | W pustyni i w puszczy | Henryk Sienkiewicz |
