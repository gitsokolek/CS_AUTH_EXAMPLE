# Moduł 04: książki i wypożyczenia (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/Books`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [adresy API](contracts/api.md), [klasy i metody](contracts/code.md)

Na tym przykładzie widać, jak działają uprawnienia zapisane w JWT: bibliotekarz dodaje książki, a klient wypożycza ich tyle, na ile pozwala jego status. Opisuje historie 3, 4 i 6 z [całej specyfikacji](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

### Książki

- **FR-401**: Klient i bibliotekarz widzą listę wszystkich książek w kolejności dodania.
- **FR-402**: Bibliotekarz dodaje książkę, podając tytuł i autora. Nie podaje liczby egzemplarzy. Każde z pól ma od 1 do 200 znaków, a spacje z brzegów znikają.

### Wypożyczenia

- **FR-403**: Klient widzi książki, które ma u siebie, oraz swój limit.
- **FR-404**: Klient sam wypożycza książkę z listy i sam ją oddaje.
- **FR-405**: Limit zależy od statusu:

| Status | Ile książek naraz |
|---|---|
| bronze | 3 |
| silver | 5 |
| gold | 10 |
| platinum | 15 |

- **FR-406**: Status do obliczenia limitu pochodzi z JWT, a nie z bazy. Dlatego zmiana statusu działa dopiero z nowym biletem. Na tym polega demo.
- **FR-407**: Gdy admin obniży status, klient zatrzymuje książki, które już ma. Nowych nie wypożyczy, dopóki nie zejdzie poniżej limitu.
- **FR-408**: Jeden klient nie może mieć dwa razy tej samej książki, ale wielu klientów może ją mieć jednocześnie. Systemu nie obchodzi, ile jest egzemplarzy.
- **FR-409**: Klient nie zobaczy cudzych wypożyczeń i nie odda cudzej książki. Próba kończy się kodem 404, żeby nie zdradzać, że takie wypożyczenie istnieje.
- **FR-410**: Kilka żądań wysłanych w tej samej chwili nie przekroczy limitu.

## Przypadki brzegowe (Edge Cases)

- Książka o podanym numerze nie istnieje: 404.
- Tytuł z samych spacji to brak tytułu: 400.
- Dwie książki o tym samym tytule i autorze są dozwolone. To po prostu dwa wpisy.

## Po czym poznać sukces (Success Criteria)

- **SC-401**: Klient ze statusem bronze wypożyczy dokładnie trzy książki, a po zmianie na gold i nowym JWT dziesięć.
- **SC-402**: Pięć jednoczesnych prób wypożyczenia przy statusie bronze daje dokładnie trzy książki.

## Założenia (Assumptions)

- Nie ma terminów oddania, kar ani historii wypożyczeń.
- Książek nie da się kasować ani poprawiać, bo wymagania o to nie proszą.
- Admin nie widzi książek. Wymagania dają mu tylko konta i statusy.
