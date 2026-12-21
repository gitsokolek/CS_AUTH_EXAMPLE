# Budowa stron dokumentacji (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Wygląd](styles.md) · [Zamiana Markdownu na HTML](zamiana.md)

Szkielet i stronę główną przepisuje się dokładnie, linijka po linijce. Tylko wcięcia nie mają znaczenia. Na stronach nad każdą linijką jest jeszcze komentarz, a tutaj komentarzy nie ma.

## Strony

Cztery strony o projekcie i osiem lekcji mają ten sam szkielet. Różnią się tym, co jest w tabeli. Treść to wszystko, co w podanym dokumencie stoi pod poziomą kreską, zamienione na HTML według [tabeli zamian](zamiana.md).

| Plik w folderze `docs` | Tytuł | Podtytuł | Skąd treść |
|---|---|---|---|
| `tokeny_jwt_-wymagania_projektu.html` | Wymagania projektu | Specyfikacja projektu | [requirements.md](../../../requirements.md) |
| `opis_plików.html` | Opis plików | Który plik za co odpowiada | [opis-plikow.md](opis-plikow.md) |
| `kolekcje_postman.html` | Kolekcje Postmana | Instrukcja obsługi | [kolekcje-postman.md](kolekcje-postman.md) |
| `uruchamianie_i_wyłączanie.html` | Uruchamianie i wyłączanie | Serwer krok po kroku | [uruchamianie.md](uruchamianie.md) |
| `lekcja_1_podstawy.html` | Lekcja 1. Przeglądarka, serwer i rozmowa między nimi | Teoria: jak strona rozmawia z serwerem | [lekcja-1.md](lekcja-1.md) |
| `lekcja_2_po_co_tokeny.html` | Lekcja 2. Po co są JWT i refresh tokeny | Teoria: bilet i kwit | [lekcja-2.md](lekcja-2.md) |
| `lekcja_3_życie_tokenów.html` | Lekcja 3. Wydawanie, odświeżanie i unieważnianie | Teoria: życie tokenów w kodzie | [lekcja-3.md](lekcja-3.md) |
| `lekcja_4_logowanie.html` | Lekcja 4. Wejście na stronę i logowanie | W aplikacji: pierwsze kroki | [lekcja-4.md](lekcja-4.md) |
| `lekcja_5_odświeżanie.html` | Lekcja 5. Gdy JWT wygasa: odświeżanie | W aplikacji: co 15 sekund | [lekcja-5.md](lekcja-5.md) |
| `lekcja_6_podróbki.html` | Lekcja 6. Podróbki, kradzieże i unieważnianie | W aplikacji: obrona przed oszustami | [lekcja-6.md](lekcja-6.md) |
| `lekcja_7_zbuduj_sam.html` | Lekcja 7. Zbuduj podobną aplikację | Przepis krok po kroku | [lekcja-7.md](lekcja-7.md) |
| `lekcja_8_sprawdzian.html` | Lekcja 8. Częste błędy i sprawdzian | Sprawdź, czy wszystko rozumiesz | [lekcja-8.md](lekcja-8.md) |

## Szkielet strony z treścią

```html
<!DOCTYPE html>
<html lang="pl">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>{tytuł} – Biblioteka</title>
  <link rel="stylesheet" href="dokumentacja.css">
</head>
<body>
  <nav class="pasek">
    <a class="powrot" href="index.html"><span class="strzalka" aria-hidden="true">←</span> Dokumentacja</a>
    <span class="marka">Biblioteka – demo JWT</span>
  </nav>
  <main class="tresc">
    <header>
      <h1>{tytuł}</h1>
      <p class="podtytul">{podtytuł}</p>
    </header>
    {treść}
  </main>
  <footer class="stopka">
    <p><a href="index.html">← Wróć do spisu dokumentów</a></p>
  </footer>
</body>
</html>
```

Strona, która ma własne reguły w [kontrakcie wyglądu](styles.md), ma je w elemencie `<style>` na końcu `<head>`. Dotyczy to też strony głównej.

## Strona główna

Ikony na kafelkach to rysunki z linii: podkładka z listą zadań, kartka z tekstem, papierowy samolot i przycisk zasilania. Kafelki lekcji mają zamiast ikony numer lekcji.

```html
<!DOCTYPE html>
<html lang="pl">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Biblioteka – dokumentacja projektu</title>
  <link rel="stylesheet" href="dokumentacja.css">
</head>
<body>
  <div class="strona">
    <header class="hero">
      <p class="okruszek">Dokumentacja projektu</p>
      <h1>Biblioteka – demo JWT i refresh tokenów</h1>
      <p class="podtytul">Mały web service w C#, który na prostym przykładzie biblioteki pokazuje logowanie, krótko żyjący token JWT i odświeżanie go refresh tokenem.</p>
      <ul class="fakty">
        <li><strong>Adres</strong> <code>https://localhost:7443</code></li>
        <li><strong>Pierwszy admin</strong> admin / admin</li>
        <li><strong>Technologia</strong> C# / .NET 11</li>
        <li><strong>JWT</strong> 15 sekund</li>
      </ul>
    </header>
    <nav class="kafelki" aria-label="Spis dokumentów">
      <a class="kafelek" href="tokeny_jwt_-wymagania_projektu.html">
        <span class="ikona" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M8 4H6a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2h-2"/>
            <rect x="8" y="2.6" width="8" height="3.4" rx="1"/>
            <path d="M8.5 12l1.4 1.4L12.7 10"/>
            <path d="M8.5 17l1.4 1.4L12.7 15"/>
            <path d="M15 12.5h2.5"/>
            <path d="M15 17.5h2.5"/>
          </svg>
        </span>
        <span class="etykieta">10 działów</span>
        <h2>Wymagania projektu</h2>
        <p>Pełna specyfikacja: cel, technologia, konta i uprawnienia, logowanie i tokeny, książki, interfejs, API, testy, zasady spec-kit oraz ta dokumentacja.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="opis_plików.html">
        <span class="ikona" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M14 3H8a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h8a2 2 0 0 0 2-2V7z"/>
            <path d="M14 3v4h4"/>
            <path d="M9.5 12.5h5"/>
            <path d="M9.5 15.5h5"/>
            <path d="M9.5 9.5h2"/>
          </svg>
        </span>
        <span class="etykieta">mapa kodu</span>
        <h2>Opis plików</h2>
        <p>Który plik za co odpowiada: konfiguracja tokenów, działanie po stronie serwera i klienta, na co uważać oraz czy w projekcie jest sesja.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="kolekcje_postman.html">
        <span class="ikona" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21.5 3.5 11 14"/>
            <path d="M21.5 3.5 15 21l-3.5-7L4.5 10.5z"/>
          </svg>
        </span>
        <span class="etykieta">3 kolekcje</span>
        <h2>Kolekcje Postmana</h2>
        <p>Instrukcja obsługi: gdzie leżą kolekcje, jak je zaimportować i uruchomić, jak działa samoczynne odświeżanie JWT i co zawiera każda z nich.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="uruchamianie_i_wyłączanie.html">
        <span class="ikona" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M12 3v9"/>
            <path d="M7 6.6a8 8 0 1 0 10 0"/>
          </svg>
        </span>
        <span class="etykieta">krok po kroku</span>
        <h2>Uruchamianie i wyłączanie</h2>
        <p>Jak uruchomić serwer w oknie CMD, pod jakim adresem i na jakim porcie jest strona oraz jak wyłączyć serwer.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
    </nav>
    <h2 class="dzial">Lekcje o tokenach</h2>
    <p class="wstep">Osiem lekcji po kolei: od rozmowy przeglądarki z serwerem do własnej aplikacji z logowaniem.</p>
    <nav class="kafelki" aria-label="Lekcje o tokenach">
      <a class="kafelek" href="lekcja_1_podstawy.html">
        <span class="ikona numer" aria-hidden="true">1</span>
        <span class="etykieta">teoria</span>
        <h2>Lekcja 1. Przeglądarka, serwer i rozmowa między nimi</h2>
        <p>Żądanie i odpowiedź, kody, nagłówki, ciasteczka, HTTPS oraz różnica między uwierzytelnianiem a autoryzacją.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_2_po_co_tokeny.html">
        <span class="ikona numer" aria-hidden="true">2</span>
        <span class="etykieta">teoria</span>
        <h2>Lekcja 2. Po co są JWT i refresh tokeny</h2>
        <p>Z czego składa się JWT, jak działa podpis i dlaczego potrzebne są dwa tokeny.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_3_życie_tokenów.html">
        <span class="ikona numer" aria-hidden="true">3</span>
        <span class="etykieta">teoria</span>
        <h2>Lekcja 3. Wydawanie, odświeżanie i unieważnianie</h2>
        <p>Całe życie tokenów krok po kroku, z klasami i metodami, które za nie odpowiadają.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_4_logowanie.html">
        <span class="ikona numer" aria-hidden="true">4</span>
        <span class="etykieta">w aplikacji</span>
        <h2>Lekcja 4. Wejście na stronę i logowanie</h2>
        <p>Co dzieje się z tokenami po otwarciu strony oraz po udanym i nieudanym logowaniu.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_5_odświeżanie.html">
        <span class="ikona numer" aria-hidden="true">5</span>
        <span class="etykieta">w aplikacji</span>
        <h2>Lekcja 5. Gdy JWT wygasa: odświeżanie</h2>
        <p>Jak strona i serwer zauważają koniec JWT oraz gdzie i jak powstaje nowy.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_6_podróbki.html">
        <span class="ikona numer" aria-hidden="true">6</span>
        <span class="etykieta">w aplikacji</span>
        <h2>Lekcja 6. Podróbki, kradzieże i unieważnianie</h2>
        <p>Jak serwer wykrywa fałszywe i skradzione tokeny i jak tokeny przestają działać.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_7_zbuduj_sam.html">
        <span class="ikona numer" aria-hidden="true">7</span>
        <span class="etykieta">praktyka</span>
        <h2>Lekcja 7. Zbuduj podobną aplikację</h2>
        <p>Przepis na wypożyczalnię kaset albo sklep internetowy z logowaniem przez JWT.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
      <a class="kafelek" href="lekcja_8_sprawdzian.html">
        <span class="ikona numer" aria-hidden="true">8</span>
        <span class="etykieta">sprawdzian</span>
        <h2>Lekcja 8. Częste błędy i sprawdzian</h2>
        <p>Błędy, których trzeba unikać, i pytania z odpowiedziami.</p>
        <span class="otworz">Otwórz <span class="strzalka">→</span></span>
      </a>
    </nav>
    <footer class="stopka-glowna">
      <p>Projekt dydaktyczny. Uruchomienie: <code>dotnet run --project src/Biblioteka.Api</code></p>
    </footer>
  </div>
</body>
</html>
```
