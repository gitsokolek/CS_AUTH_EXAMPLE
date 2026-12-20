# Budowa stron dokumentacji (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Wygląd](styles.md)

Szkielet i stronę główną przepisuje się dokładnie, linijka po linijce. Tylko wcięcia nie mają znaczenia. Na stronach nad każdą linijką jest jeszcze komentarz, a tutaj komentarzy nie ma.

## Strony

Cztery strony z treścią mają ten sam szkielet. Różnią się tym, co jest w tabeli. Treść to wszystko, co w podanym dokumencie stoi pod poziomą kreską.

| Plik w folderze `docs` | Tytuł | Podtytuł | Skąd treść |
|---|---|---|---|
| `tokeny_jwt_-wymagania_projektu.html` | Wymagania projektu | Specyfikacja projektu | [requirements.md](../../../requirements.md) |
| `opis_plików.html` | Opis plików | Który plik za co odpowiada | [opis-plikow.md](opis-plikow.md) |
| `kolekcje_postman.html` | Kolekcje Postmana | Instrukcja obsługi | [kolekcje-postman.md](kolekcje-postman.md) |
| `uruchamianie_i_wyłączanie.html` | Uruchamianie i wyłączanie | Serwer krok po kroku | [uruchamianie.md](uruchamianie.md) |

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

## Zamiana Markdownu na HTML

| W dokumencie | Na stronie |
|---|---|
| nagłówek `##` albo `###` | `<h2>` albo `<h3>` |
| akapit | `<p>` |
| lista z myślnikami albo z numerami | `<ul>` albo `<ol>`, a w środku `<li>` |
| tabela | `<table aria-label="…">` z nazwą nagłówka, pod którym stoi. W środku `<thead>` z komórkami `<th scope="col">` i `<tbody>` z komórkami `<td>` |
| cytat, czyli akapit po znaku `>` | wyróżnione pudełko `<div class="notka"><p>` |
| blok z poleceniem | `<pre><code>` |
| kod, pogrubienie, pochylenie | `<code>`, `<strong>`, `<em>` |
| odnośnik do innej strony z folderu `docs` | `<a href="…">` z samą nazwą pliku, bo strony leżą w jednym folderze |

Strona z wymaganiami ma jeszcze numery, do których prowadzą odnośniki:

| W `requirements.md` | Na stronie |
|---|---|
| dział, na przykład 5 | `<section id="dzial-5">`, a w nim `<h2><span class="nr">5. </span>` z tytułem i punkty w listach `<ol>` |
| punkt, na przykład 5.3 | `<li id="p5-3"><span class="nr">5.3 </span>` z treścią. Tabela albo lista, która należy do punktu, jest w środku tego samego `<li>` |
| podpunkt a) w punkcie 7.3 | `<li id="p7-3a"><span class="nr">a) </span>` z treścią, w liście `<ol class="podpunkty">` |
| odnośnik do punktu 5.3 | `<a href="#p5-3">` |

Po liczbie, po skrócie „pkt” i przed ukośnikiem stoi tam twarda spacja `&nbsp;`, żeby koniec linijki nie rozdzielił słów, które należą do siebie.

## Strona główna

Ikony na kafelkach to rysunki z linii: podkładka z listą zadań, kartka z tekstem, papierowy samolot i przycisk zasilania.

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
    <footer class="stopka-glowna">
      <p>Projekt dydaktyczny. Uruchomienie: <code>dotnet run --project src/Biblioteka.Api</code></p>
    </footer>
  </div>
</body>
</html>
```
