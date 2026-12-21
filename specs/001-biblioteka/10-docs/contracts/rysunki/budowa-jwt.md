# Rysunek „Budowa JWT” (Contracts)

↑ [Rysunki](../rysunki.md) · [Lekcja 2](../lekcja-2.md#budowa)

Kod pliku `docs/rysunki/budowa_jwt.svg`, czyli schemat. Opis dla czytnika ekranu i podpis stoją w treści lekcji. W pliku jest jeszcze komentarz w pierwszej linijce i nad każdym znacznikiem, a tutaj komentarzy nie ma.

```svg
<svg xmlns="http://www.w3.org/2000/svg" width="760" height="390" viewBox="0 0 760 390" font-family="Segoe UI, Arial, sans-serif" font-size="13" fill="#1f2328">
    <title>Budowa JWT</title>
    <defs><marker id="s" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M0 1L10 5L0 9z" fill="#0f4761"/></marker><marker id="o" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M1 1L9 5L1 9" fill="none" stroke="#0f4761" stroke-width="1.5"/></marker><marker id="r" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M0 1L10 5L0 9z" fill="#b3261e"/></marker><marker id="q" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="10" markerHeight="10" markerUnits="userSpaceOnUse" orient="auto"><path d="M1 1L9 5L1 9" fill="none" stroke="#b3261e" stroke-width="1.5"/></marker></defs>
    <rect x="0" y="0" width="760" height="390" rx="0" fill="#fff" stroke="none"/>
    <text x="20" y="30" font-size="15" font-weight="700" fill="#0f4761">Jeden JWT to trzy części połączone kropkami</text>
    <rect x="20" y="46" width="226" height="36" rx="6" fill="#a3263f" stroke="none" stroke-width="1.5"/><text x="133" y="69" font-family="Consolas, monospace" font-size="13" fill="#fff" text-anchor="middle">eyJhbGciOiJIUzI1NiIs…</text>
    <rect x="262" y="46" width="226" height="36" rx="6" fill="#5b3f9e" stroke="none" stroke-width="1.5"/><text x="375" y="69" font-family="Consolas, monospace" font-size="13" fill="#fff" text-anchor="middle">eyJhdWQiOiJiaWJsaW90…</text>
    <rect x="504" y="46" width="236" height="36" rx="6" fill="#0b6078" stroke="none" stroke-width="1.5"/><text x="622" y="69" font-family="Consolas, monospace" font-size="13" fill="#fff" text-anchor="middle">Xq3fR0Lb…9kZ8wE</text>
    <text x="254" y="73" font-size="26" font-weight="700" text-anchor="middle">.</text><text x="496" y="73" font-size="26" font-weight="700" text-anchor="middle">.</text>
    <path d="M133 82V108" fill="none" stroke="#a3263f" stroke-width="1.5" marker-end="url(#s)"/><text x="141" y="100" font-size="11.5" fill="#5b6670">odczytaj Base64url</text>
    <path d="M375 82V108" fill="none" stroke="#5b3f9e" stroke-width="1.5" marker-end="url(#s)"/><text x="383" y="100" font-size="11.5" fill="#5b6670">odczytaj Base64url</text>
    <path d="M622 82V108" fill="none" stroke="#0b6078" stroke-width="1.5" marker-end="url(#s)"/><text x="630" y="100" font-size="11.5" fill="#5b6670">32 bajty skrótu</text>
    <rect x="20" y="110" width="226" height="222" rx="8" fill="#fbf1f3" stroke="#a3263f" stroke-width="1.5"/>
    <text x="34" y="136"><tspan x="34" dy="0" font-size="15" font-weight="700" fill="#a3263f">Nagłówek</tspan><tspan x="34" dy="19" font-size="12" fill="#5b6670">jak podpisano bilet</tspan></text>
    <text x="34" y="188" font-family="Consolas, monospace" font-size="12.5"><tspan x="34" dy="0">{"alg": "HS256",</tspan><tspan x="40.9" dy="18">"typ": "at+jwt"}</tspan></text>
    <text x="34" y="250" font-size="12"><tspan x="34" dy="0">HS256: podpis HMAC-SHA256</tspan><tspan x="34" dy="17">at+jwt: bilet wstępu,</tspan><tspan x="34" dy="17">po angielsku access token</tspan></text>
    <rect x="262" y="110" width="226" height="222" rx="8" fill="#f4f1fa" stroke="#5b3f9e" stroke-width="1.5"/>
    <text x="276" y="136"><tspan x="276" dy="0" font-size="15" font-weight="700" fill="#5b3f9e">Treść</tspan><tspan x="276" dy="19" font-size="12" fill="#5b6670">napisy na bilecie, fachowo claims</tspan></text>
    <text x="276" y="180" font-family="Consolas, monospace" font-size="12"><tspan x="276" dy="0">{"aud": "biblioteka-api",</tspan><tspan x="282.6" dy="15.5">"iss": "biblioteka",</tspan><tspan x="282.6" dy="15.5">"exp": 1797861005,</tspan><tspan x="282.6" dy="15.5">"iat": 1797860990,</tspan><tspan x="282.6" dy="15.5">"nbf": 1797860990,</tspan><tspan x="282.6" dy="15.5">"sub": "1",</tspan><tspan x="282.6" dy="15.5">"name": "admin",</tspan><tspan x="282.6" dy="15.5">"role": "admin",</tspan><tspan x="282.6" dy="15.5">"sid": "5b1d0c3e-…",</tspan><tspan x="282.6" dy="15.5">"jti": "a3f09d12-…"}</tspan></text>
    <rect x="504" y="110" width="236" height="222" rx="8" fill="#ecf5f7" stroke="#0b6078" stroke-width="1.5"/>
    <text x="518" y="136"><tspan x="518" dy="0" font-size="15" font-weight="700" fill="#0b6078">Podpis</tspan><tspan x="518" dy="19" font-size="12" fill="#5b6670">znak, który umie zrobić tylko serwer</tspan></text>
    <text x="518" y="186" font-size="12"><tspan x="518" dy="0">Serwer liczy skrót:</tspan><tspan x="518" dy="22" font-family="Consolas, monospace">HMAC-SHA256(</tspan><tspan x="531.2" dy="16" font-family="Consolas, monospace">część 1 + "." + część 2,</tspan><tspan x="531.2" dy="16" font-family="Consolas, monospace">tajny klucz serwera)</tspan></text>
    <text x="518" y="276" font-size="12"><tspan x="518" dy="0">Klucz to 32 losowe bajty.</tspan><tspan x="518" dy="17">Serwer losuje go przy starcie</tspan><tspan x="518" dy="17">i trzyma tylko w pamięci.</tspan></text>
    <path d="M20 340v8H488v-8" fill="none" stroke="#5b6670" stroke-width="1.2"/><text x="254" y="370" font-size="12" text-anchor="middle">nagłówek i treść każdy może przeczytać: Base64url to nie szyfrowanie</text>
    <path d="M504 340v8H740v-8" fill="none" stroke="#5b6670" stroke-width="1.2"/><text x="622" y="370" font-size="12" text-anchor="middle">bez klucza nikt go nie policzy</text>
</svg>
```
