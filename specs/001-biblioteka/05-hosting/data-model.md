# Model danych modułu 05 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Ten moduł niczego nie zapisuje w bazie. Ma za to dane, które żyją w pamięci programu:

| Co | Gdzie żyje | Jak długo |
|---|---|---|
| ustawienia | wczytane przy starcie z [plików i zmiennych](contracts/configuration.md) | do wyłączenia programu |
| liczniki prób logowania | pamięć, osobny licznik dla każdego adresu IP | minutę od pierwszej próby, potem licznik zaczyna od zera |
| dziennik | okno konsoli | do zamknięcia okna |

## Nazwy w API

Metoda `ToApiName` zamienia wartość wyliczenia na słowo od małej litery:

| C# | API |
|---|---|
| `Role.Admin`, `Role.Librarian`, `Role.Client` | `admin`, `librarian`, `client` |
| `ClientStatus.Bronze`, `Silver`, `Gold`, `Platinum` | `bronze`, `silver`, `gold`, `platinum` |

Te same słowa są w JSON, JWT, adresach API i nazwach ciasteczek.
