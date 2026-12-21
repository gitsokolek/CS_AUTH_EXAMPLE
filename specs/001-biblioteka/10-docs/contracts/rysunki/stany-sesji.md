# Rysunek „Stany sesji” (Contracts)

↑ [Rysunki](../rysunki.md) · [Lekcja 3](../lekcja-3.md#uniewaznianie)

Kod pliku `docs/rysunki/stany_sesji.svg`, czyli diagram stanów UML. Opis dla czytnika ekranu i podpis stoją w treści lekcji. W pliku jest jeszcze komentarz w pierwszej linijce i nad każdym znacznikiem, a tutaj komentarzy nie ma.

```svg
<svg xmlns="http://www.w3.org/2000/svg" width="760" height="440" viewBox="0 0 760 440" font-family="Segoe UI, Arial, sans-serif" font-size="13" fill="#1f2328">
    <title>Stany sesji</title>
    <defs><marker id="s" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M0 1L10 5L0 9z" fill="#0f4761"/></marker><marker id="o" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M1 1L9 5L1 9" fill="none" stroke="#0f4761" stroke-width="1.5"/></marker><marker id="r" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M0 1L10 5L0 9z" fill="#b3261e"/></marker><marker id="q" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M1 1L9 5L1 9" fill="none" stroke="#b3261e" stroke-width="1.5"/></marker></defs>
    <rect x="0" y="0" width="760" height="440" rx="0" fill="#fff" stroke="none"/>
    <rect x="100" y="40" width="580" height="330" rx="18" fill="#f6f9fb" stroke="#0f4761" stroke-width="1.5"/><text x="116" y="62" font-size="12.5" font-weight="700" fill="#0f4761">Sesja na serwerze</text>
    <circle cx="30" cy="145" r="9" fill="#1f2328" stroke="none"/>
    <path d="M39 145H138" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="68" y="137" font-size="11.5" text-anchor="middle">logowanie</text><text x="66" y="161" font-size="11.5" text-anchor="middle" fill="#5b6670">/ StartAsync</text>
    <rect x="140" y="110" width="200" height="70" rx="16" fill="#e7f0f5" stroke="#0f4761" stroke-width="1.5"/><text x="240" y="133.6" text-anchor="middle"><tspan x="240" dy="0" font-weight="700" font-size="14">Aktywna</tspan><tspan x="240" dy="16" font-size="11.5" fill="#5b6670">wiersz jest w bazie,</tspan><tspan x="240" dy="16" font-size="11.5" fill="#5b6670">kwit działa</tspan></text>
    <path d="M210 110C210 74 270 74 270 108" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="278" y="88" font-size="11.5">odświeżenie / nowy kwit i nowy JWT</text>
    <rect x="460" y="110" width="200" height="70" rx="16" fill="#fbeaea" stroke="#b3261e" stroke-width="1.5"/><text x="560" y="133.6" text-anchor="middle"><tspan x="560" dy="0" font-weight="700" font-size="14">Zakończona</tspan><tspan x="560" dy="16" font-size="11.5" fill="#5b6670">wiersza nie ma, numer sesji</tspan><tspan x="560" dy="16" font-size="11.5" fill="#5b6670">na liście zakończonych</tspan></text>
    <path d="M340 145H458" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="399" y="137" font-size="11.5" text-anchor="middle">pięć zdarzeń</text><text x="399" y="161" font-size="11.5" text-anchor="middle" fill="#5b6670">/ EndAsync</text>
    <rect x="140" y="270" width="200" height="70" rx="16" fill="#e7f0f5" stroke="#0f4761" stroke-width="1.5"/><text x="240" y="293.6" text-anchor="middle"><tspan x="240" dy="0" font-weight="700" font-size="14">Przeterminowana</tspan><tspan x="240" dy="16" font-size="11.5" fill="#5b6670">minęło 30 minut,</tspan><tspan x="240" dy="16" font-size="11.5" fill="#5b6670">wiersz jeszcze jest</tspan></text>
    <path d="M240 180V268" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="248" y="228" font-size="11.5">minęło 30 minut</text>
    <path d="M340 292L480 182" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="400" y="262" font-size="11.5">ktoś pokaże kwit</text><text x="400" y="278" font-size="11.5" fill="#5b6670">/ EndAsync</text>
    <path d="M500 214h160l10 10v136h-170z" fill="#fffbe6" stroke="#5b6670" stroke-width="1"/><text x="512" y="234" font-size="11.5"><tspan x="512" dy="0" font-weight="700">Pięć zdarzeń:</tspan><tspan x="512" dy="17">1. wylogowanie</tspan><tspan x="512" dy="17">2. logowanie w tej samej</tspan><tspan x="526" dy="17">przeglądarce i roli</tspan><tspan x="512" dy="17">3. zmiana hasła</tspan><tspan x="512" dy="17">4. skasowanie konta</tspan><tspan x="512" dy="17">5. drugie użycie kwitu</tspan></text>
    <circle cx="732" cy="145" r="11" fill="#fff" stroke="#1f2328" stroke-width="1.5"/><circle cx="732" cy="145" r="6" fill="#1f2328" stroke="none"/>
    <path d="M660 145H719" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><text x="702" y="137" font-size="11.5" text-anchor="middle">po 15 s</text>
    <path d="M390 370V397" fill="none" stroke="#0f4761" stroke-width="1.5" marker-end="url(#s)"/><circle cx="390" cy="410" r="11" fill="#fff" stroke="#1f2328" stroke-width="1.5"/><circle cx="390" cy="410" r="6" fill="#1f2328" stroke="none"/><text x="410" y="391" font-size="11.5">ponowne uruchomienie serwera</text>
</svg>
```
