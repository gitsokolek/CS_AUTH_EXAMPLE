# Zamiana Markdownu na HTML (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md)

Tak treść spod kreski w kontraktach zamienia się na HTML stron z treścią. Test `PageMatchesItsDescription` robi to samo w drugą stronę: zamienia stronę na Markdown i porównuje ją z kontraktem linijka po linijce. Znacznik, którego nie ma w tych tabelach, zostaje w tekście bez zmian, więc w kontrakcie musi stać tak samo jak na stronie.

## Każda strona z treścią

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

Odnośnik do innej strony zaczyna się w dokumencie od `../../../../docs/`, żeby działał także w spec-kit. Na stronie tego początku nie ma.

## Lekcje

| W dokumencie | Na stronie |
|---|---|
| kotwica, na przykład `<a id="bilet"></a>`, w osobnej linijce przed nagłówkiem | ta sama linijka bez zmian |
| odnośnik do pliku z kodem, na przykład `../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs` | `<a href="../src/Biblioteka.Api/Auth/SessionService.cs">`, czyli ta sama ścieżka bez początku `../../../../docs/` |
| rysunek, czyli odnośnik, w którym zamiast tekstu stoi `<img src="rysunki/budowa_jwt.svg" alt="…" />` | akapit `<p>`, a w nim odnośnik do rysunku i ten sam znacznik `<img>` |

Kotwica stoi przed nagłówkiem, a nie w nim, bo nagłówek z atrybutem `id` nie pasuje do tabeli zamian. Ścieżka do kodu przechodzi przez folder `docs`, żeby po odcięciu początku zostało `../src/…`, czyli ścieżka liczona od strony ([decyzja R-1010](../research.md#r-1010-odnośniki-do-kodu)). Opis rysunku w atrybucie `alt` nie ma znaków `&`, `<` ani `"`.

## Strona z wymaganiami

Strona z wymaganiami ma jeszcze numery, do których prowadzą odnośniki:

| W `requirements.md` | Na stronie |
|---|---|
| dział, na przykład 5 | `<section id="dzial-5">`, a w nim `<h2><span class="nr">5. </span>` z tytułem i punkty w listach `<ol>` |
| punkt, na przykład 5.3 | `<li id="p5-3"><span class="nr">5.3 </span>` z treścią. Tabela albo lista, która należy do punktu, jest w środku tego samego `<li>` |
| podpunkt a) w punkcie 7.3 | `<li id="p7-3a"><span class="nr">a) </span>` z treścią, w liście `<ol class="podpunkty">` |
| odnośnik do punktu 5.3 | `<a href="#p5-3">` |

Po liczbie, po skrócie „pkt” i przed ukośnikiem stoi tam twarda spacja `&nbsp;`, żeby koniec linijki nie rozdzielił słów, które należą do siebie.
