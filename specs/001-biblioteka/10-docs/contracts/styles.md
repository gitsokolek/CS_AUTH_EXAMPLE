# Wygląd stron dokumentacji (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md)

Każda reguła CSS w tej samej kolejności co w pliku. W plikach każda linijka ma jeszcze komentarz i stoi osobno, a tutaj podział na linijki nie ma znaczenia. Strony `kolekcje_postman.html`, `uruchamianie_i_wyłączanie.html` i lekcje nie mają własnych reguł.

## `dokumentacja.css`

Wspólny wygląd wszystkich stron. Rysunek w lekcji nie jest szerszy niż kartka, a nagłówek, do którego prowadzi spis treści lekcji, nie chowa się pod paskiem na górze. Na wąskim ekranie tabele mają mniejsze odstępy, a długą nazwę pliku wolno przełamać. Ostatnia część, od `@media print`, dotyczy tylko wydruku na papierze.

```css
:root {
  --tekst: #1f2328;
  --akcent: #0f4761;
  --akcent-2: #156082;
  --szary: #5b6670;
  --linia: #d7dee4;
  --tlo: #eef2f5;
  --karta: #ffffff;
  --kod-tlo: #eef3f6;
  --cien: 0 1px 2px rgba(15, 71, 97, .06), 0 6px 22px rgba(15, 71, 97, .07);
  --max: 54rem;
  --radius: 14px;
}
* { box-sizing: border-box; }
body { margin: 0; color: var(--tekst); background: var(--tlo); font: 1rem/1.6 Aptos, "Segoe UI", system-ui, sans-serif; -webkit-text-size-adjust: 100%; }
a { color: var(--akcent-2); }
.pasek { position: sticky; top: 0; z-index: 5; display: flex; align-items: center; justify-content: space-between; gap: 1rem; padding: .7rem clamp(1rem, 4vw, 2rem); background: rgba(255, 255, 255, .86); backdrop-filter: blur(8px); -webkit-backdrop-filter: blur(8px); border-bottom: 1px solid var(--linia); }
.pasek .powrot { display: inline-flex; align-items: center; gap: .45rem; font-weight: 600; text-decoration: none; color: var(--akcent); }
.pasek .powrot:hover { color: var(--akcent-2); }
.pasek .powrot:hover .strzalka { transform: translateX(-2px); }
.pasek .powrot .strzalka { transition: transform .15s ease; font-size: 1.15em; line-height: 1; }
.pasek .marka { color: var(--szary); font-size: .9rem; }
.tresc { max-width: var(--max); margin: 1.6rem auto 2.5rem; padding: clamp(1.5rem, 5vw, 3rem); background: var(--karta); border: 1px solid var(--linia); border-radius: var(--radius); box-shadow: var(--cien); }
h1, h2, h3 { color: var(--akcent); line-height: 1.25; }
h1 { margin: 0; font-size: 1.95rem; letter-spacing: -.01em; }
h2 { margin: 2.4rem 0 .7rem; font-size: 1.32rem; padding-bottom: .3rem; border-bottom: 2px solid #eaeff3; }
h3 { margin: 1.3rem 0 .4rem; font-size: 1.06rem; }
.podtytul { margin: .35rem 0 0; color: var(--szary); font-size: 1.15rem; }
.tresc > h2:first-of-type { margin-top: 1.4rem; }
p { margin: .75rem 0; }
strong { color: #10323f; }
ol, ul { margin: .75rem 0; padding-left: 1.5rem; }
li { margin: .35rem 0; }
li::marker { color: var(--akcent-2); }
code { font-family: "Cascadia Code", Consolas, "SFMono-Regular", ui-monospace, monospace; font-size: .9em; background: var(--kod-tlo); padding: .1em .35em; border-radius: 5px; }
pre { margin: .9rem 0; padding: .9rem 1.1rem; background: #0f2b36; color: #e8eef1; border-radius: 10px; overflow-x: auto; font-size: .9rem; line-height: 1.5; }
pre code { background: none; padding: 0; color: inherit; font-size: inherit; }
table { width: 100%; margin: .9rem 0 1.1rem; border-collapse: collapse; font-size: .97rem; }
th, td { padding: .55rem .85rem; border-bottom: 1px solid var(--linia); text-align: left; vertical-align: top; }
thead th { background: var(--kod-tlo); color: var(--akcent); border-bottom: 2px solid #cfdae1; }
tbody tr:nth-child(even) { background: #f8fafb; }
td code { background: none; padding: 0; }
.notka { margin: 1rem 0; padding: .85rem 1.1rem; background: #f1f7fa; border-left: 4px solid var(--akcent-2); border-radius: 0 8px 8px 0; }
.notka p:first-child { margin-top: 0; }
.notka p:last-child { margin-bottom: 0; }
.stopka { max-width: var(--max); margin: 0 auto 3rem; padding: 0 clamp(1rem, 4vw, 2rem); color: var(--szary); font-size: .85rem; text-align: center; }
.tresc a[id] { scroll-margin-top: 4.5rem; }
.tresc img { display: block; max-width: 100%; height: auto; margin: 0 auto; border: 1px solid var(--linia); border-radius: 10px; background: #fff; }
@media (max-width: 40rem) {
  th, td { padding: .5rem .45rem; }
  code { overflow-wrap: anywhere; }
}
@media print {
  @page { size: A4; margin: 2cm 2.2cm; }
  html { font-size: 11pt; }
  body { background: #fff; }
  .pasek, .stopka { display: none; }
  .tresc { max-width: none; margin: 0; padding: 0; border: none; border-radius: 0; box-shadow: none; }
  h2, h3 { break-after: avoid; }
  tr, p { break-inside: avoid; }
  a { color: inherit; text-decoration: none; }
  code { background: none; padding: 0; }
  pre { background: #fff; color: inherit; border: 1px solid var(--linia); }
  thead th { print-color-adjust: exact; -webkit-print-color-adjust: exact; }
}
```

## `index.html`

Tylko strona główna: powitanie, pasek z faktami i kafelki. Kafelki stoją po dwa obok siebie, a na wąskim ekranie jeden pod drugim. Kafelek lekko się unosi, gdy najedzie na niego mysz. Pod kafelkami stron o projekcie stoi nagłówek lekcji z krótkim wstępem, a kafelki lekcji mają zamiast ikony numer.

```css
.strona { max-width: 62rem; margin: 0 auto; padding: clamp(2rem, 6vw, 4.5rem) clamp(1rem, 4vw, 2rem) 3rem; }
.hero { text-align: center; }
.hero .okruszek { margin: 0 0 .6rem; color: var(--akcent-2); font-weight: 600; font-size: .85rem; letter-spacing: .08em; text-transform: uppercase; }
.hero h1 { font-size: clamp(1.9rem, 5vw, 2.6rem); }
.hero .podtytul { max-width: 38rem; margin: .6rem auto 0; }
.fakty { display: flex; flex-wrap: wrap; justify-content: center; gap: .5rem .7rem; margin: 1.6rem 0 0; padding: 0; list-style: none; }
.fakty li { display: inline-flex; align-items: center; gap: .4rem; padding: .35rem .8rem; background: var(--karta); border: 1px solid var(--linia); border-radius: 999px; font-size: .88rem; box-shadow: var(--cien); }
.fakty strong { color: var(--akcent); font-weight: 600; }
.fakty code { background: none; padding: 0; font-size: .85em; }
.kafelki { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(20rem, 100%), 1fr)); gap: 1.1rem; margin-top: 2.5rem; }
.kafelek { display: flex; flex-direction: column; padding: 1.4rem; background: var(--karta); border: 1px solid var(--linia); border-radius: var(--radius); box-shadow: var(--cien); text-decoration: none; color: var(--tekst); transition: transform .15s ease, box-shadow .15s ease, border-color .15s ease; }
.kafelek:hover { transform: translateY(-3px); border-color: #b9ccd7; box-shadow: 0 2px 4px rgba(15, 71, 97, .08), 0 14px 30px rgba(15, 71, 97, .12); }
.kafelek .ikona { display: grid; place-items: center; width: 2.9rem; height: 2.9rem; border-radius: 12px; background: #e7f0f5; color: var(--akcent-2); margin-bottom: 1rem; }
.kafelek .ikona svg { width: 1.6rem; height: 1.6rem; }
.kafelek .etykieta { align-self: flex-start; margin-bottom: .5rem; padding: .12rem .55rem; background: var(--kod-tlo); color: var(--akcent); border-radius: 999px; font-size: .76rem; font-weight: 600; }
.kafelek h2 { margin: 0 0 .4rem; font-size: 1.2rem; border: none; padding: 0; }
.kafelek p { margin: 0; color: var(--szary); font-size: .95rem; line-height: 1.55; }
.kafelek .otworz { margin-top: 1.1rem; color: var(--akcent-2); font-weight: 600; font-size: .92rem; }
.kafelek .otworz .strzalka { transition: transform .15s ease; display: inline-block; }
.kafelek:hover .otworz .strzalka { transform: translateX(3px); }
.stopka-glowna { margin-top: 3rem; text-align: center; color: var(--szary); font-size: .85rem; }
.stopka-glowna code { font-size: .85em; }
.dzial { margin: 3.5rem 0 0; font-size: 1.5rem; text-align: center; border: none; padding: 0; }
.wstep { max-width: 38rem; margin: .5rem auto 0; text-align: center; text-wrap: balance; color: var(--szary); }
.wstep + .kafelki { margin-top: 1.6rem; }
.kafelek .numer { font-size: 1.3rem; font-weight: 700; }
```

## `opis_plików.html`

Tylko opis plików: węższa kolumna z nazwą pliku. Na wąskim ekranie wolno przełamać długą nazwę, na przykład pakietu, bo inaczej tabela wystawałaby w bok.

```css
td:first-child, th:first-child { width: 36%; }
@media (max-width: 40rem) {
  td:first-child, th:first-child { width: auto; }
  td { overflow-wrap: anywhere; }
}
```

## `tokeny_jwt_-wymagania_projektu.html`

Tylko strona z wymaganiami: numery punktów w osobnej kolumnie i żółte tło punktu, do którego prowadzi kliknięty odnośnik.

```css
:root { --kolumna: 3.25rem; }
ol { margin: 0; padding: 0; list-style: none; }
h2, li { position: relative; padding-left: var(--kolumna); }
h3 { margin-left: var(--kolumna); }
li { margin-bottom: .4rem; }
.nr { position: absolute; left: 0; color: var(--akcent); white-space: pre; }
.podpunkty { margin-top: .4rem; }
.podpunkty li { padding-left: 1.75rem; }
h2, h3, li { scroll-margin-top: 4.5rem; }
main > section:first-child h2 { margin-top: 1.4rem; }
li:target { background: #fff4cc; box-shadow: 0 0 0 .35rem #fff4cc; border-radius: 2px; }
td + td, th + th { text-align: center; }
```
